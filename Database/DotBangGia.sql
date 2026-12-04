CREATE TABLE DotBangGia(
MaDotGia INT IDENTITY(1,1) PRIMARY KEY,
TenDotGia NVARCHAR(150) NOT NULL,
NgayHieuLuc DATE NOT NULL,
NgayHetHieuLuc DATE NULL,
TrangThai NVARCHAR(25) NOT NULL CONSTRAINT DF_DotBangGia DEFAULT N'Nháp',
MaNVDuyet VARCHAR (20) NULL,
NgayDuyet DATETIME NULL,
CONSTRAINT CK_DotBangGia_TrangThai
CHECK (TrangThai IN (N'Nháp', N'Đang áp dụng', N'Hết hiệu lực')),
CONSTRAINT CK_DotBangGia_ThoiGian
CHECK (NgayHetHieuLuc IS NULL OR NgayHetHieuLuc>= NgayHieuLuc)
);
GO
--Chạy cái này để nối khoá ngoại với bảng NhanVien--
Alter table DotBangGia
ADD CONSTRAINT FK_DotBangGia_NhanVien
Foreign key (MaNVDuyet) REFERENCES NhanVien(MaNV);
GO