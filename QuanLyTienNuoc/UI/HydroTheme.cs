using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.UI
{
    public static class HydroTheme
    {
        public static readonly CultureInfo ViCulture = new CultureInfo("vi-VN");

        // Primary Tokens
        public static readonly Color HydroNavy = Color.FromArgb(15, 41, 66);
        public static readonly Color HydroNavyHover = Color.FromArgb(30, 73, 118);
        public static readonly Color HydroNavyActive = Color.FromArgb(23, 59, 94);
        public static readonly Color WaterOcean = Color.FromArgb(3, 105, 161);
        public static readonly Color WaterOceanDeep = Color.FromArgb(7, 89, 133);
        public static readonly Color WaterSkyIndicator = Color.FromArgb(56, 189, 248);
        public static readonly Color WaterIceTint = Color.FromArgb(224, 242, 254);
        public static readonly Color WaterIceBorder = Color.FromArgb(186, 230, 253);

        // Secondary & Tertiary Semantic Tokens
        public static readonly Color HydroTeal = Color.FromArgb(15, 118, 110);
        public static readonly Color RevenueEmerald = Color.FromArgb(21, 128, 61);
        public static readonly Color DebtAmber = Color.FromArgb(180, 83, 9);
        public static readonly Color DangerCrimson = Color.FromArgb(185, 28, 28);
        public static readonly Color DangerSoftTint = Color.FromArgb(254, 242, 242);
        public static readonly Color DangerSoftBorder = Color.FromArgb(254, 202, 202);

        // Neutral Surface & Ink Tokens
        public static readonly Color SlateGround = Color.FromArgb(241, 245, 249);
        public static readonly Color SurfaceWhite = Color.White;
        public static readonly Color SurfaceSubtle = Color.FromArgb(248, 250, 252);
        public static readonly Color BorderHairline = Color.FromArgb(220, 227, 236);
        public static readonly Color BorderControl = Color.FromArgb(203, 213, 225);
        public static readonly Color BorderGrid = Color.FromArgb(226, 232, 240);

        public static readonly Color InkPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color InkSecondary = Color.FromArgb(51, 65, 85);
        public static readonly Color InkMuted = Color.FromArgb(71, 85, 105);
        public static readonly Color InkCaption = Color.FromArgb(100, 116, 139);

        public static void ApplyFormDefaults(Form form)
        {
            if (form == null)
            {
                return;
            }

            EnableDoubleBuffer(form);
            ApplyLiteralAmpersand(form);
        }

        public static void EnableDoubleBuffer(Control control)
        {
            if (control == null)
            {
                return;
            }

            PropertyInfo prop = control.GetType().GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            prop?.SetValue(control, true, null);
        }

        public static void ApplyLiteralAmpersand(Control root)
        {
            if (root == null)
            {
                return;
            }

            if (root is Label lbl)
            {
                lbl.UseMnemonic = false;
            }
            else if (root is Button btn)
            {
                btn.UseMnemonic = false;
            }

            foreach (Control child in root.Controls)
            {
                ApplyLiteralAmpersand(child);
            }
        }

        public static void FormatDataGridView(DataGridView dgv)
        {
            if (dgv == null)
            {
                return;
            }

            EnableDoubleBuffer(dgv);

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.BackgroundColor = SurfaceWhite;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = BorderGrid;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 34;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = SlateGround,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = InkSecondary,
                Padding = new Padding(6, 0, 6, 0),
                SelectionBackColor = SlateGround,
                SelectionForeColor = InkSecondary,
                WrapMode = DataGridViewTriState.False
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = SurfaceWhite,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = InkPrimary,
                Padding = new Padding(6, 0, 6, 0),
                SelectionBackColor = WaterIceTint,
                SelectionForeColor = HydroNavy,
                WrapMode = DataGridViewTriState.False
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SurfaceSubtle
            };
        }

        public static void StyleTabControl(TabControl tabControl, int tabWidth = 215, int tabHeight = 36)
        {
            if (tabControl == null)
            {
                return;
            }

            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.ItemSize = new Size(tabWidth, tabHeight);
            tabControl.Padding = new Point(14, 6);
            tabControl.DrawItem -= TabControl_DrawItem;
            tabControl.DrawItem += TabControl_DrawItem;

            foreach (TabPage page in tabControl.TabPages)
            {
                page.BackColor = SlateGround;
            }
        }

        private static void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (!(sender is TabControl tabControl) || e.Index < 0 || e.Index >= tabControl.TabPages.Count)
            {
                return;
            }

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected || tabControl.SelectedIndex == e.Index;
            Rectangle tabRect = tabControl.GetTabRect(e.Index);
            string title = tabControl.TabPages[e.Index].Text;

            Color fillColor = isSelected ? SurfaceWhite : SlateGround;
            Color textColor = isSelected ? HydroNavy : InkMuted;

            using (SolidBrush bgBrush = new SolidBrush(fillColor))
            using (Pen borderPen = new Pen(BorderHairline, 1f))
            {
                e.Graphics.FillRectangle(bgBrush, tabRect);
                e.Graphics.DrawRectangle(borderPen, tabRect.X, tabRect.Y, tabRect.Width - 1, tabRect.Height);
            }

            if (isSelected)
            {
                using (SolidBrush indicatorBrush = new SolidBrush(WaterOcean))
                {
                    e.Graphics.FillRectangle(indicatorBrush, tabRect.X + 1, tabRect.Y + 1, Math.Max(1, tabRect.Width - 2), 3);
                }
            }

            using (Font tabFont = new Font("Segoe UI Semibold", 9.25F, isSelected ? FontStyle.Bold : FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    title,
                    tabFont,
                    tabRect,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        public static void PaintCard(object sender, PaintEventArgs e)
        {
            if (sender is Control ctl)
            {
                using (Pen borderPen = new Pen(BorderHairline, 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, ctl.Width - 1, ctl.Height - 1);
                }
            }
        }

        public static void PaintAccentCard(object sender, PaintEventArgs e)
        {
            if (sender is Control ctl)
            {
                Color accent = WaterOcean;
                if (ctl.Tag is string hex && !string.IsNullOrWhiteSpace(hex))
                {
                    accent = ColorTranslator.FromHtml(hex);
                }

                using (SolidBrush topBarBrush = new SolidBrush(accent))
                using (Pen borderPen = new Pen(BorderHairline, 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, ctl.Width - 1, ctl.Height - 1);
                    e.Graphics.FillRectangle(topBarBrush, 1, 1, Math.Max(1, ctl.Width - 2), 3);
                }
            }
        }

        public static void PaintBadge(object sender, PaintEventArgs e)
        {
            if (sender is Control ctl)
            {
                using (Pen borderPen = new Pen(WaterIceBorder, 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, ctl.Width - 1, ctl.Height - 1);
                }
            }
        }

        public static void PaintGridFrame(object sender, PaintEventArgs e)
        {
            if (sender is Control ctl)
            {
                using (Pen borderPen = new Pen(BorderGrid, 1f))
                {
                    e.Graphics.DrawRectangle(borderPen, 0, 0, ctl.Width - 1, ctl.Height - 1);
                }
            }
        }

        public static void ApplyStatusFormatting(DataGridViewCellFormattingEventArgs e, string statusValue)
        {
            if (e == null || string.IsNullOrWhiteSpace(statusValue))
            {
                return;
            }

            string s = statusValue.Trim();
            Font boldFont = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);

            if (s == "Đang hoạt động" || s == "Đang hiệu lực" || s == "Hoạt động" ||
                s == "Đang áp dụng" || s == "Đã thanh toán" || s == "Hợp lệ" ||
                s == "Xong" || s == "Đã lập HĐ" || s == "Hoạt động bình thường")
            {
                e.CellStyle.ForeColor = RevenueEmerald;
                e.CellStyle.Font = boldFont;
            }
            else if (s == "Thanh toán một phần" || s == "Đã chốt" || s == "Đang xử lý" ||
                     s == "Mới nhập" || s == "Nháp")
            {
                e.CellStyle.ForeColor = WaterOcean;
                e.CellStyle.Font = boldFont;
            }
            else if (s == "Chưa thanh toán" || s == "Chờ xử lý" || s == "Tạm ngừng")
            {
                e.CellStyle.ForeColor = DebtAmber;
                e.CellStyle.Font = boldFont;
            }
            else if (s == "Đã hủy" || s == "Ngừng giao dịch" || s == "Đã thanh lý" ||
                     s == "Hết hiệu lực" || s == "Đã thay thế" || s == "Hỏng/Ngừng sử dụng" ||
                     s == "Từ chối" || s == "Đã khóa" || s == "Ngừng hoạt động")
            {
                e.CellStyle.ForeColor = DangerCrimson;
                e.CellStyle.Font = boldFont;
            }
        }

        public static string FormatVnd(decimal value)
        {
            return string.Format(ViCulture, "{0:#,##0} ₫", value);
        }

        public static string FormatNumber(long value)
        {
            return value.ToString("#,##0", ViCulture);
        }

        public static string FormatM3(long value)
        {
            return string.Format(ViCulture, "{0:#,##0} m³", value);
        }

        public static void GhiNhatKyHeThong(
            KetNoi db,
            string hanhDong,
            string tenBang,
            string maBanGhi,
            string duLieuCu = null,
            string duLieuMoi = null)
        {
            if (db == null || string.IsNullOrWhiteSpace(hanhDong))
            {
                return;
            }

            try
            {
                int? maTK = PhienDangNhap.MaTK > 0 ? (int?)PhienDangNhap.MaTK : null;
                string nguoiThucHien = !string.IsNullOrWhiteSpace(PhienDangNhap.HoTen)
                    ? PhienDangNhap.HoTen
                    : (!string.IsNullOrWhiteSpace(PhienDangNhap.TenDangNhap) ? PhienDangNhap.TenDangNhap : "Hệ thống");

                const string sql = @"
                    INSERT INTO NhatKyHeThong (MaTK, NguoiThucHien, DiaChiIP, HanhDong, TenBang, MaBanGhi, DuLieuCu, DuLieuMoi)
                    VALUES (@MaTK, @NguoiThucHien, @DiaChiIP, @HanhDong, @TenBang, @MaBanGhi, @DuLieuCu, @DuLieuMoi)";

                db.ExecuteNonQuery(
                    sql,
                    new SqlParameter("@MaTK", (object)maTK ?? DBNull.Value),
                    new SqlParameter("@NguoiThucHien", nguoiThucHien),
                    new SqlParameter("@DiaChiIP", LayDiaChiIP()),
                    new SqlParameter("@HanhDong", hanhDong),
                    new SqlParameter("@TenBang", (object)tenBang ?? DBNull.Value),
                    new SqlParameter("@MaBanGhi", (object)maBanGhi ?? DBNull.Value),
                    new SqlParameter("@DuLieuCu", (object)duLieuCu ?? DBNull.Value),
                    new SqlParameter("@DuLieuMoi", (object)duLieuMoi ?? DBNull.Value));
            }
            catch
            {
                // Không làm gián đoạn tác vụ chính nếu không ghi được log phụ
            }
        }

        private static string LayDiaChiIP()
        {
            try
            {
                foreach (IPAddress ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch
            {
            }

            return "127.0.0.1";
        }
    }
}
