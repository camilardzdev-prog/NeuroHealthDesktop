-- Ejecutar una sola vez en una base vacía de demostración.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
CREATE TABLE dbo.Pacientes (
    IdPaciente int IDENTITY PRIMARY KEY,
    Dni bigint NOT NULL UNIQUE CHECK (Dni BETWEEN 10000000 AND 99999999),
    NombreApellido nvarchar(120) NOT NULL,
    Edad int NOT NULL CHECK (Edad BETWEEN 1 AND 120),
    TipoPaciente nvarchar(20) NOT NULL,
    Motivo nvarchar(50) NOT NULL,
    Pulso int NOT NULL CHECK (Pulso BETWEEN 1 AND 250),
    Temperatura decimal(4,1) NOT NULL CHECK (Temperatura > 0 AND Temperatura <= 50),
    Presion nvarchar(10) NOT NULL,
    Saturacion int NOT NULL CHECK (Saturacion BETWEEN 1 AND 100),
    Dolor int NOT NULL CHECK (Dolor BETWEEN 0 AND 10),
    FechaIngreso datetime2 NOT NULL,
    Nivel nvarchar(20) NOT NULL CHECK (Nivel IN ('SinEvaluar','Verde','Amarillo','Rojo')),
    RequiereCamilla bit NULL,
    AdultoResponsable nvarchar(120) NULL,
    CHECK ((TipoPaciente = 'Guardia' AND RequiereCamilla IS NOT NULL AND AdultoResponsable IS NULL)
        OR (TipoPaciente = 'Pediatrico' AND RequiereCamilla IS NULL AND AdultoResponsable IS NOT NULL))
);
CREATE TABLE dbo.Observaciones (
    Id int IDENTITY PRIMARY KEY,
    DniPaciente bigint NOT NULL REFERENCES dbo.Pacientes(Dni),
    Fecha datetime2 NOT NULL,
    Texto nvarchar(2000) NOT NULL
);
CREATE INDEX IX_Observaciones_Dni_Fecha ON dbo.Observaciones(DniPaciente, Fecha DESC);
COMMIT;
