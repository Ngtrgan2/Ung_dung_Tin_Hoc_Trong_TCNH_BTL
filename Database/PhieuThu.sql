CREATE TABLE PhieuThu (
MaPhieuThu VARCHAR(30) PRIMARY KEY,
MaHoaDon VARCHAR(30) NOT NULL,
NgayThu DATETIME NOT NULL CONSTRAINT DF_PhieuThu_NgayThu DEFAULT GETDATE(),
SoTienThu DECIMAL(18,0) NOT NULL,
HinhThucTT NVARCHAR(30) NOT NULL,
MaGiaoDich VARCHAR(100) NULL,
MaNVThu VARCHAR(20) NOT NULL,
GhiChu NVARCHAR(255) NULL,
TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_PhieuThu_TrangThai DEFAULT N'Hợp lệ',
LyDoHuy NVARCHAR(255) NULL,
MaNVHuy VARCHAR(20) NULL,
NgayHuy DATETIME NULL,
CONSTRAINT CK_PhieuThu_SoTienThu CHECK (SoTienThu > 0),
CONSTRAINT CK_PhieuThu_HinhThucTT CHECK (HinhThucTT IN (N'Tiền mặt', N'Chuyển khoản', N'VietQR')),
CONSTRAINT CK_PhieuThu_TrangThai CHECK (TrangThai IN (N'Hợp lệ', N'Đã hủy')),
CONSTRAINT CK_PhieuThu_LyDoHuy CHECK (TrangThai <> N'Đã hủy' OR (LyDoHuy IS NOT NULL AND LEN(LTRIM(RTRIM(LyDoHuy))) > 0))
);
GO

ALTER TABLE PhieuThu
ADD CONSTRAINT FK_PhieuThu_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
CONSTRAINT FK_PhieuThu_NhanVienThu FOREIGN KEY (MaNVThu) REFERENCES NhanVien(MaNV),
CONSTRAINT FK_PhieuThu_NhanVienHuy FOREIGN KEY (MaNVHuy) REFERENCES NhanVien(MaNV);
GO

CREATE TRIGGER TRG_PhieuThu_DongBoHoaDon
ON PhieuThu
AFTER INSERT, UPDATE
AS
BEGIN
SET NOCOUNT ON;
DECLARE @AffectedHD TABLE (MaHoaDon VARCHAR(30) PRIMARY KEY);
INSERT INTO @AffectedHD (MaHoaDon)
SELECT DISTINCT MaHoaDon FROM inserted
UNION
SELECT DISTINCT MaHoaDon FROM deleted;

IF EXISTS (
SELECT 1
FROM HoaDon hd
JOIN @AffectedHD a ON hd.MaHoaDon = a.MaHoaDon
WHERE hd.TrangThai IN (N'Nháp', N'Đã hủy')
AND EXISTS (
SELECT 1 FROM PhieuThu pt
WHERE pt.MaHoaDon = hd.MaHoaDon AND pt.TrangThai = N'Hợp lệ'
)
)
BEGIN
RAISERROR(N'Lỗi nghiệp vụ: Chỉ được thu tiền cho hóa đơn đã phát hành và chưa bị hủy!', 16, 1);
ROLLBACK TRANSACTION;
RETURN;
END;

;WITH TongThuHD AS (
SELECT
a.MaHoaDon,
ISNULL(SUM(CASE WHEN pt.TrangThai = N'Hợp lệ' THEN pt.SoTienThu ELSE 0 END), 0) AS TongThu
FROM @AffectedHD a
LEFT JOIN PhieuThu pt ON a.MaHoaDon = pt.MaHoaDon
GROUP BY a.MaHoaDon
)
IF EXISTS (
SELECT 1
FROM TongThuHD t
JOIN HoaDon hd ON t.MaHoaDon = hd.MaHoaDon
WHERE t.TongThu > hd.TongTienThanhToan
)
BEGIN
RAISERROR(N'Lỗi nghiệp vụ: Tổng số tiền thu vượt quá số tiền còn phải thanh toán của hóa đơn!', 16, 1);
ROLLBACK TRANSACTION;
RETURN;
END;

;WITH TongThuHD AS (
SELECT
a.MaHoaDon,
ISNULL(SUM(CASE WHEN pt.TrangThai = N'Hợp lệ' THEN pt.SoTienThu ELSE 0 END), 0) AS TongThu
FROM @AffectedHD a
LEFT JOIN PhieuThu pt ON a.MaHoaDon = pt.MaHoaDon
GROUP BY a.MaHoaDon
)
UPDATE hd
SET
hd.SoTienDaThu = t.TongThu,
hd.TrangThai = CASE
WHEN t.TongThu = 0 THEN N'Chưa thanh toán'
WHEN t.TongThu < hd.TongTienThanhToan THEN N'Thanh toán một phần'
ELSE N'Đã thanh toán'
END
FROM HoaDon hd
JOIN TongThuHD t ON hd.MaHoaDon = t.MaHoaDon
WHERE hd.TrangThai <> N'Đã hủy';
END;
GO

CREATE TRIGGER TRG_PhieuThu_CamXoa
ON PhieuThu
INSTEAD OF DELETE
AS
BEGIN
SET NOCOUNT ON;
RAISERROR(N'Cấm xóa vật lý phiếu thu! Vui lòng chuyển trạng thái sang Đã hủy có phê duyệt.', 16, 1);
ROLLBACK TRANSACTION;
END;
GO