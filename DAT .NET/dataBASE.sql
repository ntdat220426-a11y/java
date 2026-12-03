CREATE DATABASE QuanLyHocTapSinhVien
GO

USE QuanLyHocTapSinhVien
GO

DROP TABLE IF EXISTS DangKyMonHoc
DROP TABLE IF EXISTS SinhVien
DROP TABLE IF EXISTS MonHoc
DROP TABLE IF EXISTS HocKy
GO

CREATE TABLE SinhVien
(
    Masv VARCHAR(20) PRIMARY KEY,
    Hoten NVARCHAR(100) NOT NULL,
    Gioitinh NVARCHAR(10),
    Ngaysinh DATE,
    Lop NVARCHAR(50)
)
GO

CREATE TABLE MonHoc
(
    Mamon VARCHAR(20) PRIMARY KEY,
    Tenmon NVARCHAR(100) NOT NULL,
    Sotinchi INT NOT NULL
)
GO

CREATE TABLE HocKy
(
    Mahocky VARCHAR(20) PRIMARY KEY,
    Tenhocky NVARCHAR(50) NOT NULL,
    Namhoc NVARCHAR(20) NOT NULL
)
GO

CREATE TABLE DangKyMonHoc
(
    Masv VARCHAR(20),
    Mahocky VARCHAR(20),
    Mamon VARCHAR(20),
    Ngaydangky DATE DEFAULT GETDATE(),

    PRIMARY KEY (Masv, Mahocky, Mamon),

    FOREIGN KEY (Masv) REFERENCES SinhVien(Masv),
    FOREIGN KEY (Mahocky) REFERENCES HocKy(Mahocky),
    FOREIGN KEY (Mamon) REFERENCES MonHoc(Mamon)
)
GO
DROP TABLE IF EXISTS TaiKhoan
GO

CREATE TABLE TaiKhoan
(
    Matk INT IDENTITY(1,1) PRIMARY KEY,
    Tentaikhoan NVARCHAR(50) NOT NULL UNIQUE,
    Matkhau NVARCHAR(20) NOT NULL
)
GO


-- 1. THEM DU LIEU SINH VIEN
INSERT INTO SinhVien (Masv, Hoten, Gioitinh, Ngaysinh, Lop)
VALUES
('SV001', N'Nguyen Van An', N'Nam', '2004-05-12', N'CNTT1'),
('SV002', N'Tran Thi Binh', N'Nu', '2004-08-20', N'CNTT1'),
('SV003', N'Le Van Cuong', N'Nam', '2004-03-15', N'CNTT2'),
('SV004', N'Pham Thi Dung', N'Nu', '2004-11-25', N'CNTT2'),
('SV005', N'Hoang Van Em', N'Nam', '2004-06-10', N'CNTT1')
GO

-- 2. THEM DU LIEU MON HOC
INSERT INTO MonHoc (Mamon, Tenmon, Sotinchi)
VALUES
('MH001', N'Lap trinh C#', 3),
('MH002', N'Co so du lieu', 3),
('MH003', N'Cau truc du lieu', 3),
('MH004', N'Mang may tinh', 3),
('MH005', N'Cong nghe phan mem', 3)
GO

-- 3. THEM DU LIEU HOC KY
INSERT INTO HocKy (Mahocky, Tenhocky, Namhoc)
VALUES
('HK001', N'Hoc ky 1', N'2025-2026'),
('HK002', N'Hoc ky 2', N'2025-2026'),
('HK003', N'Hoc ky 3', N'2025-2026')
GO

-- 4. THEM DU LIEU DANG KY MON HOC
INSERT INTO DangKyMonHoc (Masv, Mahocky, Mamon)
VALUES
('SV001', 'HK001', 'MH001'),
('SV001', 'HK001', 'MH002'),
('SV002', 'HK001', 'MH003'),
('SV003', 'HK002', 'MH001'),
('SV004', 'HK002', 'MH004')
GO
INSERT INTO TaiKhoan (Matk, Tentaikhoan, Matkhau)
VALUES (1, 'Admin', '123456')

SELECT * FROM SinhVien
SELECT * FROM MonHoc
SELECT * FROM HocKy
SELECT * FROM DangKyMonHoc
SELECT * FROM TaiKhoan
GO

