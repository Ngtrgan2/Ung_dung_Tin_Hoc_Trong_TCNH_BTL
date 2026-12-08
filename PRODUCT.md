# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

- **Thu ngân & Kế toán (`KeToan`)**: Phát hành hóa đơn tiền nước theo kỳ, theo dõi công nợ tồn đọng, thu tiền (tiền mặt, chuyển khoản, VietQR), gạch nợ phiếu thu và đối soát doanh thu hàng tháng.
- **Nhân viên ghi chỉ số (`GhiChiSo`)**: Quản lý tuyến nước phụ trách, ghi nhận chỉ số đồng hồ định kỳ (xử lý cả trường hợp đồng hồ quay vòng hoặc thay đồng hồ), chốt sản lượng tiêu thụ $m^3$ chuyển sang bộ phận lập hóa đơn.
- **Ban lãnh đạo (`LanhDao`)**: Theo dõi bức tranh vận hành tổng thể (tổng khách hàng hiệu lực, sản lượng cấp nước, tỷ lệ thu hồi công nợ, doanh thu kỳ) và phê duyệt biểu giá nước bậc thang.
- **Quản trị viên (`Admin`)**: Quản lý tài khoản nhân sự, phân quyền truy cập theo vai trò, cấu hình đơn giá lũy tiến – thuế VAT – phí bảo vệ môi trường và giám sát nhật ký kiểm toán bất biến.

## Product Purpose

Hệ thống **Quản Lý Thu Tiền Nước Sạch** số hóa trọn vẹn chu trình kinh doanh nước sạch từ quản lý hợp đồng – đồng hồ – tuyến cấp nước đến ghi chỉ số, tính tiền lũy tiến bậc thang tự động, phát hành hóa đơn và thu ngân quyết toán. Thành công của sản phẩm là giúp nhân viên nghiệp vụ nắm bắt ngay khối lượng việc tồn trong kỳ trên một màn hình điều hành duy nhất và thao tác chính xác, không sai lệch công nợ.

## Positioning

Khác với phần mềm bán hàng thông thường, hệ thống gắn chặt với nghiệp vụ đặc thù ngành cấp nước đô thị Việt Nam: tính giá lũy tiến 4 bậc thang theo định mức hộ sinh hoạt kết hợp đơn giá một mức cho hành chính/sản xuất/kinh doanh, tự động tính thuế GTGT (5%) & phí BVMT (10%), xử lý quay vòng đồng hồ cơ học và bảo vệ toàn vẹn chứng từ kế toán (cấm xóa vật lý hóa đơn, phiếu thu và nhật ký kiểm toán).

## Operating Context

- Vận hành trên máy tính để bàn Windows tại quầy giao dịch thu ngân và phòng kế toán – kinh doanh của công ty cấp nước sạch, dưới ánh sáng văn phòng tiêu chuẩn trong ca làm việc kéo dài nhiều giờ.
- Làm việc theo **Kỳ thu hàng tháng (`KyThang/KyNam`)** với nhịp 3 pha nối tiếp: Ghi & chốt chỉ số $\rightarrow$ Lập & phát hành hóa đơn $\rightarrow$ Thu tiền & đôn đốc công nợ trước hạn thanh toán.

## Capabilities and Constraints

- **Nền tảng kỹ thuật**: Ứng dụng Desktop Windows Forms trên `.NET Framework 4.7.2` (C#), cơ sở dữ liệu Microsoft SQL Server (`QuanLyTienNuoc`), kết nối qua ADO.NET (`KetNoi.cs`), báo cáo đầu ra hướng tới Crystal Reports.
- **Ràng buộc trình thiết kế**: Mọi Form (`.Designer.cs`) bắt buộc dùng 100% control chuẩn của `System.Windows.Forms` để tương thích tuyệt đối với Visual Studio WinForms Designer; khung điều hành chính (`frmMain`) duy trì hệ thống `MenuStrip` có Sub-menu phân cấp rõ ràng và nhúng các Form chức năng (`TopLevel = false`) vào vùng làm việc trung tâm `pnlMain`.
- **Phân quyền bắt buộc**: Giao diện điều hướng phản ánh đúng quyền hạn của `PhienDangNhap.VaiTro` (`Admin`, `GhiChiSo`, `KeToan`, `LanhDao`).

## Brand Commitments

- Tên hiển thị hệ thống: **HỆ THỐNG QUẢN LÝ THU TIỀN NƯỚC SẠCH**.
- Ngôn ngữ giao diện: Tiếng Việt chuẩn hành chính – kế toán ngành nước (`Kỳ thu`, `Sản lượng (m³)`, `Hóa đơn chưa thu`, `Còn phải thu`, `Tuyến nước`, `Đồng hồ`).

## Evidence on Hand

- Lược đồ CSDL chuẩn hóa gồm 13 bảng có đầy đủ Trigger kiểm toán và toàn vẹn nghiệp vụ tại `Database/01_CreateTables.sql` và dữ liệu mẫu kỳ `11/2026` – `12/2026` tại `Database/02_SampleData.sql`.
- Luồng xác thực băm mật khẩu `PBKDF2-SHA256`, khóa tạm thời khi đăng nhập sai và lưu phiên `PhienDangNhap` đã hoạt động tại `Forms/HeThong/frmDangNhap.cs`.

## Product Principles

1. **Số liệu vận hành đi trước trang trí**: Mọi con số trên bàn làm việc phải gắn với đơn vị đo lường rõ ràng (`KH`, `HĐ`, `m³`, `VNĐ`), kỳ áp dụng và trạng thái hành động tiếp theo.
2. **Một cửa sổ làm việc xuyên suốt**: Nhúng toàn bộ các màn hình danh mục và nghiệp vụ vào vùng làm việc trung tâm của `frmMain` để giữ mạch ngữ cảnh, tránh mở tràn lan cửa sổ rời rạc.
3. **Chuẩn mực, tin cậy và dễ bảo trì**: Ưu tiên bố cục lưới co giãn (`TableLayoutPanel`), phân cấp chữ hệ thống sắc nét và khả năng mở sửa trực tiếp trên Visual Studio Designer.
