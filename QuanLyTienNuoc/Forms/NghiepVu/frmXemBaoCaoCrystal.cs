using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using QuanLyTienNuoc.Reports;
using QuanLyTienNuoc.UI;

namespace QuanLyTienNuoc.Forms.NghiepVu
{
    public partial class frmXemBaoCaoCrystal : Form
    {
        private readonly ReportDocument _document;
        private readonly string _tenTepGoiY;

        public frmXemBaoCaoCrystal()
        {
            InitializeComponent();
            HydroTheme.ApplyFormDefaults(this);
        }

        internal frmXemBaoCaoCrystal(ReportDocument document, string tieuDe, string tenTepGoiY)
            : this()
        {
            _document = document;
            _tenTepGoiY = string.IsNullOrWhiteSpace(tenTepGoiY) ? "BaoCao" : tenTepGoiY;

            Text = tieuDe;
            lblTieuDe.Text = tieuDe;
            pnlToolbar.Paint += HydroTheme.PaintCard;

            crViewer.ReportSource = _document;
            crViewer.Refresh();

            btnXuatPdf.Click += (s, e) => Export(ExportFormatType.PortableDocFormat);
            btnXuatExcel.Click += (s, e) => Export(ExportFormatType.Excel);
            btnXuatWord.Click += (s, e) => Export(ExportFormatType.WordForWindows);
            btnIn.Click += (s, e) =>
            {
                try
                {
                    crViewer.PrintReport();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "In báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            btnDong.Click += (s, e) => Close();

            FormClosed += (s, e) =>
            {
                crViewer.ReportSource = null;
                if (_document != null)
                {
                    _document.Close();
                    _document.Dispose();
                }
            };
        }

        private void Export(ExportFormatType format)
        {
            try
            {
                BaoCaoDichVu.XuatCrystalRaTep(this, _document, _tenTepGoiY, format);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
