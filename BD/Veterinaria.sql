CREATE DATABASE VeterinariaHuellitas;
GO

USE VeterinariaHuellitas;
GO

CREATE TABLE [__EFMigrationsHistory] (
    [MigrationId] nvarchar(150) NOT NULL,
    [ProductVersion] nvarchar(32) NOT NULL,
    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
);
GO

-- Tablas

CREATE TABLE [Roles] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Usuarios] (
    [Id] uniqueidentifier NOT NULL,
    [NombreCompleto] nvarchar(100) NOT NULL,
    [Correo] nvarchar(150) NOT NULL,
    [Contrasena] nvarchar(64) NOT NULL,
    [RolId] int NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Usuarios_Roles_RolId] FOREIGN KEY ([RolId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Clientes] (
    [Id] uniqueidentifier NOT NULL,
    [Identificacion] nvarchar(20) NOT NULL,
    [Nombre] nvarchar(60) NOT NULL,
    [Apellidos] nvarchar(80) NOT NULL,
    [Telefono] nvarchar(20) NOT NULL,
    [Correo] nvarchar(150) NULL,
    [Direccion] nvarchar(250) NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Especies] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_Especies] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Mascotas] (
    [Id] uniqueidentifier NOT NULL,
    [ClienteId] uniqueidentifier NOT NULL,
    [EspecieId] int NOT NULL,
    [Nombre] nvarchar(60) NOT NULL,
    [Raza] nvarchar(60) NULL,
    [Sexo] nvarchar(1) NOT NULL,
    [FechaNacimiento] date NULL,
    [Peso] decimal(6,2) NULL,
    [Activa] bit NOT NULL,
    CONSTRAINT [PK_Mascotas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Mascotas_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Mascotas_Especies_EspecieId] FOREIGN KEY ([EspecieId]) REFERENCES [Especies] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Servicios] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(80) NOT NULL,
    [Descripcion] nvarchar(300) NULL,
    [Precio] decimal(10,2) NOT NULL,
    [DuracionMinutos] int NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Servicios] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Citas] (
    [Id] uniqueidentifier NOT NULL,
    [MascotaId] uniqueidentifier NOT NULL,
    [VeterinarioId] uniqueidentifier NOT NULL,
    [ServicioId] int NOT NULL,
    [FechaHora] datetime2 NOT NULL,
    [Estado] int NOT NULL,
    [Motivo] nvarchar(300) NOT NULL,
    [Diagnostico] nvarchar(1000) NULL,
    [Precio] decimal(10,2) NOT NULL,
    CONSTRAINT [PK_Citas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Citas_Mascotas_MascotaId] FOREIGN KEY ([MascotaId]) REFERENCES [Mascotas] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Citas_Servicios_ServicioId] FOREIGN KEY ([ServicioId]) REFERENCES [Servicios] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Citas_Usuarios_VeterinarioId] FOREIGN KEY ([VeterinarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
);
GO

-- Índices

CREATE INDEX [IX_Citas_MascotaId] ON [Citas] ([MascotaId]);
CREATE INDEX [IX_Citas_ServicioId] ON [Citas] ([ServicioId]);
CREATE INDEX [IX_Citas_VeterinarioId_FechaHora] ON [Citas] ([VeterinarioId], [FechaHora]);
CREATE UNIQUE INDEX [IX_Clientes_Identificacion] ON [Clientes] ([Identificacion]);
CREATE INDEX [IX_Mascotas_ClienteId] ON [Mascotas] ([ClienteId]);
CREATE INDEX [IX_Mascotas_EspecieId] ON [Mascotas] ([EspecieId]);
CREATE UNIQUE INDEX [IX_Servicios_Nombre] ON [Servicios] ([Nombre]);
CREATE UNIQUE INDEX [IX_Usuarios_Correo] ON [Usuarios] ([Correo]);
CREATE INDEX [IX_Usuarios_RolId] ON [Usuarios] ([RolId]);
GO

-- Procedimientos almacenados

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
END
GO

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
END
GO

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
END
GO

-- Datos iniciales

SET IDENTITY_INSERT [Roles] ON;
INSERT INTO [Roles] ([Id], [Nombre])
VALUES (1, N'Administrador'),
(2, N'Recepcionista'),
(3, N'Veterinario');
SET IDENTITY_INSERT [Roles] OFF;
GO

INSERT INTO [Usuarios] ([Id], [Activo], [Contrasena], [Correo], [NombreCompleto], [RolId])
VALUES ('a1000000-0000-0000-0000-000000000001', CAST(1 AS bit), N'3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800', N'admin@huellitas.com', N'Luis Arias', 1),
('a1000000-0000-0000-0000-000000000002', CAST(1 AS bit), N'3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800', N'recepcion@huellitas.com', N'Sofía Rojas', 2),
('a1000000-0000-0000-0000-000000000003', CAST(1 AS bit), N'3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800', N'veterinario@huellitas.com', N'Dra. Ariana Mora', 3),
('a1000000-0000-0000-0000-000000000004', CAST(1 AS bit), N'3cfb55c812ac04193764b1d9ff8bbe53e6b4a926d09d3d60afc05d676685f800', N'vet2@huellitas.com', N'Dr. Carlos Vargas', 3);
GO

INSERT INTO [Clientes] ([Id], [Activo], [Apellidos], [Correo], [Direccion], [Identificacion], [Nombre], [Telefono])
VALUES ('b1000000-0000-0000-0000-000000000001', CAST(1 AS bit), N'Fernández Solís', N'maria.fernandez@gmail.com', N'San José, Curridabat', N'1-0987-0654', N'María', N'8888-1234'),
('b1000000-0000-0000-0000-000000000002', CAST(1 AS bit), N'Jiménez Rojas', N'jpjimenez@hotmail.com', N'Heredia, Santo Domingo', N'4-0456-0789', N'José Pablo', N'8712-3344'),
('b1000000-0000-0000-0000-000000000003', CAST(1 AS bit), N'Vargas Mora', NULL, N'San José, Moravia', N'1-1122-0334', N'Ana Lucía', N'8320-5566'),
('b1000000-0000-0000-0000-000000000004', CAST(1 AS bit), N'Quesada Brenes', N'carlos.quesada@gmail.com', N'Cartago, Tres Ríos', N'3-0567-0123', N'Carlos', N'7011-2233'),
('b1000000-0000-0000-0000-000000000005', CAST(1 AS bit), N'Chaves Ureña', N'dchaves@yahoo.com', NULL, N'1-1456-0890', N'Daniela', N'6045-7788');
GO

SET IDENTITY_INSERT [Especies] ON;
INSERT INTO [Especies] ([Id], [Nombre])
VALUES (1, N'Perro'),
(2, N'Gato'),
(3, N'Ave'),
(4, N'Conejo'),
(5, N'Otro');
SET IDENTITY_INSERT [Especies] OFF;
GO

INSERT INTO [Mascotas] ([Id], [Activa], [ClienteId], [EspecieId], [FechaNacimiento], [Nombre], [Peso], [Raza], [Sexo])
VALUES ('c1000000-0000-0000-0000-000000000001', CAST(1 AS bit), 'b1000000-0000-0000-0000-000000000001', 1, '2020-03-15', N'Max', 28.5, N'Labrador', N'M'),
('c1000000-0000-0000-0000-000000000002', CAST(1 AS bit), 'b1000000-0000-0000-0000-000000000001', 2, '2021-07-02', N'Luna', 4.2, N'Siamés', N'H'),
('c1000000-0000-0000-0000-000000000003', CAST(1 AS bit), 'b1000000-0000-0000-0000-000000000002', 1, '2019-11-20', N'Rocky', 15.0, N'Zaguate', N'M'),
('c1000000-0000-0000-0000-000000000004', CAST(1 AS bit), 'b1000000-0000-0000-0000-000000000003', 2, '2022-01-10', N'Michi', 3.8, NULL, N'H'),
('c1000000-0000-0000-0000-000000000005', CAST(1 AS bit), 'b1000000-0000-0000-0000-000000000004', 3, '2018-05-05', N'Paco', 0.3, N'Perico', N'M'),
('c1000000-0000-0000-0000-000000000006', CAST(1 AS bit), 'b1000000-0000-0000-0000-000000000004', 1, '2023-02-14', N'Canela', 10.2, N'Beagle', N'H'),
('c1000000-0000-0000-0000-000000000007', CAST(1 AS bit), 'b1000000-0000-0000-0000-000000000005', 4, '2024-04-01', N'Copito', 1.8, N'Cabeza de león', N'M');
GO

SET IDENTITY_INSERT [Servicios] ON;
INSERT INTO [Servicios] ([Id], [Activo], [Descripcion], [DuracionMinutos], [Nombre], [Precio])
VALUES (1, CAST(1 AS bit), N'Revisión general del paciente', 30, N'Consulta general', 15000.0),
(2, CAST(1 AS bit), N'Aplicación de vacunas según el esquema', 20, N'Vacunación', 12000.0),
(3, CAST(1 AS bit), N'Desparasitación interna y externa', 15, N'Desparasitación', 8000.0),
(4, CAST(1 AS bit), N'Baño, corte de pelo y de uñas', 60, N'Baño y corte', 18000.0),
(5, CAST(1 AS bit), N'Procedimientos quirúrgicos sencillos', 90, N'Cirugía menor', 65000.0);
SET IDENTITY_INSERT [Servicios] OFF;
GO

INSERT INTO [Citas] ([Id], [Diagnostico], [Estado], [FechaHora], [MascotaId], [Motivo], [Precio], [ServicioId], [VeterinarioId])
VALUES ('d1000000-0000-0000-0000-000000000001', N'Paciente sano, control en 6 meses', 2, '2026-11-05T09:00:00.0000000', 'c1000000-0000-0000-0000-000000000001', N'Revisión anual', 15000.0, 1, 'a1000000-0000-0000-0000-000000000003'),
('d1000000-0000-0000-0000-000000000002', N'Se aplicó la vacuna sin reacciones', 2, '2026-11-05T09:30:00.0000000', 'c1000000-0000-0000-0000-000000000001', N'Vacuna antirrábica', 12000.0, 2, 'a1000000-0000-0000-0000-000000000003'),
('d1000000-0000-0000-0000-000000000003', N'Se aplicó desparasitante, repetir en 3 meses', 2, '2026-11-10T10:00:00.0000000', 'c1000000-0000-0000-0000-000000000002', N'Desparasitación de rutina', 8000.0, 3, 'a1000000-0000-0000-0000-000000000004'),
('d1000000-0000-0000-0000-000000000004', N'Esguince leve, reposo y antiinflamatorio por 5 días', 2, '2026-11-18T14:00:00.0000000', 'c1000000-0000-0000-0000-000000000003', N'Cojea de la pata trasera', 15000.0, 1, 'a1000000-0000-0000-0000-000000000003'),
('d1000000-0000-0000-0000-000000000005', NULL, 3, '2026-11-20T11:00:00.0000000', 'c1000000-0000-0000-0000-000000000005', N'Se le caen las plumas', 15000.0, 1, 'a1000000-0000-0000-0000-000000000004'),
('d1000000-0000-0000-0000-000000000006', NULL, 1, '2026-12-11T09:00:00.0000000', 'c1000000-0000-0000-0000-000000000006', N'Baño y corte de uñas', 18000.0, 4, 'a1000000-0000-0000-0000-000000000003'),
('d1000000-0000-0000-0000-000000000007', NULL, 1, '2026-12-11T10:00:00.0000000', 'c1000000-0000-0000-0000-000000000004', N'Vacuna triple felina', 12000.0, 2, 'a1000000-0000-0000-0000-000000000004'),
('d1000000-0000-0000-0000-000000000008', NULL, 1, '2026-12-15T08:00:00.0000000', 'c1000000-0000-0000-0000-000000000003', N'Extracción de un quiste en el lomo', 65000.0, 5, 'a1000000-0000-0000-0000-000000000004');
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261128011039_Inicial', N'8.0.31'),
(N'20261128011048_AgregarProcedimientos', N'8.0.31');
GO
