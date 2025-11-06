using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCareService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CascadeDetalle_Servicio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesConsulta_Servicios_ServicioId",
                table: "DetallesConsulta");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesConsulta_Servicios_ServicioId",
                table: "DetallesConsulta",
                column: "ServicioId",
                principalTable: "Servicios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesConsulta_Servicios_ServicioId",
                table: "DetallesConsulta");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesConsulta_Servicios_ServicioId",
                table: "DetallesConsulta",
                column: "ServicioId",
                principalTable: "Servicios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
