using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCareService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CascadeMascotaConsultas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultas_Mascotas_MascotaId",
                table: "Consultas");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultas_Mascotas_MascotaId",
                table: "Consultas",
                column: "MascotaId",
                principalTable: "Mascotas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultas_Mascotas_MascotaId",
                table: "Consultas");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultas_Mascotas_MascotaId",
                table: "Consultas",
                column: "MascotaId",
                principalTable: "Mascotas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
