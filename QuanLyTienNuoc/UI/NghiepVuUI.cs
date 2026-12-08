using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyTienNuoc.UI
{
    internal static class NghiepVuUI
    {
        internal static ToolStrip Toolbar(Form form)
        {
            var bar = new ToolStrip { Dock = DockStyle.Bottom, GripStyle = ToolStripGripStyle.Hidden, Height = 34 };
            form.Controls.Add(bar); bar.SendToBack(); return bar;
        }
        internal static void Action(ToolStrip bar, string text, EventHandler handler)
        { var item = new ToolStripButton(text); item.Click += handler; bar.Items.Add(item); }
        internal static string Prompt(IWin32Window owner, string title, string label)
        {
            using (var form = new Form { Text = title, Width = 540, Height = 240, StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false })
            {
                var box = new TextBox { Dock = DockStyle.Fill, Multiline = true, MaxLength = 255, ScrollBars = ScrollBars.Vertical };
                var ok = new Button { Text = "Xác nhận", Dock = DockStyle.Bottom, Height = 36, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Hủy", Dock = DockStyle.Bottom, Height = 32, DialogResult = DialogResult.Cancel };
                form.Controls.Add(box); form.Controls.Add(new Label { Text = label, Dock = DockStyle.Top, Height = 40 }); form.Controls.Add(ok); form.Controls.Add(cancel);
                form.CancelButton = cancel;
                return form.ShowDialog(owner) == DialogResult.OK ? box.Text.Trim() : null;
            }
        }
        internal static DateTime? DueDate(IWin32Window owner)
        {
            using (var f = new Form { Text = "Hạn thanh toán hóa đơn", Width = 390, Height = 160, StartPosition = FormStartPosition.CenterParent })
            {
                var date = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Short, MinDate = DateTime.Today, Value = DateTime.Today.AddDays(15) };
                var ok = new Button { Text = "Lập hóa đơn nháp", Dock = DockStyle.Bottom, DialogResult = DialogResult.OK, Height = 36 };
                f.Controls.Add(date); f.Controls.Add(ok); return f.ShowDialog(owner) == DialogResult.OK ? (DateTime?)date.Value.Date : null;
            }
        }
        internal static void Export(IWin32Window owner, DataTable table, string name)
        {
            if (table == null || table.Rows.Count == 0) throw new InvalidOperationException("Không có dữ liệu để xuất.");
            using (var dialog = new SaveFileDialog { Filter = "CSV UTF-8 (*.csv)|*.csv", FileName = name + ".csv" })
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return;
                using (var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(c => Csv(c.ColumnName))));
                    foreach (DataRow row in table.Rows) writer.WriteLine(string.Join(",", row.ItemArray.Select(v => Csv(Convert.ToString(v, HydroTheme.ViCulture)))));
                }
            }
        }
        private static string Csv(string text)
        {
            // Chặn công thức khi mở CSV trong phần mềm bảng tính.
            if (text.Length > 0 && "=+-@\t\r\n".IndexOf(text[0]) >= 0) text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
        internal static void Print(IWin32Window owner, string title, string content)
        {
            using (var document = new PrintDocument())
            using (var preview = new PrintPreviewDialog { Width = 1000, Height = 760, Document = document })
            using (var font = new Font("Arial", 11))
            {
                string remaining = content; int page = 0; document.DocumentName = title;
                document.BeginPrint += (s, e) => { remaining = content; page = 0; };
                document.PrintPage += (s, e) =>
                {
                    page++; var area = new RectangleF(e.MarginBounds.X, e.MarginBounds.Y, e.MarginBounds.Width, e.MarginBounds.Height - 30);
                    int chars, lines;
                    e.Graphics.MeasureString(remaining, font, area.Size, StringFormat.GenericTypographic, out chars, out lines);
                    if (chars == 0) { e.Cancel = true; return; }
                    e.Graphics.DrawString(remaining.Substring(0, chars), font, Brushes.Black, area, StringFormat.GenericTypographic);
                    remaining = remaining.Substring(chars);
                    e.Graphics.DrawString("Trang " + page, font, Brushes.Gray, e.MarginBounds.Left, e.MarginBounds.Bottom - 20);
                    e.HasMorePages = remaining.Length > 0;
                };
                preview.ShowDialog(owner);
            }
        }
    }
}
