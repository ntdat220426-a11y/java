USE QuanLyHocTapSinhVien;
GO

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        Tentaikhoan NVARCHAR(50) NOT NULL PRIMARY KEY,
        Matkhau NVARCHAR(100) NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE Tentaikhoan = N'admin')
BEGIN
    INSERT INTO dbo.TaiKhoan (Tentaikhoan, Matkhau)
    VALUES (N'admin', N'123456');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE Tentaikhoan = N'sinhvien')
BEGIN
    INSERT INTO dbo.TaiKhoan (Tentaikhoan, Matkhau)
    VALUES (N'sinhvien', N'123456');
END;
GO
