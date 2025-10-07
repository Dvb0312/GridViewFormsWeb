-- Script para crear la base de datos y tabla de Personas
-- SQL Server

-- Crear la base de datos
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'CRUDPersonasDB')
BEGIN
    CREATE DATABASE CRUDPersonasDB;
END
GO

USE CRUDPersonasDB;
GO

-- Crear la tabla Personas
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Personas')
BEGIN
    CREATE TABLE Personas (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nombre NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        Edad INT NOT NULL,
        FechaCreacion DATETIME DEFAULT GETDATE(),
        CONSTRAINT CK_Edad CHECK (Edad >= 18 AND Edad <= 100),
        CONSTRAINT UQ_Email UNIQUE (Email)
    );
END
GO

-- Insertar datos de ejemplo
INSERT INTO Personas (Nombre, Email, Edad) VALUES
('Karla Brenes', 'kbrenesc@gmail.com', 27),
('Adrian Cascante', 'adrianc@gmail.com', 30) ;
GO

-- Verificar los datos insertados
SELECT * FROM Personas;
GO
