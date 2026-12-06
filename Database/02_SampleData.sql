-- ============================================================
-- DỮ LIỆU MẪU HỆ THỐNG QUẢN LÝ TIỀN NƯỚC (02_SampleData.sql)
-- Lưu ý: Chạy file này sau khi vừa chạy mới 01_CreateTables.sql
-- ============================================================
USE QuanLyTienNuoc;
GO

-- ============================================================
-- 1. NHÂN VIÊN & TÀI KHOẢN
-- ============================================================
INSERT INTO NhanVien (MaNV, HoTen, ChucVu, SoDienThoai, Email, TrangThai) VALUES
('NV01', N'Nguyễn Quản Trị', N'IT',        '0901000001', 'it.admin@capnuoc.vn', 1),
('NV02', N'Trần Văn Ghi',    N'Ghi chỉ số', '0901000002', 'ghiso1@capnuoc.vn',   1),
('NV03', N'Lê Thị Kế Toán',  N'Kế toán',    '0901000003', 'ketoan@capnuoc.vn',   1),
('NV04', N'Vũ Thu Ngân',     N'Thu ngân',   '0901000004', 'thungan@capnuoc.vn',  1),
('NV05', N'Phạm Minh Quân',  N'Quản lý',    '0901000005', 'quanly@capnuoc.vn',   1);
GO

-- Mật khẩu mặc định minh họa: 123456 (thay MatKhauHash bằng chuỗi BCrypt/PBKDF2 khi code C#)
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV, TrangThai) VALUES
('admin',    '$2a$11$SampleHashForPassword123456_______________________', 'Admin',    'NV01', 1),
('ghiso1',   '$2a$11$SampleHashForPassword123456_______________________', 'GhiChiSo', 'NV02', 1),
('ketoan1',  '$2a$11$SampleHashForPassword123456_______________________', 'KeToan',   'NV03', 1),
('thungan1', '$2a$11$SampleHashForPassword123456_______________________', 'KeToan',   'NV04', 1),
('lanhdao1', '$2a$11$SampleHashForPassword123456_______________________', 'LanhDao',  'NV05', 1);
GO

-- ============================================================
-- 2. LOẠI KHÁCH HÀNG & TUYẾN NƯỚC
-- ============================================================
INSERT INTO LoaiKhachHang (MaLoaiKH, TenLoaiKH, LaLuyTien, MoTa) VALUES
('SH', N'Hộ gia đình sinh hoạt',       1, N'Tính giá lũy tiến 4 bậc thang theo định mức'),
('HC', N'Cơ quan hành chính sự nghiệp', 0, N'Tính một mức đơn giá hành chính'),
('SX', N'Sản xuất vật chất',           0, N'Tính một mức đơn giá sản xuất'),
('KD', N'Kinh doanh - Dịch vụ',        0, N'Tính một mức đơn giá kinh doanh');
GO

INSERT INTO TuyenNuoc (MaTuyen, TenTuyen, KhuVuc, MaNVPhuTrach, TrangThai) VALUES
('T01', N'Tuyến Phường Trung Tâm 1', N'Quận Hoàn Kiếm', 'NV02', 1),
('T02', N'Tuyến Phường Trung Tâm 2', N'Quận Đống Đa',   'NV02', 1),
('T03', N'Tuyến Khu Công Nghiệp',    N'Quận Cầu Giấy',  'NV02', 1);
GO

-- ============================================================
-- 3. ĐỢT BẢNG GIÁ, ĐƠN GIÁ BẬC THANG & CẤU HÌNH THUẾ PHÍ
-- ============================================================
-- MaDotGia tự tăng = 1
INSERT INTO DotBangGia (TenDotGia, NgayHieuLuc, NgayHetHieuLuc, TrangThai, MaNVDuyet, NgayDuyet) VALUES
(N'Biểu giá nước sạch hiện hành năm 2026', '2026-01-01', NULL, N'Đang áp dụng', 'NV05', '2026-01-01 08:00:00');
GO

