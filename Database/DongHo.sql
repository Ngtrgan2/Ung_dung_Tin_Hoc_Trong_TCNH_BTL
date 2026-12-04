CREATE TABLE DongHo (
MaDongHo VARCHAR(20) PRIMARY KEY,
MaHopDong VARCHAR(25) NOT NULL,
SoSeri VARCHAR(50) NOT NULL CONSTRAINT UQ_DongHo_SoSeri UNIQUE,
ChiSoBanDau INT NOT NULL CONSTRAINT DF_DongHo_ChiSoBanDau DEFAULT 0,
ChiSoCuoiCung INT NULL,
HeSoQuayVong INT NOT NULL CONSTRAINT DF_DongHo_HeSoQuayVong DEFAULT 10000,
NgayLapDat DATE NOT NULL,
HanKiemDinh DATE NULL,
NgayThaoGo DATE NULL,
TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_DongHo_TrangThai DEFAULT N'Hoạt động',
CONSTRAINT CK_DongHo_ChiSoBanDau CHECK (ChiSoBanDau >= 0),
CONSTRAINT CK_DongHo_ChiSoCuoiCung CHECK (ChiSoCuoiCung IS NULL OR ChiSoCuoiCung >= 0),
CONSTRAINT CK_DongHo_HeSoQuayVong CHECK (HeSoQuayVong > 0),
CONSTRAINT CK_DongHo_NgayThaoGo CHECK (NgayThaoGo IS NULL OR NgayThaoGo >= NgayLapDat),
CONSTRAINT CK_DongHo_HanKiemDinh CHECK (HanKiemDinh IS NULL OR HanKiemDinh >= NgayLapDat),
CONSTRAINT CK_DongHo_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Đã thay thế', N'Hỏng/Ngừng sử dụng'))
);
GO

CREATE UNIQUE INDEX UX_DongHo_HopDong_Active
ON DongHo (MaHopDong)
WHERE TrangThai = N'Hoạt động';
GO

ALTER TABLE DongHo
ADD CONSTRAINT FK_DongHo_HopDong FOREIGN KEY (MaHopDong) REFERENCES HopDong(MaHopDong);
GO