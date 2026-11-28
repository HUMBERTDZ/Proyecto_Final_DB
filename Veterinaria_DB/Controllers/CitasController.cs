using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Veterinaria_DB.Data;
using Veterinaria_DB.Models;

namespace Veterinaria_DB.Controllers
{
    public class CitasController : Controller
    {
        private readonly ClinicaContext _context;

        public CitasController(ClinicaContext context)
        {
            _context = context;
        }

        // GET: Citas
        public async Task<IActionResult> Index()
        {
            var clinicaContext = _context.Citas.Include(c => c.Mascota).Include(c => c.Veterinario);
            return View(await clinicaContext.ToListAsync());
        }

        // GET: Citas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cita = await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Veterinario)
                .Include(c => c.Servicios)
                .ThenInclude(cs => cs.Servicio)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cita == null)
            {
                return NotFound();
            }

            return View(cita);
        }

        // GET: Citas/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,MascotaId,VeterinarioId,FechaHora,Motivo,Estado,Notas")]
            Cita cita,
            int[] servicioIds)
        {
            var ids = servicioIds?.Distinct().ToArray() ?? [];

            var servicios = await _context.Servicios
                .Where(s => ids.Contains(s.Id) && s.Activo)
                .ToListAsync();

            if (ids.Length == 0)
                ModelState.AddModelError("servicioIds", "Selecciona al menos un servicio.");

            if (servicios.Count != ids.Length)
                ModelState.AddModelError("servicioIds", "Uno o más servicios no son válidos o están inactivos.");

            if (ModelState.IsValid)
            {
                _context.Citas.Add(cita);
                await _context.SaveChangesAsync();

                foreach (var servicio in servicios)
                {
                    _context.CitaServicios.Add(new CitaServicio
                    {
                        Id = cita.Id, // En tu modelo, Id es la FK hacia Cita
                        ServicioId = servicio.Id,
                        Cantidad = 1,
                        PrecioAplicado = servicio.PrecioBase
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await CargarListasAsync(ids, cita.MascotaId, cita.VeterinarioId);
            return View(cita);
        }

        private async Task CargarListasAsync(
            int[]? serviciosSeleccionados = null,
            int? mascotaSeleccionada = null,
            int? veterinarioSeleccionado = null)
        {
            ViewData["MascotaId"] = new SelectList(
                await _context.Mascotas.OrderBy(m => m.Nombre).ToListAsync(),
                "Id", "Nombre", mascotaSeleccionada);

            ViewData["VeterinarioId"] = new SelectList(
                await _context.Veterinarios.Where(v => v.Activo)
                    .OrderBy(v => v.Nombre).ToListAsync(),
                "Id", "Nombre", veterinarioSeleccionado);

            ViewData["Servicios"] = new MultiSelectList(
                await _context.Servicios.Where(s => s.Activo)
                    .OrderBy(s => s.Nombre).ToListAsync(),
                "Id", "Nombre", serviciosSeleccionados);
        }

        // GET: Citas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
            {
                return NotFound();
            }

            ViewData["MascotaId"] = new SelectList(_context.Mascotas, "Id", "Especie", cita.MascotaId);
            ViewData["VeterinarioId"] =
                new SelectList(_context.Veterinarios, "Id", "CedulaProfesional", cita.VeterinarioId);
            return View(cita);
        }

        // POST: Citas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,MascotaId,VeterinarioId,FechaHora,Motivo,Estado,Notas")] Cita cita)
        {
            if (id != cita.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cita);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CitaExists(cita.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["MascotaId"] = new SelectList(_context.Mascotas, "Id", "Especie", cita.MascotaId);
            ViewData["VeterinarioId"] =
                new SelectList(_context.Veterinarios, "Id", "CedulaProfesional", cita.VeterinarioId);
            return View(cita);
        }

        // GET: Citas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cita = await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Veterinario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cita == null)
            {
                return NotFound();
            }

            return View(cita);
        }

        // POST: Citas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita != null)
            {
                _context.Citas.Remove(cita);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CitaExists(int id)
        {
            return _context.Citas.Any(e => e.Id == id);
        }
    }
}