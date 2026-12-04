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