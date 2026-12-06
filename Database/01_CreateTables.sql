USE master;
GO

IF DB_ID(N'QuanLyTienNuoc') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyTienNuoc SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyTienNuoc;
END;
GO

CREATE DATABASE QuanLyTienNuoc;
GO

USE QuanLyTienNuoc;
GO

-- ============================================================
-- Nguồn: NhanVien.sql
-- ============================================================
CREATE TABLE NhanVien (
    MaNV VARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(50) NOT NULL,
    SoDienThoai VARCHAR(15) NULL,
    Email VARCHAR(100) NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_NhanVien_TrangThai DEFAULT 1,
    CONSTRAINT CK_NhanVien_ChucVu CHECK (ChucVu IN (N'Ghi chỉ số', N'Kế toán', N'Thu ngân', N'Quản lý', N'IT'))
);
GO

-- ============================================================
-- Nguồn: LoaiKhachHang.sql
-- ============================================================
CREATE TABLE LoaiKhachHang(
MaLoaiKH VARCHAR(20) PRIMARY KEY,
TenLoaiKH NVARCHAR(100) NOT NULL,
LaLuyTien BIT NULL CONSTRAINT DF_LoaiKhachHang_LaLuyTien DEFAULT 0,
MoTa NVARCHAR(255) NULL
);
GO

-- ============================================================
-- Nguồn: KhachHang.sql
-- ============================================================
CREATE TABLE KhachHang (
MaKH VARCHAR(20) PRIMARY KEY,
HoTen NVARCHAR(120) NOT NULL,
CCCD_MST VARCHAR(20) NULL,
DiaChiLienHe NVARCHAR(255) NOT NULL,
SoDienThoai VARCHAR(15) NULL,
Email VARCHAR(100) NULL,
TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_KhachHang_TrangThai DEFAULT N'Đang hoạt động',
CONSTRAINT CK_KhachHang_TrangThai CHECK (TrangThai IN (N'Đang hoạt động', N'Ngừng giao dịch'))
);
GO

CREATE UNIQUE INDEX UX_KhachHang_CCCD_MST
ON KhachHang (CCCD_MST)
WHERE CCCD_MST IS NOT NULL;
GO

-- ============================================================
-- Nguồn: TuyenNuoc.sql
-- ============================================================
CREATE TABLE TuyenNuoc (
MaTuyen VARCHAR(20) PRIMARY KEY,
TenTuyen NVARCHAR(100) NOT NULL,
KhuVuc NVARCHAR(100) NULL,
MaNVPhuTrach VARCHAR(20) NULL,
TrangThai BIT NOT NULL CONSTRAINT DF_TuyenNuoc_TrangThai DEFAULT 1
);
GO

ALTER TABLE TuyenNuoc
ADD CONSTRAINT FK_TuyenNuoc_NhanVien FOREIGN KEY (MaNVPhuTrach) REFERENCES NhanVien(MaNV);
GO

-- ============================================================
-- Nguồn: DotBangGia.sql
-- ============================================================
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

-- ============================================================
-- Nguồn: TaiKhoan,NKHeThong,YCHoTro.sql
-- ============================================================
CREATE TABLE TaiKhoan (
    MaTK                INT             IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap         VARCHAR(50)     NOT NULL UNIQUE,
    MatKhauHash         VARCHAR(255)    NOT NULL, -- lưu chuỗi băm có muối (BCrypt/PBKDF2)
    VaiTro              VARCHAR(20)     NOT NULL CHECK (VaiTro IN ('Admin', 'GhiChiSo', 'KeToan', 'LanhDao')),
    MaNV                VARCHAR(20)     NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    SoLanDangNhapSai    INT             NOT NULL DEFAULT 0,
    KhoaDenLuc          DATETIME        NULL,
    TrangThai           BIT             NOT NULL DEFAULT 1 -- 1: hoạt động, 0: khóa
);
GO
CREATE UNIQUE INDEX UX_TaiKhoan_MaNV_Active
ON TaiKhoan(MaNV)
WHERE MaNV IS NOT NULL AND TrangThai = 1;
GO
CREATE TABLE NhatKyHeThong (
    MaLog           BIGINT          IDENTITY(1,1) PRIMARY KEY,
    MaTK            INT             NULL FOREIGN KEY REFERENCES TaiKhoan(MaTK),
    NguoiThucHien   NVARCHAR(120)   NOT NULL,
    ThoiGian        DATETIME        NOT NULL DEFAULT GETDATE(),
    DiaChiIP        VARCHAR(45)     NULL,
    HanhDong        NVARCHAR(100)   NOT NULL,
    TenBang         VARCHAR(50)     NULL,
    MaBanGhi        VARCHAR(50)     NULL,
    DuLieuCu        NVARCHAR(MAX)   NULL,
    DuLieuMoi       NVARCHAR(MAX)   NULL
);
GO
CREATE TRIGGER TRG_NhatKyHeThong_Immutable
ON NhatKyHeThong
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    RAISERROR (N'Lỗi bảo mật: NhatKyHeThong là dữ liệu kiểm toán bất biến, cấm UPDATE hoặc DELETE!', 16, 1);
    ROLLBACK TRANSACTION;