-- MaDonGia tự tăng từ 1 -> 7
INSERT INTO DonGiaBacThang (MaDotGia, MaLoaiKH, BacThu, TenBac, TuM3, DenM3, DinhMucM3, DonGia) VALUES
(1, 'SH', 1, N'Bậc 1 (Đến 10 m3)',      0,  10,   10,   6800),
(1, 'SH', 2, N'Bậc 2 (Trên 10 - 20 m3)', 10, 20,   10,   8100),
(1, 'SH', 3, N'Bậc 3 (Trên 20 - 30 m3)', 20, 30,   10,   9900),
(1, 'SH', 4, N'Bậc 4 (Trên 30 m3)',     30, NULL, NULL, 14500),
(1, 'HC', 1, N'Đơn giá hành chính',      0,  NULL, NULL, 11500),
(1, 'SX', 1, N'Đơn giá sản xuất',        0,  NULL, NULL, 13500),
(1, 'KD', 1, N'Đơn giá kinh doanh',      0,  NULL, NULL, 22000);
GO

INSERT INTO CauHinhThuePhi (MaDotGia, MaLoaiKH, TyLeVAT, TyLePhiBVMT, GhiChu) VALUES
(1, 'SH', 5.00, 10.00, N'VAT 5% + Phí BVMT 10% đối với nước sinh hoạt'),
(1, 'HC', 5.00, 10.00, N'VAT 5% + Phí BVMT 10% đối với cơ quan hành chính'),
(1, 'SX', 5.00, 10.00, N'VAT 5% + Phí BVMT 10% đối với hộ sản xuất'),
(1, 'KD', 5.00, 10.00, N'VAT 5% + Phí BVMT 10% đối với hộ kinh doanh');
GO

-- ============================================================
-- 4. KHÁCH HÀNG, HỢP ĐỒNG & ĐỒNG HỒ NƯỚC
-- ============================================================
INSERT INTO KhachHang (MaKH, HoTen, CCCD_MST, DiaChiLienHe, SoDienThoai, Email) VALUES
('KH001', N'Hoàng Văn An',                '001090012345', N'Số 12 Hàng Bài, Hoàn Kiếm',    '0912345001', 'hoangvanan@gmail.com'),
('KH002', N'Nguyễn Thị Bích Ngọc',        '001192054321', N'Số 88 Tây Sơn, Đống Đa',       '0912345002', 'bichngoc@gmail.com'),
('KH003', N'Công ty TNHH Cà Phê Phố Cổ',  '0108889991',   N'Số 45 Lý Thường Kiệt, Hoàn Kiếm','0912345003', 'ketoan@caphephoco.vn'),
('KH004', N'Xưởng In Ấn Sao Mai',         '0107776662',   N'Lô B2 Duy Tân, Cầu Giấy',      '0912345004', 'inansaomai@gmail.com'),
('KH005', N'Trường Tiểu học Ánh Dương',   '0105554443',   N'Số 102 Chùa Bộc, Đống Đa',     '0912345005', 'vanphong@th-anhduong.edu.vn');
GO

INSERT INTO HopDong (MaHopDong, MaKH, MaTuyen, MaLoaiKH, DiaChiSuDung, SoNhanKhau, HeSoDinhMuc, NgayKy, TrangThai) VALUES
('HDG-2026-001', 'KH001', 'T01', 'SH', N'Số 12 Hàng Bài, Hoàn Kiếm',     4, 1.00, '2026-01-10', N'Đang hiệu lực'),
('HDG-2026-002', 'KH002', 'T02', 'SH', N'Số 88 Tây Sơn, Đống Đa',        5, 1.00, '2026-01-12', N'Đang hiệu lực'),
('HDG-2026-003', 'KH003', 'T01', 'KD', N'Số 45 Lý Thường Kiệt, Hoàn Kiếm',1, 1.00, '2026-01-15', N'Đang hiệu lực'),
('HDG-2026-004', 'KH004', 'T03', 'SX', N'Lô B2 Duy Tân, Cầu Giấy',       1, 1.00, '2026-02-01', N'Đang hiệu lực'),
('HDG-2026-005', 'KH005', 'T02', 'HC', N'Số 102 Chùa Bộc, Đống Đa',      1, 1.00, '2026-02-05', N'Đang hiệu lực');
GO

INSERT INTO DongHo (MaDongHo, MaHopDong, SoSeri, ChiSoBanDau, HeSoQuayVong, NgayLapDat, HanKiemDinh, TrangThai) VALUES
('DH001', 'HDG-2026-001', 'SN-WM-2026001', 100, 10000, '2026-01-10', '2031-01-10', N'Hoạt động'),
('DH002', 'HDG-2026-002', 'SN-WM-2026002', 250, 10000, '2026-01-12', '2031-01-12', N'Hoạt động'),
('DH003', 'HDG-2026-003', 'SN-WM-2026003', 500, 10000, '2026-01-15', '2031-01-15', N'Hoạt động'),
('DH004', 'HDG-2026-004', 'SN-WM-2026004', 0,   10000, '2026-02-01', '2031-02-01', N'Hoạt động'),
('DH005', 'HDG-2026-005', 'SN-WM-2026005', 0,   10000, '2026-02-05', '2031-02-05', N'Hoạt động');
GO

