IF DB_ID('StokTakipDB') IS NULL
BEGIN
    CREATE DATABASE StokTakipDB;
END
GO

USE StokTakipDB;
GO

IF OBJECT_ID('Urunler', 'U') IS NOT NULL
BEGIN
    DROP TABLE Urunler;
END
GO

CREATE TABLE Urunler
(
    UrunID INT IDENTITY(1,1) PRIMARY KEY,
    UrunAdi NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50) NOT NULL,
    Stok INT NOT NULL,
    Fiyat DECIMAL(10,2) NOT NULL,
    EklenmeTarihi DATETIME DEFAULT GETDATE()
);
GO

INSERT INTO Urunler (UrunAdi, Kategori, Stok, Fiyat) VALUES
('Klavye', 'Bilgisayar', 15, 650.00),
('Mouse', 'Bilgisayar', 25, 320.00),
('Monitör', 'Bilgisayar', 8, 4500.00),
('USB Bellek', 'Depolama', 40, 180.00),
('SSD 500GB', 'Depolama', 12, 1400.00),
('Kulaklık', 'Aksesuar', 18, 750.00),
('Webcam', 'Aksesuar', 7, 900.00),
('HDMI Kablo', 'Kablo', 30, 120.00),
('Laptop Standı', 'Aksesuar', 10, 500.00),
('Termal Macun', 'Bakım', 20, 160.00);
GO

SELECT * FROM Urunler;