END;
GO
CREATE TABLE YeuCauHoTro (
    MaTicket        INT             IDENTITY(1,1) PRIMARY KEY,
    MaTKNguoiGui    INT             NOT NULL FOREIGN KEY REFERENCES TaiKhoan(MaTK),
    MaTKNguoiXuLy   INT             NULL FOREIGN KEY REFERENCES TaiKhoan(MaTK),
    LoaiYeuCau      NVARCHAR(40)    NOT NULL, -- N'Sửa số liệu', N'Hủy/Điều chỉnh', N'Lỗi phần mềm'
    LoaiDoiTuong    VARCHAR(30)     NULL,
    MaDoiTuong      VARCHAR(50)     NULL,
    TieuDe          NVARCHAR(150)   NOT NULL,
    NoiDung         NVARCHAR(MAX)   NOT NULL,
    TrangThai       NVARCHAR(20)    NOT NULL DEFAULT N'Chờ xử lý', -- Chờ xử lý, Đang xử lý, Xong, Từ chối
    PhanHoiXuLy     NVARCHAR(MAX)   NULL,
    NgayTao         DATETIME        NOT NULL DEFAULT GETDATE(),
    NgayHoanThanh   DATETIME        NULL
);
GO

-- ============================================================
-- Nguồn: HopDong.sql
-- ============================================================
CREATE TABLE HopDong (
MaHopDong VARCHAR(25) PRIMARY KEY,
MaKH VARCHAR(20) NOT NULL,
MaTuyen VARCHAR(20) NOT NULL,
MaLoaiKH VARCHAR(20) NOT NULL,
DiaChiSuDung NVARCHAR(255) NOT NULL,
SoNhanKhau INT NOT NULL CONSTRAINT DF_HopDong_SoNhanKhau DEFAULT 4,
HeSoDinhMuc DECIMAL(5,2) NOT NULL CONSTRAINT DF_HopDong_HeSoDinhMuc DEFAULT 1.00,
NgayKy DATE NOT NULL,
NgayThanhLy DATE NULL,
TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_HopDong_TrangThai DEFAULT N'Đang hiệu lực',
CONSTRAINT CK_HopDong_SoNhanKhau CHECK (SoNhanKhau > 0),
CONSTRAINT CK_HopDong_HeSoDinhMuc CHECK (HeSoDinhMuc > 0),
CONSTRAINT CK_HopDong_NgayThanhLy CHECK (NgayThanhLy IS NULL OR NgayThanhLy >= NgayKy),
CONSTRAINT CK_HopDong_TrangThai CHECK (TrangThai IN (N'Đang hiệu lực', N'Tạm ngừng', N'Đã thanh lý'))
);
GO

ALTER TABLE HopDong
ADD CONSTRAINT FK_HopDong_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
CONSTRAINT FK_HopDong_TuyenNuoc FOREIGN KEY (MaTuyen) REFERENCES TuyenNuoc(MaTuyen),
CONSTRAINT FK_HopDong_LoaiKhachHang FOREIGN KEY (MaLoaiKH) REFERENCES LoaiKhachHang(MaLoaiKH);
GO

