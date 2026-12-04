CREATE TABLE ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon VARCHAR(30) NOT NULL,
    MaDonGia INT NULL,
    BacThu INT NOT NULL,
    TenBac NVARCHAR(100) NOT NULL,
    SoM3Tinh INT NOT NULL,
    DonGiaApDung DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,

    CONSTRAINT CK_ChiTietHoaDon_BacThu CHECK (BacThu >= 1),
    CONSTRAINT CK_ChiTietHoaDon_SoM3Tinh CHECK (SoM3Tinh > 0),
    CONSTRAINT CK_ChiTietHoaDon_DonGiaApDung CHECK (DonGiaApDung >= 0),
    CONSTRAINT CK_ChiTietHoaDon_ThanhTien CHECK (ThanhTien >= 0)
);
GO

-- ============================================================
-- PHẦN 2: CÁC KHÓA NGOẠI (Chạy ngay được vì đã có HoaDon và DonGiaBacThang)
-- ============================================================
ALTER TABLE ChiTietHoaDon
ADD CONSTRAINT FK_ChiTietHoaDon_HoaDon
        FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    CONSTRAINT FK_ChiTietHoaDon_DonGiaBacThang
        FOREIGN KEY (MaDonGia) REFERENCES DonGiaBacThang(MaDonGia);
GO