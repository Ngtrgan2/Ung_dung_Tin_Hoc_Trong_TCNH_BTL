using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.DanhMuc
{
    internal sealed class frmHoDangKyTuyen : Form
    {
        private readonly string routeId;
        private readonly DataGridView grid = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        private readonly TextBox search = new TextBox { Dock = DockStyle.Fill };
        private readonly ComboBox status = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label summary = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        private readonly Label empty = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.White };
        private readonly Button refresh = new Button { Text = "Làm mới", Dock = DockStyle.Fill };
        private DataTable data;
        private bool loading;

        public frmHoDangKyTuyen(string routeId, string routeName)
        {
            this.routeId = routeId;
            Text = "Các hộ đăng ký · " + routeId;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            ClientSize = new Size(1120, 580);
            MinimumSize = new Size(900, 460);
            Font = new Font("Segoe UI", 9F);
            BackColor = HydroTheme.SlateGround;
            ForeColor = HydroTheme.InkPrimary;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 5 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            Controls.Add(layout);
            layout.Controls.Add(new Label { Text = routeId + " · " + routeName, Dock = DockStyle.Fill, AutoEllipsis = true,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = HydroTheme.HydroNavy, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            layout.Controls.Add(new Label { Text = "Các hộ / khách hàng đăng ký trong tuyến. Mỗi dòng là một hợp đồng cấp nước.",
                Dock = DockStyle.Fill, ForeColor = HydroTheme.InkMuted, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);

            var filters = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Margin = new Padding(0, 6, 0, 6) };
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            filters.Controls.Add(new Label { Text = "Tìm tên, mã khách hàng, hợp đồng, địa chỉ hoặc điện thoại", Dock = DockStyle.Fill }, 0, 0);
            filters.Controls.Add(new Label { Text = "Trạng thái hợp đồng", Dock = DockStyle.Fill }, 1, 0);
            filters.Controls.Add(search, 0, 1);
            filters.Controls.Add(status, 1, 1);
            filters.Controls.Add(refresh, 2, 1);
            status.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang hiệu lực", "Tạm ngừng", "Đã thanh lý" });
            status.SelectedIndex = 0;
            layout.Controls.Add(filters, 0, 2);

            AddColumn("MaKH", "Mã KH", 75, 9);
            AddColumn("HoTen", "Hộ / Khách hàng", 155, 21);
            AddColumn("SoDienThoai", "Điện thoại", 100, 12);
            AddColumn("MaHopDong", "Mã hợp đồng", 110, 13);
            AddColumn("DiaChiSuDung", "Địa chỉ sử dụng", 185, 25);
            AddColumn("NgayKy", "Ngày ký", 90, 10);
            AddColumn("TrangThai", "Trạng thái HĐ", 120, 14);
            var body = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            body.Controls.Add(grid);
            body.Controls.Add(empty);
            layout.Controls.Add(body, 0, 3);

            var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 8, 0, 0) };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            var close = new Button { Text = "Đóng", Dock = DockStyle.Fill, DialogResult = DialogResult.Cancel };
            footer.Controls.Add(summary, 0, 0);
            footer.Controls.Add(close, 1, 0);
            layout.Controls.Add(footer, 0, 4);
            CancelButton = close;
            HydroScreen.Prepare(this);

            search.TextChanged += (s, e) => ApplyFilter();
            status.SelectedIndexChanged += (s, e) => ApplyFilter();
            refresh.Click += async (s, e) => await LoadCustomersAsync();
            Shown += async (s, e) => await LoadCustomersAsync();
        }

        private void AddColumn(string field, string title, int minimumWidth, float weight)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = field, DataPropertyName = field,
                HeaderText = title, MinimumWidth = minimumWidth, FillWeight = weight });
        }

        private async Task LoadCustomersAsync()
        {
            if (loading) return;
            data = null;
            grid.DataSource = null;
            grid.Visible = false;
            empty.Visible = true;
            summary.Text = "";
            if (!HydroScreen.HasSession) { empty.Text = "Tài khoản không có quyền xem danh sách này."; return; }
            loading = true;
            refresh.Enabled = search.Enabled = status.Enabled = false;
            empty.Text = "Đang tải danh sách các hộ đăng ký...";
            try
            {
                var parameters = HydroScreen.Scope().Concat(new[] { new SqlParameter("@route", routeId) }).ToArray();
                var result = await HydroScreen.ReadAsync(@"
                    SELECT kh.MaKH, kh.HoTen, kh.SoDienThoai, hd.MaHopDong,
                           hd.DiaChiSuDung, hd.NgayKy, hd.TrangThai
                    FROM HopDong hd
                    INNER JOIN KhachHang kh ON kh.MaKH = hd.MaKH
                    INNER JOIN TuyenNuoc tn ON tn.MaTuyen = hd.MaTuyen
                    WHERE hd.MaTuyen = @route AND (@scope = 0 OR tn.MaNVPhuTrach = @nv)
                    ORDER BY kh.HoTen, kh.MaKH, hd.NgayKy DESC, hd.MaHopDong", parameters);
                if (IsDisposed || Disposing) return;
                data = result;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing) empty.Text = HydroScreen.Failure(ex);
            }
            finally
            {
                loading = false;
                if (!IsDisposed && !Disposing) refresh.Enabled = search.Enabled = status.Enabled = true;
            }
        }

        private void ApplyFilter()
        {
            if (data == null || IsDisposed || Disposing) return;
            var filtered = HydroScreen.Filter(data, search.Text,
                row => status.SelectedIndex == 0 || Convert.ToString(row["TrangThai"]) == Convert.ToString(status.SelectedItem));
            grid.DataSource = filtered;
            grid.Visible = filtered.Rows.Count > 0;
            empty.Visible = !grid.Visible;
            empty.Text = data.Rows.Count == 0 ? "Tuyến này chưa có hộ đăng ký cấp nước trong phạm vi được xem."
                : "Không tìm thấy hộ đăng ký phù hợp với bộ lọc.";
            int customers = filtered.AsEnumerable().Select(row => Convert.ToString(row["MaKH"])).Distinct().Count();
            summary.Text = string.Format("Hiển thị {0} hộ / khách hàng · {1}/{2} hợp đồng", customers, filtered.Rows.Count, data.Rows.Count);
        }
    }
}