-- ============================================================
-- Nguồn: DonGiaBacThang.sql
-- ============================================================
CREATE TABLE DonGiaBacThang (
MaDonGia INT IDENTITY(1,1) PRIMARY KEY,
MaDotGia INT NOT NULL,
MaLoaiKH VARCHAR(20) NOT NULL,
BacThu INT NOT NULL,
TenBac NVARCHAR(100) NOT NULL,
TuM3 INT NOT NULL,
DenM3 INT NULL,
DinhMucM3 INT NULL,
DonGia DECIMAL(18,0) NOT NULL,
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

-- ============================================================
-- Nguồn: CauHinhThuePhi.sql
-- ============================================================
CREATE TABLE CauHinhThuePhi ( --Tham số Thuế VAT và Phí bảo vệ môi trường linh hoạt theo từng loại khách hàng--
MaCauHinhTP INT IDENTITY(1,1) PRIMARY KEY,
MaDotGia INT NOT NULL,
MaLoaiKH VARCHAR(20) NOT NULL,
TyLeVAT DECIMAL(5,2) NOT NULL CONSTRAINT DF_CauHinhThuePhi_TyLeVAT DEFAULT 5.00,
TyLePhiBVMT DECIMAL(5,2) NOT NULL CONSTRAINT DF_CauHinhThuePhi_TyLePhiBVMT DEFAULT 10.00,
GhiChu NVARCHAR(255) NULL,
CONSTRAINT CK_CauHinhThuePhi_TyLeVAT CHECK (TyLeVAT >=0),
CONSTRAINT CK_CauHinhThuePhi_TyLePhiBVMT CHECK (TyLePhiBVMT >=0),
CONSTRAINT UQ_CauHinhThuePhi_DotGia_LoaiKH UNIQUE (MaDotGia, MaLoaiKH)
);
GO
-- kết nối khoá ngoại với DotBangGia, chạy sau--
ALter TABLE CauHinhThuePhi
ADD CONSTRAINT FK_CauHinhThuePhi_DotBangGia
FOREIGN KEY (MaDotGia) REFERENCES DotBangGia(MaDotGia);
GO
--kết nối sau khi gộp bảng LoaiKhachHang--
ALTER TABLE CauHinhThuePhi
ADD CONSTRAINT FK_CauHinhThuePhi_LoaiKhachHang
FOREIGN KEY (MaLoaiKH) REFERENCES LoaiKhachHang(MaLoaiKH);
GO

-- ============================================================
-- Nguồn: ThongBao.sql
-- ============================================================
CREATE TABLE ThongBao (
MaThongBao INT IDENTITY(1,1) PRIMARY KEY,
MaTKNguoiNhan INT NOT NULL,
MaTicket INT NULL,
TieuDe NVARCHAR(150) NOT NULL,
NoiDung NVARCHAR(MAX) NOT NULL,
DaDoc BIT NOT NULL CONSTRAINT DF_ThongBao_DaDoc DEFAULT 0,
NgayTao DATETIME NOT NULL CONSTRAINT DF_ThongBao_NgayTao DEFAULT GETDATE()
);
GO

ALTER TABLE ThongBao
ADD CONSTRAINT FK_ThongBao_TaiKhoan FOREIGN KEY (MaTKNguoiNhan) REFERENCES TaiKhoan(MaTK),
CONSTRAINT FK_ThongBao_YeuCauHoTro FOREIGN KEY (MaTicket) REFERENCES YeuCauHoTro(MaTicket);
GO

-- ============================================================
-- Nguồn: DongHo.sql
-- ============================================================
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

-- ============================================================
-- Nguồn: HoaDon.sql
-- ============================================================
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

-- ============================================================
-- Nguồn: ChiSoNuoc.sql
-- ============================================================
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

-- ============================================================
-- Nguồn: ChiTietHoaDon.sql
-- ============================================================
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

-- ============================================================
-- Nguồn: PhieuThu.sql
-- ============================================================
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

DECLARE @TongThuHD TABLE (MaHoaDon VARCHAR(30) PRIMARY KEY, TongThu DECIMAL(18,0));
INSERT INTO @TongThuHD (MaHoaDon, TongThu)
SELECT
a.MaHoaDon,
ISNULL(SUM(CASE WHEN pt.TrangThai = N'Hợp lệ' THEN pt.SoTienThu ELSE 0 END), 0)
FROM @AffectedHD a
LEFT JOIN PhieuThu pt ON a.MaHoaDon = pt.MaHoaDon
GROUP BY a.MaHoaDon;

IF EXISTS (
SELECT 1
FROM @TongThuHD t
JOIN HoaDon hd ON t.MaHoaDon = hd.MaHoaDon
WHERE t.TongThu > hd.TongTienThanhToan
)
BEGIN
RAISERROR(N'Lỗi nghiệp vụ: Tổng số tiền thu vượt quá số tiền còn phải thanh toán của hóa đơn!', 16, 1);
ROLLBACK TRANSACTION;
RETURN;
END;

UPDATE hd
SET
hd.SoTienDaThu = t.TongThu,
hd.TrangThai = CASE
WHEN t.TongThu = 0 THEN N'Chưa thanh toán'
WHEN t.TongThu < hd.TongTienThanhToan THEN N'Thanh toán một phần'
ELSE N'Đã thanh toán'
END
FROM HoaDon hd
JOIN @TongThuHD t ON hd.MaHoaDon = t.MaHoaDon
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
