---
name: Hệ Thống Quản Lý Thu Tiền Nước Sạch
description: Ngôn ngữ thiết kế điều hành ngành cấp nước (Hydro Utility Ledger) cho ứng dụng Windows Forms .NET Framework 4.7.2
colors:
  hydro-navy: "#0F2942"
  hydro-navy-hover: "#1E4976"
  hydro-navy-active: "#173B5E"
  water-ocean: "#0369A1"
  water-ocean-deep: "#075985"
  water-sky-indicator: "#38BDF8"
  water-ice-tint: "#E0F2FE"
  water-ice-border: "#BAE6FD"
  hydro-teal: "#0F766E"
  revenue-emerald: "#15803D"
  debt-amber: "#B45309"
  danger-crimson: "#B91C1C"
  slate-ground: "#F1F5F9"
  surface-white: "#FFFFFF"
  surface-subtle: "#F8FAFC"
  border-hairline: "#DCE3EC"
  border-control: "#CBD5E1"
  border-grid: "#E2E8F0"
  ink-primary: "#0F172A"
  ink-secondary: "#334155"
  ink-muted: "#475569"
  ink-caption: "#64748B"
typography:
  display:
    fontFamily: "Segoe UI"
    fontSize: "19pt"
    fontWeight: 700
  headline:
    fontFamily: "Segoe UI"
    fontSize: "13pt"
    fontWeight: 700
  title:
    fontFamily: "Segoe UI Semibold"
    fontSize: "10.75pt"
    fontWeight: 600
  body:
    fontFamily: "Segoe UI"
    fontSize: "9.5pt"
    fontWeight: 400
  label:
    fontFamily: "Segoe UI Semibold"
    fontSize: "9F"
    fontWeight: 600
rounded:
  none: "0px"
spacing:
  xs: "6px"
  sm: "12px"
  md: "18px"
  lg: "22px"
components:
  button-primary:
    backgroundColor: "{colors.water-ocean}"
    textColor: "{colors.surface-white}"
    rounded: "{rounded.none}"
    padding: "10px 18px"
  button-primary-hover:
    backgroundColor: "{colors.water-ocean-deep}"
  button-secondary:
    backgroundColor: "{colors.surface-subtle}"
    textColor: "{colors.hydro-navy}"
    rounded: "{rounded.none}"
    padding: "10px 18px"
  button-secondary-hover:
    backgroundColor: "{colors.water-ice-tint}"
  card-kpi:
    backgroundColor: "{colors.surface-white}"
    textColor: "{colors.ink-primary}"
    rounded: "{rounded.none}"
    padding: "13px 18px 11px 18px"
---

# Design System: Hệ Thống Quản Lý Thu Tiền Nước Sạch

## Overview

**Creative North Star: "Hydro Utility Ledger"**

Hệ thống thị giác được xây dựng cho môi trường tác nghiệp kế toán – thu ngân ngành cấp nước trên Windows Desktop (**Operate Mode**). Giao diện ưu tiên độ tin cậy của sổ cái tài chính, tốc độ đọc quét các con số định lượng (`KH`, `HĐ`, `m³`, `₫`) và sự ổn định tuyệt đối khi làm việc nhiều giờ liên tục dưới ánh sáng văn phòng.

Thay vì sử dụng các mảng xanh dương bão hòa gây chói (`DodgerBlue` / `HotTrack`) hoặc lạm dụng đổ bóng trang trí, hệ thống tách bạch rành mạch giữa **khung điều hành trầm tĩnh** (`#0F2942`) và **mặt bàn làm việc sáng dịu** (`#F1F5F9` / `#FFFFFF`), chỉ dùng màu sắc có chủ đích để truyền tải trạng thái nghiệp vụ.

**Key Characteristics:**
- Một họ chữ hệ thống duy nhất (`Segoe UI`) xuyên suốt toàn bộ các Form, không trộn lẫn `Microsoft Sans Serif` hay chữ trang trí.
- Bố cục lưới co giãn hoàn toàn bằng `TableLayoutPanel` và `Dock`, không định vị tọa độ cứng đối với các vùng nội dung chính.
- Phân tầng độ sâu bằng tương phản nền (`#F1F5F9` so với `#FFFFFF`) và đường viền `1px` sắc nét (`#DCE3EC`), tương thích 100% với trình kéo-thả Visual Studio WinForms Designer.

## Colors

Bảng màu kết hợp sắc xanh hải quân trầm của hạ tầng ngành nước với hệ màu ngữ nghĩa có độ tương phản đạt chuẩn đọc quét cao (`>= 4.5:1` trên nền trắng).

