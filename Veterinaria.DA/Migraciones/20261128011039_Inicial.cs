using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Veterinaria.DA.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Identificacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Especies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Servicios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    DuracionMinutos = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mascotas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EspecieId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Raza = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Sexo = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "date", nullable: true),
                    Peso = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mascotas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mascotas_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Mascotas_Especies_EspecieId",
                        column: x => x.EspecieId,
                        principalTable: "Especies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Contrasena = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MascotaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VeterinarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServicioId = table.Column<int>(type: "int", nullable: false),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Diagnostico = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Citas_Mascotas_MascotaId",
                        column: x => x.MascotaId,
                        principalTable: "Mascotas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_Servicios_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_Usuarios_VeterinarioId",
                        column: x => x.VeterinarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Activo", "Apellidos", "Correo", "Direccion", "Identificacion", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { new Guid("b1000000-0000-0000-0000-000000000001"), true, "Fernández Solís", "maria.fernandez@gmail.com", "San José, Curridabat", "1-0987-0654", "María", "8888-1234" },
                    { new Guid("b1000000-0000-0000-0000-000000000002"), true, "Jiménez Rojas", "jpjimenez@hotmail.com", "Heredia, Santo Domingo", "4-0456-0789", "José Pablo", "8712-3344" },
                    { new Guid("b1000000-0000-0000-0000-000000000003"), true, "Vargas Mora", null, "San José, Moravia", "1-1122-0334", "Ana Lucía", "8320-5566" },
                    { new Guid("b1000000-0000-0000-0000-000000000004"), true, "Quesada Brenes", "carlos.quesada@gmail.com", "Cartago, Tres Ríos", "3-0567-0123", "Carlos", "7011-2233" },
                    { new Guid("b1000000-0000-0000-0000-000000000005"), true, "Chaves Ureña", "dchaves@yahoo.com", null, "1-1456-0890", "Daniela", "6045-7788" }
                });

            migrationBuilder.InsertData(
                table: "Especies",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Perro" },
                    { 2, "Gato" },
                    { 3, "Ave" },
                    { 4, "Conejo" },
                    { 5, "Otro" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Administrador" },
                    { 2, "Recepcionista" },
                    { 3, "Veterinario" }
                });

            migrationBuilder.InsertData(
                table: "Servicios",
                columns: new[] { "Id", "Activo", "Descripcion", "DuracionMinutos", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, true, "Revisión general del paciente", 30, "Consulta general", 15000m },
                    { 2, true, "Aplicación de vacunas según el esquema", 20, "Vacunación", 12000m },
                    { 3, true, "Desparasitación interna y externa", 15, "Desparasitación", 8000m },
                    { 4, true, "Baño, corte de pelo y de uñas", 60, "Baño y corte", 18000m },
                    { 5, true, "Procedimientos quirúrgicos sencillos", 90, "Cirugía menor", 65000m }
                });

            migrationBuilder.InsertData(
                table: "Mascotas",
                columns: new[] { "Id", "Activa", "ClienteId", "EspecieId", "FechaNacimiento", "Nombre", "Peso", "Raza", "Sexo" },
                values: new object[,]
                {
                    { new Guid("c1000000-0000-0000-0000-000000000001"), true, new Guid("b1000000-0000-0000-0000-000000000001"), 1, new DateTime(2020, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Max", 28.5m, "Labrador", "M" },
                    { new Guid("c1000000-0000-0000-0000-000000000002"), true, new Guid("b1000000-0000-0000-0000-000000000001"), 2, new DateTime(2021, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Luna", 4.2m, "Siamés", "H" },
                    { new Guid("c1000000-0000-0000-0000-000000000003"), true, new Guid("b1000000-0000-0000-0000-000000000002"), 1, new DateTime(2019, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rocky", 15m, "Zaguate", "M" },
                    { new Guid("c1000000-0000-0000-0000-000000000004"), true, new Guid("b1000000-0000-0000-0000-000000000003"), 2, new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Michi", 3.8m, null, "H" },
                    { new Guid("c1000000-0000-0000-0000-000000000005"), true, new Guid("b1000000-0000-0000-0000-000000000004"), 3, new DateTime(2018, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paco", 0.3m, "Perico", "M" },
                    { new Guid("c1000000-0000-0000-0000-000000000006"), true, new Guid("b1000000-0000-0000-0000-000000000004"), 1, new DateTime(2023, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Canela", 10.2m, "Beagle", "H" },
                    { new Guid("c1000000-0000-0000-0000-000000000007"), true, new Guid("b1000000-0000-0000-0000-000000000005"), 4, new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Copito", 1.8m, "Cabeza de león", "M" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Activo", "Contrasena", "Correo", "NombreCompleto", "RolId" },
                values: new object[,]
                {
                    { new Guid("a1000000-0000-0000-0000-000000000001"), true, "3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800", "admin@huellitas.com", "Luis Arias", 1 },
                    { new Guid("a1000000-0000-0000-0000-000000000002"), true, "3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800", "recepcion@huellitas.com", "Sofía Rojas", 2 },
                    { new Guid("a1000000-0000-0000-0000-000000000003"), true, "3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800", "veterinario@huellitas.com", "Dra. Ariana Mora", 3 },
                    { new Guid("a1000000-0000-0000-0000-000000000004"), true, "3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800", "vet2@huellitas.com", "Dr. Carlos Vargas", 3 }
                });

            migrationBuilder.InsertData(
                table: "Citas",
                columns: new[] { "Id", "Diagnostico", "Estado", "FechaHora", "MascotaId", "Motivo", "Precio", "ServicioId", "VeterinarioId" },
                values: new object[,]
                {
                    { new Guid("d1000000-0000-0000-0000-000000000001"), "Paciente sano, control en 6 meses", 2, new DateTime(2026, 11, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1000000-0000-0000-0000-000000000001"), "Revisión anual", 15000m, 1, new Guid("a1000000-0000-0000-0000-000000000003") },
                    { new Guid("d1000000-0000-0000-0000-000000000002"), "Se aplicó la vacuna sin reacciones", 2, new DateTime(2026, 11, 5, 9, 30, 0, 0, DateTimeKind.Unspecified), new Guid("c1000000-0000-0000-0000-000000000001"), "Vacuna antirrábica", 12000m, 2, new Guid("a1000000-0000-0000-0000-000000000003") },
                    { new Guid("d1000000-0000-0000-0000-000000000003"), "Se aplicó desparasitante, repetir en 3 meses", 2, new DateTime(2026, 11, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1000000-0000-0000-0000-000000000002"), "Desparasitación de rutina", 8000m, 3, new Guid("a1000000-0000-0000-0000-000000000004") },
                    { new Guid("d1000000-0000-0000-0000-000000000004"), "Esguince leve, reposo y antiinflamatorio por 5 días", 2, new DateTime(2026, 11, 18, 14, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1000000-0000-0000-0000-000000000003"), "Cojea de la pata trasera", 15000m, 1, new Guid("a1000000-0000-0000-0000-000000000003") },
                    { new Guid("d1000000-0000-0000-0000-000000000005"), null, 3, new DateTime(2026, 11, 20, 11, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1000000-0000-0000-0000-000000000005"), "Se le caen las plumas", 15000m, 1, new Guid("a1000000-0000-0000-0000-000000000004") },
                    { new Guid("d1000000-0000-0000-0000-000000000006"), null, 1, new DateTime(2026, 12, 11, 9, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1000000-0000-0000-0000-000000000006"), "Baño y corte de uñas", 18000m, 4, new Guid("a1000000-0000-0000-0000-000000000003") },
                    { new Guid("d1000000-0000-0000-0000-000000000007"), null, 1, new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1000000-0000-0000-0000-000000000004"), "Vacuna triple felina", 12000m, 2, new Guid("a1000000-0000-0000-0000-000000000004") },
                    { new Guid("d1000000-0000-0000-0000-000000000008"), null, 1, new DateTime(2026, 12, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1000000-0000-0000-0000-000000000003"), "Extracción de un quiste en el lomo", 65000m, 5, new Guid("a1000000-0000-0000-0000-000000000004") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Citas_MascotaId",
                table: "Citas",
                column: "MascotaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_ServicioId",
                table: "Citas",
                column: "ServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_VeterinarioId_FechaHora",
                table: "Citas",
                columns: new[] { "VeterinarioId", "FechaHora" });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Identificacion",
                table: "Clientes",
                column: "Identificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mascotas_ClienteId",
                table: "Mascotas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Mascotas_EspecieId",
                table: "Mascotas",
                column: "EspecieId");

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_Nombre",
                table: "Servicios",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_RolId",
                table: "Usuarios",
                column: "RolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Citas");

            migrationBuilder.DropTable(
                name: "Mascotas");

            migrationBuilder.DropTable(
                name: "Servicios");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Especies");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
