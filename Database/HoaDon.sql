CREATE TABLE HoaDon (
    MaHoaDon VARCHAR(30) PRIMARY KEY,
    MaHopDong VARCHAR(25) NOT NULL,
    MaKH VARCHAR(20) NOT NULL,
    MaDotGia INT NOT NULL,
    KyThang TINYINT NOT NULL,
    KyNam SMALLINT NOT NULL,
    NgayLap DATETIME NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT GETDATE(),
    NgayPhatHanh DATETIME NULL,
    HanThanhToan DATE NOT NULL,
    TongSanLuongM3 INT NOT NULL,
    TyLeVATApDung DECIMAL(5,2) NOT NULL,
    TyLePhiBVMTApDung DECIMAL(5,2) NOT NULL,
    TienNuocTruocThue DECIMAL(18,0) NOT NULL,
    TienVAT DECIMAL(18,0) NOT NULL,
    TienPhiBVMT DECIMAL(18,0) NOT NULL,
    TongTienThanhToan DECIMAL(18,0) NOT NULL,
    SoTienDaThu DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_SoTienDaThu DEFAULT 0,
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT N'Nháp',
    MaNVLap VARCHAR(20) NOT NULL,
    MaHoaDonGoc VARCHAR(30) NULL,
    LyDoHuy NVARCHAR(255) NULL,
    MaNVHuy VARCHAR(20) NULL,
    NgayHuy DATETIME NULL,

    CONSTRAINT CK_HoaDon_KyThang CHECK (KyThang BETWEEN 1 AND 12),
    CONSTRAINT CK_HoaDon_KyNam CHECK (KyNam >= 2000),
    CONSTRAINT CK_HoaDon_TongSanLuongM3 CHECK (TongSanLuongM3 >= 0),
    CONSTRAINT CK_HoaDon_TyLeVAT CHECK (TyLeVATApDung >= 0),
    CONSTRAINT CK_HoaDon_TyLePhiBVMT CHECK (TyLePhiBVMTApDung >= 0),
    CONSTRAINT CK_HoaDon_TienNuocTruocThue CHECK (TienNuocTruocThue >= 0),
    CONSTRAINT CK_HoaDon_TienVAT CHECK (TienVAT >= 0),
    CONSTRAINT CK_HoaDon_TienPhiBVMT CHECK (TienPhiBVMT >= 0),
    CONSTRAINT CK_HoaDon_TongTienThanhToan CHECK (TongTienThanhToan >= 0),
    CONSTRAINT CK_HoaDon_SoTienDaThu CHECK (SoTienDaThu >= 0 AND SoTienDaThu <= TongTienThanhToan),
    CONSTRAINT CK_HoaDon_TrangThai CHECK (
        TrangThai IN (
            N'Nháp',
            N'Chưa thanh toán',
            N'Thanh toán một phần',
            N'Đã thanh toán',
            N'Đã hủy'
        )
    ),
    CONSTRAINT CK_HoaDon_LyDoHuy CHECK (
        TrangThai <> N'Đã hủy'
        OR (LyDoHuy IS NOT NULL AND LEN(LTRIM(RTRIM(LyDoHuy))) > 0)
    )
);
GO

-- Filtered Unique Index: chỉ chặn trùng kỳ trên hóa đơn chưa hủy
CREATE UNIQUE INDEX UX_HoaDon_HopDong_Ky_Active
ON HoaDon (MaHopDong, KyThang, KyNam)
WHERE TrangThai <> N'Đã hủy';
GO

-- ============================================================
-- PHẦN 2: CÁC KHÓA NGOẠI (Chạy sau khi gộp đủ các bảng liên quan)
-- ============================================================
ALTER TABLE HoaDon
ADD CONSTRAINT FK_HoaDon_HopDong FOREIGN KEY (MaHopDong) REFERENCES HopDong(MaHopDong),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_HoaDon_DotBangGia FOREIGN KEY (MaDotGia) REFERENCES DotBangGia(MaDotGia),
    CONSTRAINT FK_HoaDon_NhanVienLap FOREIGN KEY (MaNVLap) REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_HoaDon_HoaDonGoc FOREIGN KEY (MaHoaDonGoc) REFERENCES HoaDon(MaHoaDon),
    CONSTRAINT FK_HoaDon_NhanVienHuy FOREIGN KEY (MaNVHuy) REFERENCES NhanVien(MaNV);
GO

-- ============================================================
-- PHẦN 3: TRIGGER CẤM XÓA VẬT LÝ HÓA ĐƠN (Chạy sau khi có bảng HoaDon)
-- ============================================================
CREATE TRIGGER TRG_HoaDon_CamXoa
ON HoaDon
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    RAISERROR(N'Cấm xóa vật lý hóa đơn! Vui lòng chuyển trạng thái sang Đã hủy có phê duyệt.', 16, 1);
    ROLLBACK TRANSACTION;
END;
GO