### Primary
- **Deep Hydro Navy** (`#0F2942`): Màu khung điều hướng chính (`MenuStrip`), chữ tiêu đề nhấn mạnh trên nút phụ và nhãn người dùng trên thanh trạng thái.
- **Clean Water Ocean** (`#0369A1`): Màu hành động chính (`Primary Button`), thanh tiến độ thu ngân, trạng thái `Thanh toán một phần` và nhãn vai trò; khi di chuột chuyển sang **Deep Ocean Hover** (`#075985`).
- **Sky Active Indicator** (`#38BDF8`): Thanh gạch chân `3px` đánh dấu phân hệ đang mở trên `MenuStrip`.

### Secondary
- **Hydro Meter Teal** (`#0F766E`): Đại diện cho chỉ số đồng hồ và sản lượng nước tiêu thụ (`m³`).
- **Revenue Emerald** (`#15803D`): Đại diện cho doanh thu phát hành, số tiền thực thu và trạng thái `Đã tất toán`.

### Tertiary
- **Collection Amber** (`#B45309`): Cảnh báo công nợ chưa thu đủ, hóa đơn `Chưa thanh toán` và hồ sơ chỉ số đang chờ lập hóa đơn.
- **Overdue Crimson** (`#B91C1C`): Cảnh báo hóa đơn quá hạn thanh toán và hành động thoát hệ thống.

### Neutral
- **Cool Slate Ground** (`#F1F5F9`): Nền vùng làm việc `pnlMain`, nền gốc của các Form con và nền tiêu đề cột `DataGridView`.
- **Ledger White** (`#FFFFFF`): Bề mặt thẻ thống kê, thanh ngữ cảnh phụ, bảng dữ liệu và menu xổ xuống.
- **Subtle Control Fill** (`#F8FAFC`): Nền nút thao tác phụ, dòng xen kẽ trên bảng dữ liệu và thanh `StatusStrip`.
- **Card Hairline** (`#DCE3EC`) & **Control Border** (`#CBD5E1`): Đường viền `1px` phân tách thẻ và nút phẳng.
- **Slate Ink Hierarchy** (`#0F172A` chính, `#334155` phụ đậm, `#475569` mô tả, `#64748B` chú thích phụ).

### Named Rules
**The Restrained Surface Rule.** Không bao giờ tô màu bão hòa toàn bộ nền thẻ thống kê hoặc vùng thao tác; màu ngữ nghĩa chỉ xuất hiện ở dải định danh `3px` phía trên thẻ, con số KPI, thanh tiến độ và một nút hành động chính duy nhất trên màn hình.

## Typography

**Display Font:** `Segoe UI`
**Body Font:** `Segoe UI`
**Label Font:** `Segoe UI Semibold`

**Character:** Sạch, vuông vắn, tối ưu ClearType gốc của Windows giúp dấu tiếng Việt và chữ số kế toán luôn rõ nét ở mọi độ phân giải màn hình.

### Hierarchy
- **Display Metric** (`Bold`, `19pt`): Con số thống kê chính trên 4 thẻ KPI (`5 KH`, `2 HĐ`, `105 m³`, `1.365.050 ₫`).
- **Headline** (`Bold`, `13pt`): Tiêu đề chính của từng Form chức năng đặt ở thanh đầu trang.
- **Title** (`Semibold`, `10.75pt`): Tiêu đề khu vực bảng dữ liệu, khối tiến độ và cụm thao tác.
- **Body** (`Regular`, `9.25pt–9.5pt`): Dòng mô tả, ô dữ liệu `DataGridView` và mục menu con.
- **Label** (`Semibold`, `8.75pt–9.5pt`): Tiêu đề cột bảng, nút bấm, nhãn kỳ làm việc và trạng thái hóa đơn.

### Named Rules
**The Literal Ampersand Rule.** Mọi `Label` và `Button` chứa ký tự `&` (như `Thu tiền & Gạch nợ`) bắt buộc đặt `UseMnemonic = false` (hoặc nhân đôi `&&` trên `ToolStripStatusLabel`) để Windows Forms không nuốt mất dấu `&`.

## Layout

- **Cửa sổ điều hành chính (`frmMain`)**: Kích thước mặc định `1280×740`, kích thước tối thiểu `1120×720` để hiển thị trọn vẹn trên cả màn hình laptop `1366×768` lẫn màn hình rộng Full HD.
- **Trật tự Dock chuẩn trên `frmMain`**: `Menu` (`Top`, `38px`) $\rightarrow$ `pnlHeaderBar` (`Top`, `42px`) $\rightarrow$ `PhienLamViec` (`Bottom`, `28px`) $\rightarrow$ `pnlMain` (`Fill`). Mọi Form nghiệp vụ nhúng vào `pnlMain` với `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`.
- **Nhịp khoảng cách trên Form con**: Lề ngoài `Padding(22, 16, 22, 18)`, khoảng cách giữa các hàng khối `12px–14px`, khoảng cách giữa hai cột chính `16px` (`Margin` mỗi bên `8px`), đệm trong của thẻ `18px` ngang và `13px–14px` dọc.

## Elevation & Depth

