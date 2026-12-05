using Microsoft.EntityFrameworkCore;
using Veterinaria.Abstracciones.Entidades;

namespace Veterinaria.DA.Contexto
{
    public class VeterinariaContext : DbContext
    {
        private const string ContrasenaInicial = "3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800";

        public VeterinariaContext(DbContextOptions<VeterinariaContext> options) : base(options)
        {
        }

        public DbSet<Rol> Roles => Set<Rol>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Especie> Especies => Set<Especie>();
        public DbSet<Mascota> Mascotas => Set<Mascota>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<Cita> Citas => Set<Cita>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rol>(e =>
            {
                e.Property(r => r.Nombre).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Usuario>(e =>
            {
                e.Property(u => u.NombreCompleto).HasMaxLength(100).IsRequired();
                e.Property(u => u.Correo).HasMaxLength(150).IsRequired();
                e.HasIndex(u => u.Correo).IsUnique();
                e.Property(u => u.Contrasena).HasMaxLength(64).IsRequired();
                e.HasOne(u => u.Rol).WithMany().HasForeignKey(u => u.RolId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Cliente>(e =>
            {
                e.Property(c => c.Identificacion).HasMaxLength(20).IsRequired();
                e.HasIndex(c => c.Identificacion).IsUnique();
                e.Property(c => c.Nombre).HasMaxLength(60).IsRequired();
                e.Property(c => c.Apellidos).HasMaxLength(80).IsRequired();
                e.Property(c => c.Telefono).HasMaxLength(20).IsRequired();
                e.Property(c => c.Correo).HasMaxLength(150);
                e.Property(c => c.Direccion).HasMaxLength(250);
            });

            modelBuilder.Entity<Especie>(e =>
            {
                e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Mascota>(e =>
            {
                e.Property(m => m.Nombre).HasMaxLength(60).IsRequired();
                e.Property(m => m.Raza).HasMaxLength(60);
                e.Property(m => m.Sexo).HasMaxLength(1).IsRequired();
                e.Property(m => m.FechaNacimiento).HasColumnType("date");
                e.Property(m => m.Peso).HasPrecision(6, 2);
                e.HasOne(m => m.Cliente).WithMany().HasForeignKey(m => m.ClienteId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(m => m.Especie).WithMany().HasForeignKey(m => m.EspecieId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Servicio>(e =>
            {
                e.Property(s => s.Nombre).HasMaxLength(80).IsRequired();
                e.HasIndex(s => s.Nombre).IsUnique();
                e.Property(s => s.Descripcion).HasMaxLength(300);
                e.Property(s => s.Precio).HasPrecision(10, 2);
            });

            modelBuilder.Entity<Cita>(e =>
            {
                e.Property(c => c.Motivo).HasMaxLength(300).IsRequired();
                e.Property(c => c.Diagnostico).HasMaxLength(1000);
                e.Property(c => c.Precio).HasPrecision(10, 2);
                e.HasIndex(c => new { c.VeterinarioId, c.FechaHora });
                e.HasOne(c => c.Mascota).WithMany().HasForeignKey(c => c.MascotaId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(c => c.Veterinario).WithMany().HasForeignKey(c => c.VeterinarioId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(c => c.Servicio).WithMany().HasForeignKey(c => c.ServicioId).OnDelete(DeleteBehavior.Restrict);
            });

            DatosIniciales(modelBuilder);
        }

        private static void DatosIniciales(ModelBuilder modelBuilder)
        {
            Guid CrearId(string prefijo, int numero) => Guid.Parse($"{prefijo}-0000-0000-0000-{numero:D12}");

            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Administrador" },
                new Rol { Id = 2, Nombre = "Recepcionista" },
                new Rol { Id = 3, Nombre = "Veterinario" });

            var idAdmin = CrearId("a1000000", 1);
            var idRecepcion = CrearId("a1000000", 2);
            var idAriana = CrearId("a1000000", 3);
            var idCarlos = CrearId("a1000000", 4);

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = idAdmin, NombreCompleto = "Luis Arias", Correo = "admin@huellitas.com", Contrasena = ContrasenaInicial, RolId = 1 },
                new Usuario { Id = idRecepcion, NombreCompleto = "Sofía Rojas", Correo = "recepcion@huellitas.com", Contrasena = ContrasenaInicial, RolId = 2 },
                new Usuario { Id = idAriana, NombreCompleto = "Dra. Ariana Mora", Correo = "veterinario@huellitas.com", Contrasena = ContrasenaInicial, RolId = 3 },
                new Usuario { Id = idCarlos, NombreCompleto = "Dr. Carlos Vargas", Correo = "vet2@huellitas.com", Contrasena = ContrasenaInicial, RolId = 3 });

            modelBuilder.Entity<Especie>().HasData(
                new Especie { Id = 1, Nombre = "Perro" },
                new Especie { Id = 2, Nombre = "Gato" },
                new Especie { Id = 3, Nombre = "Ave" },
                new Especie { Id = 4, Nombre = "Conejo" },
                new Especie { Id = 5, Nombre = "Otro" });

            modelBuilder.Entity<Servicio>().HasData(
                new Servicio { Id = 1, Nombre = "Consulta general", Descripcion = "Revisión general del paciente", Precio = 15_000m, DuracionMinutos = 30 },
                new Servicio { Id = 2, Nombre = "Vacunación", Descripcion = "Aplicación de vacunas según el esquema", Precio = 12_000m, DuracionMinutos = 20 },
                new Servicio { Id = 3, Nombre = "Desparasitación", Descripcion = "Desparasitación interna y externa", Precio = 8_000m, DuracionMinutos = 15 },
                new Servicio { Id = 4, Nombre = "Baño y corte", Descripcion = "Baño, corte de pelo y de uñas", Precio = 18_000m, DuracionMinutos = 60 },
                new Servicio { Id = 5, Nombre = "Cirugía menor", Descripcion = "Procedimientos quirúrgicos sencillos", Precio = 65_000m, DuracionMinutos = 90 });

            var idCliente1 = CrearId("b1000000", 1);
            var idCliente2 = CrearId("b1000000", 2);
            var idCliente3 = CrearId("b1000000", 3);
            var idCliente4 = CrearId("b1000000", 4);
            var idCliente5 = CrearId("b1000000", 5);

            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { Id = idCliente1, Identificacion = "1-0987-0654", Nombre = "María", Apellidos = "Fernández Solís", Telefono = "8888-1234", Correo = "maria.fernandez@gmail.com", Direccion = "San José, Curridabat" },
                new Cliente { Id = idCliente2, Identificacion = "4-0456-0789", Nombre = "José Pablo", Apellidos = "Jiménez Rojas", Telefono = "8712-3344", Correo = "jpjimenez@hotmail.com", Direccion = "Heredia, Santo Domingo" },
                new Cliente { Id = idCliente3, Identificacion = "1-1122-0334", Nombre = "Ana Lucía", Apellidos = "Vargas Mora", Telefono = "8320-5566", Direccion = "San José, Moravia" },
                new Cliente { Id = idCliente4, Identificacion = "3-0567-0123", Nombre = "Carlos", Apellidos = "Quesada Brenes", Telefono = "7011-2233", Correo = "carlos.quesada@gmail.com", Direccion = "Cartago, Tres Ríos" },
                new Cliente { Id = idCliente5, Identificacion = "1-1456-0890", Nombre = "Daniela", Apellidos = "Chaves Ureña", Telefono = "6045-7788", Correo = "dchaves@yahoo.com" });

            var idMax = CrearId("c1000000", 1);
            var idLuna = CrearId("c1000000", 2);
            var idRocky = CrearId("c1000000", 3);
            var idMichi = CrearId("c1000000", 4);
            var idPaco = CrearId("c1000000", 5);
            var idCanela = CrearId("c1000000", 6);
            var idCopito = CrearId("c1000000", 7);

            modelBuilder.Entity<Mascota>().HasData(
                new Mascota { Id = idMax, ClienteId = idCliente1, EspecieId = 1, Nombre = "Max", Raza = "Labrador", Sexo = "M", FechaNacimiento = new DateTime(2020, 3, 15), Peso = 28.5m },
                new Mascota { Id = idLuna, ClienteId = idCliente1, EspecieId = 2, Nombre = "Luna", Raza = "Siamés", Sexo = "H", FechaNacimiento = new DateTime(2021, 7, 2), Peso = 4.2m },
                new Mascota { Id = idRocky, ClienteId = idCliente2, EspecieId = 1, Nombre = "Rocky", Raza = "Zaguate", Sexo = "M", FechaNacimiento = new DateTime(2019, 11, 20), Peso = 15m },
                new Mascota { Id = idMichi, ClienteId = idCliente3, EspecieId = 2, Nombre = "Michi", Sexo = "H", FechaNacimiento = new DateTime(2022, 1, 10), Peso = 3.8m },
                new Mascota { Id = idPaco, ClienteId = idCliente4, EspecieId = 3, Nombre = "Paco", Raza = "Perico", Sexo = "M", FechaNacimiento = new DateTime(2018, 5, 5), Peso = 0.3m },
                new Mascota { Id = idCanela, ClienteId = idCliente4, EspecieId = 1, Nombre = "Canela", Raza = "Beagle", Sexo = "H", FechaNacimiento = new DateTime(2023, 2, 14), Peso = 10.2m },
                new Mascota { Id = idCopito, ClienteId = idCliente5, EspecieId = 4, Nombre = "Copito", Raza = "Cabeza de león", Sexo = "M", FechaNacimiento = new DateTime(2024, 4, 1), Peso = 1.8m });

            modelBuilder.Entity<Cita>().HasData(
                new Cita { Id = CrearId("d1000000", 1), MascotaId = idMax, VeterinarioId = idAriana, ServicioId = 1, FechaHora = new DateTime(2026, 11, 5, 9, 0, 0), Estado = EstadoCita.Atendida, Motivo = "Revisión anual", Diagnostico = "Paciente sano, control en 6 meses", Precio = 15_000m },
                new Cita { Id = CrearId("d1000000", 2), MascotaId = idMax, VeterinarioId = idAriana, ServicioId = 2, FechaHora = new DateTime(2026, 11, 5, 9, 30, 0), Estado = EstadoCita.Atendida, Motivo = "Vacuna antirrábica", Diagnostico = "Se aplicó la vacuna sin reacciones", Precio = 12_000m },
                new Cita { Id = CrearId("d1000000", 3), MascotaId = idLuna, VeterinarioId = idCarlos, ServicioId = 3, FechaHora = new DateTime(2026, 11, 10, 10, 0, 0), Estado = EstadoCita.Atendida, Motivo = "Desparasitación de rutina", Diagnostico = "Se aplicó desparasitante, repetir en 3 meses", Precio = 8_000m },
                new Cita { Id = CrearId("d1000000", 4), MascotaId = idRocky, VeterinarioId = idAriana, ServicioId = 1, FechaHora = new DateTime(2026, 11, 18, 14, 0, 0), Estado = EstadoCita.Atendida, Motivo = "Cojea de la pata trasera", Diagnostico = "Esguince leve, reposo y antiinflamatorio por 5 días", Precio = 15_000m },
                new Cita { Id = CrearId("d1000000", 5), MascotaId = idPaco, VeterinarioId = idCarlos, ServicioId = 1, FechaHora = new DateTime(2026, 11, 20, 11, 0, 0), Estado = EstadoCita.Cancelada, Motivo = "Se le caen las plumas", Precio = 15_000m },
                new Cita { Id = CrearId("d1000000", 6), MascotaId = idCanela, VeterinarioId = idAriana, ServicioId = 4, FechaHora = new DateTime(2026, 12, 11, 9, 0, 0), Estado = EstadoCita.Programada, Motivo = "Baño y corte de uñas", Precio = 18_000m },
                new Cita { Id = CrearId("d1000000", 7), MascotaId = idMichi, VeterinarioId = idCarlos, ServicioId = 2, FechaHora = new DateTime(2026, 12, 11, 10, 0, 0), Estado = EstadoCita.Programada, Motivo = "Vacuna triple felina", Precio = 12_000m },
                new Cita { Id = CrearId("d1000000", 8), MascotaId = idRocky, VeterinarioId = idCarlos, ServicioId = 5, FechaHora = new DateTime(2026, 12, 15, 8, 0, 0), Estado = EstadoCita.Programada, Motivo = "Extracción de un quiste en el lomo", Precio = 65_000m });
        }
    }
}
