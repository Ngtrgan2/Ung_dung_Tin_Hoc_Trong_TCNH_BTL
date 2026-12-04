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