-- ============================================================
-- 5. HÓA ĐƠN, CHỈ SỐ NƯỚC & CHI TIẾT HÓA ĐƠN (KỲ 11/2026 & 12/2026)
-- ============================================================
-- Tạo 3 hóa đơn kỳ 11/2026 (để trạng thái ban đầu là 'Chưa thanh toán')
INSERT INTO HoaDon (
    MaHoaDon, MaHopDong, MaKH, MaDotGia, KyThang, KyNam,
    NgayLap, NgayPhatHanh, HanThanhToan,
    TongSanLuongM3, TyLeVATApDung, TyLePhiBVMTApDung,
    TienNuocTruocThue, TienVAT, TienPhiBVMT, TongTienThanhToan,
    TrangThai, MaNVLap
) VALUES
-- KH001 (SH): 15 m3 -> 10*6800 + 5*8100 = 108,500 | VAT 5% = 5,425 | BVMT 10% = 10,850 | Tổng = 124,775
('HD202611-001', 'HDG-2026-001', 'KH001', 1, 11, 2026,
 '2026-11-28 09:00:00', '2026-11-28 10:00:00', '2026-12-15',
 15, 5.00, 10.00, 108500, 5425, 10850, 124775, N'Chưa thanh toán', 'NV03'),

-- KH002 (SH): 25 m3 -> 10*6800 + 10*8100 + 5*9900 = 198,500 | VAT 5% = 9,925 | BVMT 10% = 19,850 | Tổng = 228,275
('HD202611-002', 'HDG-2026-002', 'KH002', 1, 11, 2026,
 '2026-11-28 09:15:00', '2026-11-28 10:00:00', '2026-12-15',
 25, 5.00, 10.00, 198500, 9925, 19850, 228275, N'Chưa thanh toán', 'NV03'),

-- KH003 (KD): 40 m3 -> 40*22000 = 880,000 | VAT 5% = 44,000 | BVMT 10% = 88,000 | Tổng = 1,012,000
('HD202611-003', 'HDG-2026-003', 'KH003', 1, 11, 2026,
 '2026-11-28 09:30:00', '2026-11-28 10:00:00', '2026-12-15',
 40, 5.00, 10.00, 880000, 44000, 88000, 1012000, N'Chưa thanh toán', 'NV03');
GO

-- Chi tiết bậc thang cho 3 hóa đơn kỳ 11/2026
INSERT INTO ChiTietHoaDon (MaHoaDon, MaDonGia, BacThu, TenBac, SoM3Tinh, DonGiaApDung, ThanhTien) VALUES
('HD202611-001', 1, 1, N'Bậc 1 (Đến 10 m3)',      10, 6800,  68000),
('HD202611-001', 2, 2, N'Bậc 2 (Trên 10 - 20 m3)', 5,  8100,  40500),

('HD202611-002', 1, 1, N'Bậc 1 (Đến 10 m3)',      10, 6800,  68000),
('HD202611-002', 2, 2, N'Bậc 2 (Trên 10 - 20 m3)', 10, 8100,  81000),
('HD202611-002', 3, 3, N'Bậc 3 (Trên 20 - 30 m3)', 5,  9900,  49500),

('HD202611-003', 7, 1, N'Đơn giá kinh doanh',      40, 22000, 880000);
GO

-- Chỉ số nước kỳ 11/2026 (đã lên hóa đơn) & kỳ 12/2026 (chưa lập hóa đơn để test trên phần mềm)
INSERT INTO ChiSoNuoc (MaHopDong, MaDongHo, MaHoaDon, KyThang, KyNam, ChiSoCu, ChiSoMoi, LaQuayVong, SanLuongM3, LoaiGhiSo, TrangThai, NgayGhi, MaNVGhi, GhiChu) VALUES
('HDG-2026-001', 'DH001', 'HD202611-001', 11, 2026, 100, 115, 0, 15, N'Bình thường', N'Đã lập HĐ', '2026-11-25 08:30:00', 'NV02', NULL),
('HDG-2026-002', 'DH002', 'HD202611-002', 11, 2026, 250, 275, 0, 25, N'Bình thường', N'Đã lập HĐ', '2026-11-25 09:00:00', 'NV02', NULL),
('HDG-2026-003', 'DH003', 'HD202611-003', 11, 2026, 500, 540, 0, 40, N'Bình thường', N'Đã lập HĐ', '2026-11-25 09:45:00', 'NV02', NULL),

