using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Veterinaria_DB.Migrations
{
    /// <inheritdoc />
    public partial class ModificacionAtributos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CitaServicios_Citas_CitaId",
                table: "CitaServicios");

            migrationBuilder.RenameColumn(
                name: "ServicioId",
                table: "Servicios",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CitaId",
                table: "CitaServicios",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CitaId",
                table: "Citas",
                newName: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CitaServicios_Citas_Id",
                table: "CitaServicios",
                column: "Id",
                principalTable: "Citas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CitaServicios_Citas_Id",
                table: "CitaServicios");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Servicios",
                newName: "ServicioId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "CitaServicios",
                newName: "CitaId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Citas",
                newName: "CitaId");

            migrationBuilder.AddForeignKey(
                name: "FK_CitaServicios_Citas_CitaId",
                table: "CitaServicios",
                column: "CitaId",
                principalTable: "Citas",
                principalColumn: "CitaId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
