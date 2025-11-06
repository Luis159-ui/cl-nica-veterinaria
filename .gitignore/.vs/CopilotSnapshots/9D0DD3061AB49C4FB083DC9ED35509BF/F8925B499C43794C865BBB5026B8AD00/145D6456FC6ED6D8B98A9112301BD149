using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCareService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UniqueConstraints_And_DailyConsulta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Mascotas_ClienteId",
                table: "Mascotas");

            migrationBuilder.DropIndex(
                name: "IX_DetallesConsulta_ConsultaId",
                table: "DetallesConsulta");

            migrationBuilder.DropIndex(
                name: "IX_Consultas_MascotaId",
                table: "Consultas");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaDia",
                table: "Consultas",
                type: "date",
                nullable: false,
                computedColumnSql: "CONVERT(date, [Fecha])",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "IX_Veterinarios_Email",
                table: "Veterinarios",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Veterinarios_Matricula",
                table: "Veterinarios",
                column: "Matricula",
                unique: true,
                filter: "[Matricula] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_Nombre",
                table: "Servicios",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mascotas_ClienteId_Nombre",
                table: "Mascotas",
                columns: new[] { "ClienteId", "Nombre" },
                unique: true);

            // Limpieza de duplicados en DetallesConsulta antes del índice único
            migrationBuilder.Sql(@"
WITH d AS (
 SELECT Id, ROW_NUMBER() OVER (PARTITION BY ConsultaId, ServicioId ORDER BY Id) AS rn
 FROM DetallesConsulta
)
DELETE FROM DetallesConsulta WHERE Id IN (SELECT Id FROM d WHERE rn >1);
");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesConsulta_ConsultaId_ServicioId",
                table: "DetallesConsulta",
                columns: new[] { "ConsultaId", "ServicioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_MascotaId_FechaDia",
                table: "Consultas",
                columns: new[] { "MascotaId", "FechaDia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Email",
                table: "Clientes",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Veterinarios_Email",
                table: "Veterinarios");

            migrationBuilder.DropIndex(
                name: "IX_Veterinarios_Matricula",
                table: "Veterinarios");

            migrationBuilder.DropIndex(
                name: "IX_Servicios_Nombre",
                table: "Servicios");

            migrationBuilder.DropIndex(
                name: "IX_Mascotas_ClienteId_Nombre",
                table: "Mascotas");

            migrationBuilder.DropIndex(
                name: "IX_DetallesConsulta_ConsultaId_ServicioId",
                table: "DetallesConsulta");

            migrationBuilder.DropIndex(
                name: "IX_Consultas_MascotaId_FechaDia",
                table: "Consultas");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_Email",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "FechaDia",
                table: "Consultas");

            migrationBuilder.CreateIndex(
                name: "IX_Mascotas_ClienteId",
                table: "Mascotas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesConsulta_ConsultaId",
                table: "DetallesConsulta",
                column: "ConsultaId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_MascotaId",
                table: "Consultas",
                column: "MascotaId");
        }
    }
}
