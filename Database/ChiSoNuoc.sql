CREATE TABLE ChiSoNuoc (
    MaChiSo INT IDENTITY(1,1) PRIMARY KEY,
    MaHopDong VARCHAR(25) NOT NULL,
    MaDongHo VARCHAR(20) NOT NULL,
    MaHoaDon VARCHAR(30) NULL,
    KyThang TINYINT NOT NULL,
    KyNam SMALLINT NOT NULL,
    ChiSoCu INT NOT NULL,
    ChiSoMoi INT NOT NULL,
    LaQuayVong BIT NOT NULL CONSTRAINT DF_ChiSoNuoc_LaQuayVong DEFAULT 0,
    SanLuongM3 INT NOT NULL,
    LoaiGhiSo NVARCHAR(25) NOT NULL CONSTRAINT DF_ChiSoNuoc_LoaiGhiSo DEFAULT N'Bình thường',
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_ChiSoNuoc_TrangThai DEFAULT N'Mới nhập',
    NgayGhi DATETIME NOT NULL CONSTRAINT DF_ChiSoNuoc_NgayGhi DEFAULT GETDATE(),
    MaNVGhi VARCHAR(20) NOT NULL,
    GhiChu NVARCHAR(255) NULL,

    CONSTRAINT CK_ChiSoNuoc_KyThang CHECK (KyThang BETWEEN 1 AND 12),
    CONSTRAINT CK_ChiSoNuoc_KyNam CHECK (KyNam >= 2000),
    CONSTRAINT CK_ChiSoNuoc_ChiSoCu CHECK (ChiSoCu >= 0),
    CONSTRAINT CK_ChiSoNuoc_ChiSoMoi CHECK (ChiSoMoi >= 0),
    CONSTRAINT CK_ChiSoNuoc_SanLuongM3 CHECK (SanLuongM3 >= 0),
    CONSTRAINT CK_ChiSoNuoc_LoaiGhiSo 
        CHECK (LoaiGhiSo IN (N'Bình thường', N'Chốt thay đồng hồ', N'Ước tính')),
    CONSTRAINT CK_ChiSoNuoc_TrangThai 
        CHECK (TrangThai IN (N'Mới nhập', N'Đã chốt', N'Đã lập HĐ')),
    CONSTRAINT UQ_ChiSoNuoc_DongHo_Ky UNIQUE (MaDongHo, KyThang, KyNam)
);
GO

-- ============================================================
-- PHẦN 2: CÁC KHÓA NGOẠI (Chạy sau khi gộp đủ các bảng liên quan)
-- ============================================================
ALTER TABLE ChiSoNuoc
ADD CONSTRAINT FK_ChiSoNuoc_HopDong FOREIGN KEY (MaHopDong) REFERENCES HopDong(MaHopDong),
    CONSTRAINT FK_ChiSoNuoc_DongHo FOREIGN KEY (MaDongHo) REFERENCES DongHo(MaDongHo),
    CONSTRAINT FK_ChiSoNuoc_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    CONSTRAINT FK_ChiSoNuoc_NhanVien FOREIGN KEY (MaNVGhi) REFERENCES NhanVien(MaNV);
GO

-- ============================================================
-- PHẦN 3: TRIGGER KIỂM TRA & TỰ ĐỘNG TÍNH SẢN LƯỢNG (Chạy sau khi có bảng DongHo)
-- ============================================================
CREATE TRIGGER TRG_ChiSoNuoc_KiemTraSanLuong
ON ChiSoNuoc
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Trường hợp thường (LaQuayVong = 0): Chỉ số mới phải >= Chỉ số cũ
    IF EXISTS (
        SELECT 1 FROM inserted 
        WHERE LaQuayVong = 0 AND ChiSoMoi < ChiSoCu
    )
    BEGIN
        RAISERROR(N'Lỗi nghiệp vụ: Chỉ số mới không được nhỏ hơn chỉ số cũ khi không quay vòng đồng hồ!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- 2. Trường hợp quay vòng (LaQuayVong = 1): Chỉ số mới phải < Chỉ số cũ và < HeSoQuayVong
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        JOIN DongHo d ON i.MaDongHo = d.MaDongHo
        WHERE i.LaQuayVong = 1 AND (i.ChiSoMoi >= i.ChiSoCu OR i.ChiSoCu >= d.HeSoQuayVong)
    )
    BEGIN
        RAISERROR(N'Lỗi nghiệp vụ: Dữ liệu quay vòng đồng hồ không hợp lệ so với hệ số quay vòng!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- 3. Tự động tính chuẩn SanLuongM3 để tránh sai lệch khi nhập liệu
    UPDATE c
    SET SanLuongM3 = CASE 
                        WHEN i.LaQuayVong = 0 THEN i.ChiSoMoi - i.ChiSoCu
                        ELSE (d.HeSoQuayVong - i.ChiSoCu) + i.ChiSoMoi
                     END
    FROM ChiSoNuoc c
    JOIN inserted i ON c.MaChiSo = i.MaChiSo
    JOIN DongHo d ON i.MaDongHo = d.MaDongHo;
END;
GO