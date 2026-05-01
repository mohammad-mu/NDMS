using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Reflection;

namespace NDMS
{
    public static class ThemeEngine
    {
        private static PrivateFontCollection pfc = new PrivateFontCollection();

        private static readonly Color ColorBack = ColorTranslator.FromHtml("#FDFDFD");
        private static readonly Color ColorPrimary = ColorTranslator.FromHtml("#292963");
        private static readonly Color ColorSecondary = ColorTranslator.FromHtml("#416CAA");
        private static readonly Color ColorGridRow = ColorTranslator.FromHtml("#F5F7FA");

        public static Font FontBold;
        public static Font FontSemiBold;

        static ThemeEngine()
        {
            LoadFonts();

            if (pfc.Families.Length > 0)
            {
                FontBold = new Font(pfc.Families[0], 9f, FontStyle.Bold);
                FontSemiBold = new Font(pfc.Families[0], 8.5f, FontStyle.Regular);
            }
            else
            {
                FontBold = new Font("Segoe UI", 9f, FontStyle.Bold);
                FontSemiBold = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            }
        }

        private static void LoadFonts()
        {
            string fontName = "NDMS.Resources.IBMPlexSansArabic-Bold.ttf";
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(fontName))
            {
                if (stream == null) return;
                byte[] fontData = new byte[stream.Length];
                stream.Read(fontData, 0, (int)stream.Length);
                IntPtr fontPtr = Marshal.AllocCoTaskMem(fontData.Length);
                Marshal.Copy(fontData, 0, fontPtr, fontData.Length);
                pfc.AddMemoryFont(fontPtr, fontData.Length);
                Marshal.FreeCoTaskMem(fontPtr);
            }
        }

        public static void Apply(Form form)
        {
            form.BackColor = ColorBack;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.Sizable;

            form.Resize += (s, e) =>
            {
                if (form.WindowState == FormWindowState.Maximized)
                {
                    form.Region = null;
                }
                else
                {
                    UpdateRegion(form, 10);
                }
            };

            if (form.WindowState != FormWindowState.Maximized)
                UpdateRegion(form, 10);

            foreach (Control c in form.Controls)
            {
                ApplyToControl(c);
            }
        }

        private static void ApplyToControl(Control c)
        {
            if (c is Label lbl)
            {
                lbl.ForeColor = ColorPrimary;
                lbl.Font = FontBold;
            }
            else if (c is Button btn)
            {
                btn.BackColor = ColorSecondary;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = FontBold;
                btn.Cursor = Cursors.Hand;
                UpdateRegion(btn, 6);
                btn.Resize += (s, e) => UpdateRegion(btn, 6);
            }
            else if (c is DataGridView dgv)
            {
                StyleGrid(dgv);
            }
            else if (c is TextBox || c is ComboBox)
            {
                c.Font = FontSemiBold;
                c.ForeColor = ColorPrimary;
            }

            if (c.HasChildren)
            {
                foreach (Control child in c.Controls)
                {
                    ApplyToControl(child);
                }
            }
        }

        private static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = ColorBack;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(235, 235, 235);
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorPrimary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold;
            dgv.ColumnHeadersHeight = 35;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgv.DefaultCellStyle.BackColor = ColorBack;
            dgv.DefaultCellStyle.ForeColor = ColorPrimary;
            dgv.DefaultCellStyle.Font = FontSemiBold;
            dgv.DefaultCellStyle.SelectionBackColor = ColorSecondary;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.RowTemplate.Height = 32;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorGridRow;
        }

        private static void UpdateRegion(Control control, int radius)
        {
            if (control.Width <= radius || control.Height <= radius) return;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                control.Region = new Region(path);
            }
        }
    }
}