-- Kỳ 12/2026 (MaHoaDon = NULL -> Dùng để test màn hình Chốt chỉ số & Lập hóa đơn)
('HDG-2026-001', 'DH001', NULL,           12, 2026, 115, 133, 0, 18, N'Bình thường', N'Đã chốt',   '2026-12-05 08:20:00', 'NV02', N'Đã đối chiếu ảnh chụp đồng hồ'),
('HDG-2026-002', 'DH002', NULL,           12, 2026, 275, 297, 0, 22, N'Bình thường', N'Mới nhập',  '2026-12-05 09:10:00', 'NV02', NULL),
('HDG-2026-004', 'DH004', NULL,           12, 2026, 0,   65,  0, 65, N'Bình thường', N'Đã chốt',   '2026-12-05 10:00:00', 'NV02', NULL);
GO

-- ============================================================
-- 6. PHIẾU THU (Trigger sẽ tự đồng bộ SoTienDaThu & TrangThai sang HoaDon)
-- ============================================================
-- Thu đủ HD202611-001 -> HoaDon tự chuyển sang 'Đã thanh toán'
-- Thu 1 phần HD202611-002 (100,000 / 228,275) -> HoaDon tự chuyển sang 'Thanh toán một phần'
-- Để lại HD202611-003 -> Giữ nguyên 'Chưa thanh toán' để test thu tiền
INSERT INTO PhieuThu (MaPhieuThu, MaHoaDon, NgayThu, SoTienThu, HinhThucTT, MaGiaoDich, MaNVThu, GhiChu) VALUES
('PT202611-001', 'HD202611-001', '2026-12-01 14:20:00', 124775, N'VietQR',   'FT2633500012345', 'NV04', N'Khách quét mã QR tại quầy'),
('PT202611-002', 'HD202611-002', '2026-12-02 10:05:00', 100000, N'Tiền mặt', NULL,              'NV04', N'Khách tạm ứng đợt 1');
GO

-- ============================================================
-- 7. NHẬT KÝ HỆ THỐNG, YÊU CẦU HỖ TRỢ & THÔNG BÁO
-- ============================================================
INSERT INTO NhatKyHeThong (MaTK, NguoiThucHien, DiaChiIP, HanhDong, TenBang, MaBanGhi, DuLieuCu, DuLieuMoi) VALUES
(1, N'Nguyễn Quản Trị', '127.0.0.1',     N'Khởi tạo cấu hình biểu giá năm 2026', 'DotBangGia', '1',            NULL, N'{"TenDotGia":"Biểu giá nước sạch hiện hành năm 2026","TrangThai":"Đang áp dụng"}'),
(3, N'Lê Thị Kế Toán',  '192.168.1.105', N'Phát hành hóa đơn kỳ 11/2026',        'HoaDon',     'HD202611-001', NULL, N'{"TongTienThanhToan":124775,"TrangThai":"Chưa thanh toán"}');
GO

INSERT INTO YeuCauHoTro (MaTKNguoiGui, MaTKNguoiXuLy, LoaiYeuCau, LoaiDoiTuong, MaDoiTuong, TieuDe, NoiDung, TrangThai) VALUES
(2, 1, N'Sửa số liệu', N'ChiSoNuoc', '5', N'Nhờ kiểm tra lại chỉ số kỳ 12 hộ KH002', N'Đồng hồ hộ KH002 mặt kính hơi mờ, nhờ Admin/Kế toán xác nhận trước khi chốt sổ.', N'Chờ xử lý');
GO

INSERT INTO ThongBao (MaTKNguoiNhan, MaTicket, TieuDe, NoiDung, DaDoc) VALUES
(1, 1,    N'Yêu cầu hỗ trợ mới #1', N'Nhân viên Trần Văn Ghi vừa gửi yêu cầu kiểm tra chỉ số kỳ 12 hộ KH002.', 0),
(3, NULL, N'Nhắc hạn thu tiền kỳ 11/2026', N'Hiện còn 2 hóa đơn kỳ 11/2026 chưa thu đủ, vui lòng theo dõi công nợ trước ngày 15/12/2026.', 0);
GO
