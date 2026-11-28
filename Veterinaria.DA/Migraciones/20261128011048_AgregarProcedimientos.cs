using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Veterinaria.DA.Migraciones
{
    /// <inheritdoc />
    public partial class AgregarProcedimientos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_AgendaDelDia
    @Fecha DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.Id,
           c.FechaHora,
           m.Nombre AS Mascota,
           cl.Nombre + ' ' + cl.Apellidos AS Cliente,
           s.Nombre AS Servicio,
           u.NombreCompleto AS Veterinario,
           CASE c.Estado WHEN 1 THEN 'Programada' WHEN 2 THEN 'Atendida' ELSE 'Cancelada' END AS Estado
    FROM dbo.Citas c
    INNER JOIN dbo.Mascotas m ON m.Id = c.MascotaId
    INNER JOIN dbo.Clientes cl ON cl.Id = m.ClienteId
    INNER JOIN dbo.Servicios s ON s.Id = c.ServicioId
    INNER JOIN dbo.Usuarios u ON u.Id = c.VeterinarioId
    WHERE CAST(c.FechaHora AS DATE) = @Fecha
    ORDER BY c.FechaHora;
END");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_HistorialMascota
    @MascotaId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.Id,
           c.FechaHora,
           s.Nombre AS Servicio,
           u.NombreCompleto AS Veterinario,
           c.Motivo,
           c.Diagnostico
    FROM dbo.Citas c
    INNER JOIN dbo.Servicios s ON s.Id = c.ServicioId
    INNER JOIN dbo.Usuarios u ON u.Id = c.VeterinarioId
    WHERE c.MascotaId = @MascotaId AND c.Estado = 2
    ORDER BY c.FechaHora DESC;
END");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_IngresosPorServicio
    @Desde DATE,
    @Hasta DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.Nombre AS Servicio,
           COUNT(c.Id) AS CantidadCitas,
           SUM(c.Precio) AS Total
    FROM dbo.Citas c
    INNER JOIN dbo.Servicios s ON s.Id = c.ServicioId
    WHERE c.Estado = 2
      AND CAST(c.FechaHora AS DATE) BETWEEN @Desde AND @Hasta
    GROUP BY s.Nombre
    ORDER BY Total DESC;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_AgendaDelDia");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_HistorialMascota");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_IngresosPorServicio");
        }
    }
}
