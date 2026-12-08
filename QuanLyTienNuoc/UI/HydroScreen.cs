using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.Forms.HeThong;

namespace QuanLyTienNuoc.UI
{
    // Hỗ trợ xem dữ liệu cho các màn hình đang hoàn thiện giao diện.
    // Không có lệnh INSERT/UPDATE/DELETE ở lớp này.
    internal static class HydroScreen
    {
        public static bool IsDesigner { get { return LicenseManager.UsageMode == LicenseUsageMode.Designtime; } }
        public static bool IsRecorder { get { return PhienDangNhap.VaiTro == "GhiChiSo"; } }
        public static bool CanReadFinance { get { return PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "KeToan" || PhienDangNhap.VaiTro == "LanhDao"; } }
        public static bool CanReadStaff { get { return PhienDangNhap.VaiTro == "Admin" || PhienDangNhap.VaiTro == "LanhDao"; } }
        public static bool HasSession { get { return CanReadFinance || IsRecorder; } }
        public static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls)
            { yield return child; foreach (Control nested in Descendants(child)) yield return nested; }
        }
        public static void Prepare(Form form)
        {
            HydroTheme.ApplyFormDefaults(form);
            foreach (Control control in Descendants(form))
            {
                var grid = control as DataGridView;
                if (grid != null)
                {
                    HydroTheme.FormatDataGridView(grid);
                    foreach (DataGridViewColumn c in grid.Columns)
                    {
                        if (c.HeaderText.Contains("₫") || c.HeaderText.Contains("m³") || c.DataPropertyName.StartsWith("ChiSo") || c.DataPropertyName == "SoHopDong" || c.DataPropertyName == "SoHoaDon")
                        { c.DefaultCellStyle.Format = "N0"; c.DefaultCellStyle.FormatProvider = HydroTheme.ViCulture; c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
                        if (c.DataPropertyName.StartsWith("Ngay") || c.DataPropertyName == "HanKiemDinh") c.DefaultCellStyle.Format = "dd/MM/yyyy";
                        c.DefaultCellStyle.NullValue = "—";
                    }
                    grid.CellFormatting += (s, e) => { if (e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].DataPropertyName == "TrangThai") HydroTheme.ApplyStatusFormatting(e, Convert.ToString(e.Value)); };
                }
                if (control is TabControl tabs) HydroTheme.StyleTabControl(tabs, 210, 34);
                if (control is TableLayoutPanel && control.BackColor == System.Drawing.Color.White) control.Paint += HydroTheme.PaintCard;
            }
        }
        public static SqlParameter[] Scope()
        { return new[] { new SqlParameter("@scope", IsRecorder), new SqlParameter("@nv", (object)PhienDangNhap.MaNV ?? DBNull.Value) }; }
        public static async Task<DataTable> ReadAsync(string sql, params SqlParameter[] parameters)
        { return await Task.Run(() => new KetNoi().ExecuteQuery(sql, parameters)); }
        public static DataTable Filter(DataTable source, string search, Func<DataRow, bool> predicate)
        {
            if (source == null) return null;
            var result = source.Clone(); string text = search.Trim();
            foreach (DataRow r in source.Rows)
                if (predicate(r) && (text.Length == 0 || r.ItemArray.Any(v => Convert.ToString(v, CultureInfo.CurrentCulture).IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0))) result.ImportRow(r);
            return result;
        }
        public static DataView FilterView(DataTable source, string search, Func<DataRow, bool> predicate)
        {
            if (source == null) return null;
            string key = source.Columns[0].ColumnName;
            string text = search.Trim();
            var matches = source.AsEnumerable().Where(r => predicate(r) && (text.Length == 0 || r.ItemArray.Any(v => Convert.ToString(v).IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0))).ToArray();
            source.DefaultView.RowFilter = matches.Length == source.Rows.Count ? "" : matches.Length == 0 ? "1=0" :
                string.Join(" OR ", matches.Select(r => "Convert([" + key + "], 'System.String') = '" + Convert.ToString(r[key]).Replace("'", "''") + "'"));
            return source.DefaultView;
        }
        public static string CountText(DataView view)
        { return view == null ? "Chưa tải dữ liệu." : view.Count == 0 ? "Không có kết quả phù hợp với bộ lọc." : "Hiển thị " + view.Count + " bản ghi. Chọn một dòng để xem chi tiết."; }
        public static DataRow Selected(DataGridView grid)
        { var row = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView; return row == null ? null : row.Row; }
        public static void Fill(Dictionary<string, Control> fields, DataRow row)
        {
            foreach (var item in fields)
            {
                if (item.Value.IsDisposed || item.Value.Disposing) continue;
                object value = row == null || !row.Table.Columns.Contains(item.Key) ? DBNull.Value : row[item.Key];
                if (item.Value is NumericUpDown number) number.Value = value == DBNull.Value ? number.Minimum : Math.Min(number.Maximum, Math.Max(number.Minimum, Convert.ToDecimal(value)));
                else if (item.Value is DateTimePicker date) { date.Checked = value != DBNull.Value; date.Value = value == DBNull.Value ? DateTime.Today : Convert.ToDateTime(value); }
                else if (item.Value is ComboBox combo)
                {
                    if (combo.DataSource != null && combo.Items.Count > 0) combo.SelectedValue = value == DBNull.Value ? "" : value;
                    else combo.SelectedIndex = value == DBNull.Value ? (combo.Items.Count > 0 ? 0 : -1) : combo.Items.IndexOf(Convert.ToString(value));
                }
                else item.Value.Text = value == DBNull.Value ? "" : Convert.ToString(value);
            }
        }
        public static string CountText(DataTable table)
        { return table == null ? "Chưa tải dữ liệu." : table.Rows.Count == 0 ? "Không có kết quả phù hợp với bộ lọc." : string.Format(HydroTheme.ViCulture, "Hiển thị {0:N0} bản ghi. Chọn một dòng để xem chi tiết.", table.Rows.Count); }
        public static string Failure(Exception ex)
        { return ex is SqlException ? "Không tải được dữ liệu SQL Server. Kiểm tra kết nối và nhấn Làm mới." : "Không tải được dữ liệu. Nhấn Làm mới để thử lại."; }
    }
}
