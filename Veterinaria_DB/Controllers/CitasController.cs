using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Veterinaria_DB.Data;
using Veterinaria_DB.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Veterinaria_DB.Controllers;

public class CitasController : Controller
{
    private readonly ClinicaContext _context;

    public CitasController(ClinicaContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var citas = await _context.Citas
            .AsNoTracking()
            .Include(c => c.Mascota)
            .Include(c => c.Veterinario)
            .Include(c => c.Servicios).ThenInclude(cs => cs.Servicio)
            .OrderByDescending(c => c.FechaHora)
            .ToListAsync();

        return View(citas);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var cita = await _context.Citas
            .AsNoTracking()
            .Include(c => c.Mascota)
            .Include(c => c.Veterinario)
            .Include(c => c.Servicios).ThenInclude(cs => cs.Servicio)
            .FirstOrDefaultAsync(c => c.Id == id);

        return cita is null ? NotFound() : View(cita);
    }

    public async Task<IActionResult> Create()
    {
        await CargarListasAsync();
        return View(new Cita { FechaHora = DateTime.Now });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Id,MascotaId,VeterinarioId,FechaHora,Motivo,Estado,Notas")]
        Cita cita,
        int[]? servicioIds)
    {
        var ids = servicioIds?.Distinct().ToArray() ?? Array.Empty<int>();
        var servicios = await _context.Servicios
            .Where(s => ids.Contains(s.Id) && s.Activo)
            .ToListAsync();

        ValidarServicios(ids, servicios);

        if (!ModelState.IsValid)
        {
            await CargarListasAsync(ids, cita.MascotaId, cita.VeterinarioId);
            return View(cita);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.Citas.Add(cita);
        await _context.SaveChangesAsync();

        _context.CitaServicios.AddRange(servicios.Select(s => new CitaServicio
        {
            Id = cita.Id, // Id es la FK hacia Cita y parte de la PK compuesta.
            ServicioId = s.Id,
            Cantidad = 1,
            PrecioAplicado = s.PrecioBase
        }));

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var cita = await _context.Citas
            .Include(c => c.Servicios)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (cita is null) return NotFound();

        var selected = cita.Servicios.Select(cs => cs.ServicioId).ToArray();
        await CargarListasAsync(selected, cita.MascotaId, cita.VeterinarioId);
        return View(cita);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,MascotaId,VeterinarioId,FechaHora,Motivo,Estado,Notas")]
        Cita cita,
        int[]? servicioIds)
    {
        if (id != cita.Id) return NotFound();

        var actual = await _context.Citas
            .Include(c => c.Servicios)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (actual is null) return NotFound();

        var ids = servicioIds?.Distinct().ToArray() ?? Array.Empty<int>();
        var idsActuales = actual.Servicios.Select(cs => cs.ServicioId).ToArray();
        var servicios = await _context.Servicios
            .Where(s => ids.Contains(s.Id) && (s.Activo || idsActuales.Contains(s.Id)))
            .ToListAsync();

        ValidarServicios(ids, servicios);

        if (!ModelState.IsValid)
        {
            await CargarListasAsync(ids, cita.MascotaId, cita.VeterinarioId);
            return View(cita);
        }

        var enlacesAnteriores = actual.Servicios.ToDictionary(cs => cs.ServicioId);
        _context.Entry(actual).CurrentValues.SetValues(cita);

        var enlacesAEliminar = actual.Servicios
            .Where(cs => !ids.Contains(cs.ServicioId))
            .ToList();
        _context.CitaServicios.RemoveRange(enlacesAEliminar);

        foreach (var servicio in servicios)
        {
            // Si el servicio ya estaba asociado, conserva cantidad y precio histórico.
            if (enlacesAnteriores.ContainsKey(servicio.Id)) continue;

            _context.CitaServicios.Add(new CitaServicio
            {
                Id = actual.Id,
                ServicioId = servicio.Id,
                Cantidad = 1,
                PrecioAplicado = servicio.PrecioBase
            });
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var cita = await _context.Citas
            .AsNoTracking()
            .Include(c => c.Mascota)
            .Include(c => c.Veterinario)
            .Include(c => c.Servicios).ThenInclude(cs => cs.Servicio)
            .FirstOrDefaultAsync(c => c.Id == id);

        return cita is null ? NotFound() : View(cita);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _context.Citas
            .Include(c => c.Servicios)
            .FirstOrDefaultAsync(c => c.Id == id);

        try
        {
            if (cita is not null)
            {
                // Se eliminan únicamente las filas puente; los Servicios permanecen.
                _context.CitaServicios.RemoveRange(cita.Servicios);
                _context.Citas.Remove(cita);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            var sql = ex.GetBaseException() as SqlException;

            ViewBag.Mensaje = sql?.Number == 547
                ? "No se puede eliminar esta cita. Verifica que no tenga dependencias en otras tablas."
                : "Ocurrió un error de base de datos al intentar eliminar la cita.";

            return View("~/Views/Shared/ErrorEliminar.cshtml");
        }
    }

    private void ValidarServicios(int[] ids, List<Servicio> servicios)
    {
        if (ids.Length == 0)
            ModelState.AddModelError("servicioIds", "Selecciona al menos un servicio.");
        else if (servicios.Count != ids.Length)
            ModelState.AddModelError("servicioIds", "Selecciona servicios válidos.");
    }

    private async Task CargarListasAsync(
        int[]? serviciosSeleccionados = null,
        int? mascotaSeleccionada = null,
        int? veterinarioSeleccionado = null)
    {
        serviciosSeleccionados ??= Array.Empty<int>();

        ViewData["MascotaId"] = new SelectList(
            await _context.Mascotas.AsNoTracking().OrderBy(m => m.Nombre).ToListAsync(),
            "Id", "Nombre", mascotaSeleccionada);

        ViewData["VeterinarioId"] = new SelectList(
            await _context.Veterinarios.AsNoTracking().Where(v => v.Activo)
                .OrderBy(v => v.Nombre).ToListAsync(),
            "Id", "Nombre", veterinarioSeleccionado);

        var servicios = await _context.Servicios.AsNoTracking()
            .Where(s => s.Activo || serviciosSeleccionados.Contains(s.Id))
            .OrderBy(s => s.Nombre)
            .ToListAsync();

        ViewData["Servicios"] = new MultiSelectList(
            servicios, "Id", "Nombre", serviciosSeleccionados);
    }
}