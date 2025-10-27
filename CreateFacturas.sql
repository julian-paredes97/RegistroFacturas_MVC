CREATE DATABASE RegistroFacturasDb;
GO
USE RegistroFacturasDb;
GO

CREATE TABLE Facturas (
    FacturaId INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    DocumentoCliente VARCHAR(15) NOT NULL,
    Nombres VARCHAR(150) NULL,
    Apellidos VARCHAR(150) NULL,
    Direccion VARCHAR(250) NULL,
    Telefono VARCHAR(50) NULL,
    ValorBruto MONEY NOT NULL,
    Descuento MONEY NOT NULL,
    IVA MONEY NOT NULL,
    ValorTotal MONEY NOT NULL
);

CREATE TABLE FacturaItems (
    ItemId INT IDENTITY(1,1) PRIMARY KEY,
    FacturaId INT NOT NULL,
    CodigoArticulo INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario MONEY NOT NULL,
    Subtotal MONEY NOT NULL,
    FOREIGN KEY (FacturaId) REFERENCES Facturas(FacturaId) ON DELETE CASCADE
);