Hệ thống phẳng theo cấu trúc sổ sách (**Tonal Layering**), không dùng bóng đổ giả lập trong GDI+. Chiều sâu được tạo ra nhờ 3 lớp sáng tối rõ rệt: khung điều hướng `#0F2942` $\rightarrow$ nền bàn làm việc `#F1F5F9` $\rightarrow$ mặt thẻ trắng `#FFFFFF` đóng khung viền mảnh `1px` `#DCE3EC`.

## Shapes

Sử dụng hình khối chữ nhật sắc cạnh chuẩn điều khiển gốc của Windows Forms (`FlatStyle.Flat`, viền `1px`), kết hợp dải chỉ báo ngang `3px` trên đỉnh thẻ KPI và dưới chân mục menu đang chọn. Không vẽ bo góc thủ công bằng `Region` gây răng cưa pixel trên WinForms.

## Components

### Buttons
- **Shape:** Chữ nhật phẳng (`FlatStyle.Flat`), chiều cao tiêu chuẩn `32px–34px` cho thanh công cụ và `50px–56px` cho ô thao tác nhanh trên bàn làm việc.
- **Primary:** Nền `#0369A1`, chữ `#FFFFFF`, `BorderSize = 0`, hover `#075985`, dùng cho hành động trọng tâm của màn hình.
- **Secondary:** Nền `#F8FAFC`, chữ `#0F2942`, viền `1px` `#CBD5E1`, hover nền `#E0F2FE` giúp phản hồi tức thì khi rê chuột.

### Cards / Containers
- **Background:** `#FFFFFF` đặt trực tiếp trên nền `#F1F5F9` (tuyệt đối không lồng thẻ trắng bên trong thẻ trắng).
- **Border:** Viền `1px` `#DCE3EC` vẽ qua sự kiện `Paint`; thẻ KPI có thêm thanh định danh ngữ nghĩa dày `3px` sát mép trên.

### Data Tables (`DataGridView`)
- **Style:** `BorderStyle.None` đặt trong khung viền `1px` `#E2E8F0`, `EnableHeadersVisualStyles = false`, ẩn cột đầu dòng (`RowHeadersVisible = false`), `SelectionMode = FullRowSelect`.
- **Header & Rows:** Tiêu đề cột cao `36px` nền `#F1F5F9` chữ `#334155`; dòng dữ liệu cao `34px` xen kẽ `#FFFFFF` / `#F8FAFC`, khi chọn tô nền `#E0F2FE` chữ `#0F2942`. Các cột sản lượng và tiền tệ luôn căn phải (`MiddleRight`).

### Navigation
- **MenuStrip (`frmMain`):** Cao `38px`, nền `#0F2942`, sử dụng `ToolStripProfessionalRenderer` riêng để tô nền `#1E4976` khi di chuột, nền `#173B5E` kèm vạch `#38BDF8` dày `3px` cho mục đang mở; menu con xổ xuống nền trắng `#FFFFFF`, ẩn lề ảnh xám (`ShowImageMargin = false`), hover `#E0F2FE`.

### Tiến độ Chu kỳ Thu ngân (Signature Component)
- Khối theo dõi tỷ lệ thực thu (`SoTienDaThu / TongTienThanhToan`) bằng thanh ngang cao `8px` (nền `#E2E8F0`, dải lấp đầy `#0369A1`), đi kèm 3 chỉ báo tác nghiệp tức thời: *Chỉ số chờ lập hóa đơn*, *Hóa đơn đã tất toán* và *Yêu cầu hỗ trợ chờ xử lý*.

## Do's and Don'ts

### Do:
- **Do** sử dụng `TableLayoutPanel` kết hợp `Dock = Fill` cho mọi Form con nhúng vào `pnlMain` để tự động co giãn mượt từ `1120×720` lên `1920×1080`.
- **Do** bật `DoubleBuffered = true` trên Form và `DataGridView` để triệt tiêu hiện tượng nháy hình khi đổi kích thước cửa sổ.
- **Do** định dạng tiền tệ thống nhất theo chuẩn Việt Nam (`#,##0 ₫`) và sản lượng kèm đơn vị (`#,##0 m³`), căn phải các cột số học trong bảng.
- **Do** giữ nguyên 100% control chuẩn của `System.Windows.Forms` trong `InitializeComponent()` để mở chỉnh sửa an toàn trên Visual Studio Designer.

### Don't:
- **Don't** đặt nhãn phụ viết hoa nhỏ (eyebrow/kicker) phía trên các tiêu đề chính.
- **Don't** chèn biểu tượng cảm xúc (emoji) hoặc ký tự Unicode trang trí vào nhãn, nút bấm hay mục menu.
- **Don't** vẽ đường viền màu dày trên `1px` ở cạnh trái/phải của thẻ (`border-left` dày) hoặc lồng thẻ bên trong thẻ.
- **Don't** gán tọa độ `Location` cố định cho các bảng hoặc thẻ dữ liệu khiến giao diện bị lệch hoặc trống nửa phải khi phóng to cửa sổ.
