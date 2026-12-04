CREATE TABLE DonGiaBacThang (
MaDonGia INT IDENTITY(1,1) PRIMARY KEY,
MaDotGia INT NOT NULL,
MaLoaiKH VARCHAR(20) NOT NULL,
BacThu INT NOT NULL,
TenBac NVARCHAR(100) NOT NULL,
TuM3 INT NOT NULL,
DenM3 INT NULL,
DinhMucM3 INT NULL,
DongGia DECIMAL(18,0) NOT NULL,
CONSTRAINT CK_DongGiaBacThang_BacThu CHECK (BacThu >= 1),
CONSTRAINT CK_DongGiaBacThang_TuM3 CHECK (TuM3 >= 0),
CONSTRAINT CK_DongGiaBacThang_DenM3 CHECK (DenM3 IS NULL OR DenM3 > TuM3),
CONSTRAINT CK_DongGiaBacThang_DinhMucM3 CHECK (DinhMucM3 IS NULL OR DinhMucM3 > 0),
CONSTRAINT CK_DongGiaBacThang_DonGia CHECK (DonGia >= 0),
CONSTRAINT UQ_DonGiaBacThang_DotGia_LoaiKH_BacThu UNIQUE (MaDotGia, MaLoaiKH,BacThu)
);
GO

--kết nối với bảng DotBangGia--
ALTER TABLE DonGiaBacThang
ADD CONSTRAINT FK_DonGiaBacThang_DotBangGia
FOREIGN KEY (MaDotGia) REFERENCES DotBangGia(MaDotGia);
GO
-- chạy sau khi gộp xong bảng LoaiKhachHang--
ALTER TABLE DonGiaBacThang
ADD CONSTRAINT FK_DonGiaBacThang_LoaiKhachHang
FOREIGN KEY (MaLoaiKH) REFERENCES LoaiKhachHang(MaLoaiKH);
GO