using System.Drawing;
using System.Windows.Forms;

namespace Sira_W7
{


    public static class UiTheme
    {
        // Paleta
        public static readonly Color Bg = ColorTranslator.FromHtml("#F5F7FA");
        public static readonly Color Card = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color Border = ColorTranslator.FromHtml("#D0D7DE");
        public static readonly Color Text = ColorTranslator.FromHtml("#111827");

        public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
        public static readonly Color Success = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color Muted = ColorTranslator.FromHtml("#475569");

        public static Font FontBase(float size, FontStyle style = FontStyle.Regular)
            => new Font("Segoe UI", size, style);

        public static void ApplyForm(Form form)
        {
            form.BackColor = Bg;
            form.Font = FontBase(10);
            form.ForeColor = Text;

            // Reduce “ruido” de fondos con imágenes
            form.BackgroundImage = null;

            foreach (Control c in form.Controls)
                ApplyControl(c);
        }

        private static void ApplyControl(Control c)
        {
            // Aplicar recursivo primero
            foreach (Control child in c.Controls)
                ApplyControl(child);

            // “Cards”
            if (c is Panel p)
            {
                p.BackgroundImage = null;
                p.BackColor = Card;
                p.Padding = new Padding(12);
                p.Paint -= PanelBorderPaint;
                p.Paint += PanelBorderPaint;
            }

            if (c is GroupBox gb)
            {
                gb.BackColor = Card;
                gb.ForeColor = Text;
                gb.Font = FontBase(10, FontStyle.Bold);
            }

            if (c is Label lbl)
            {
                lbl.ForeColor = Text;
                // Quitar bordes “old school” donde no suma
                if (lbl.BorderStyle == BorderStyle.FixedSingle)
                    lbl.BorderStyle = BorderStyle.None;
            }

            if (c is Button b)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = Border;
                b.FlatAppearance.BorderSize = 1;
                b.Font = FontBase(10, FontStyle.Bold);
                b.Height = 38;
                b.Cursor = Cursors.Hand;

                // Colores por texto (regla rápida sin tocar diseñador)
                var t = (b.Text ?? "").ToUpperInvariant();

                if (t.Contains("CERRAR"))
                    StyleButton(b, Danger);
                else if (t.Contains("REGISTRAR"))
                    StyleButton(b, Primary);
                else if (t.Contains("RESPALDO"))
                    StyleButton(b, Muted);
                else if (t.Contains("PAPELETA"))
                    StyleButton(b, Muted);
                else if (t.Contains("AGREGAR"))
                    StyleButton(b, Muted);
                else
                    StyleButton(b, Muted);
            }

            if (c is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = FontBase(10);
            }

            if (c is DateTimePicker dtp)
            {
                dtp.Font = FontBase(10);
            }

            if (c is DataGridView gv)
            {
                StyleGrid(gv);
            }

            if (c is PictureBox pb)
            {
                // Evitar bordes gruesos tipo “legacy”
                if (pb.BorderStyle == BorderStyle.FixedSingle)
                    pb.BorderStyle = BorderStyle.FixedSingle; // ok, pero sin colores raros
                pb.BackColor = Card;
            }
        }

        private static void StyleButton(Button b, Color back)
        {
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.FlatAppearance.BorderColor = back;
        }

        private static void StyleGrid(DataGridView gv)
        {
            gv.BackgroundColor = Card;
            gv.BorderStyle = BorderStyle.None;
            gv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gv.GridColor = Border;

            gv.EnableHeadersVisualStyles = false;
            gv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#EEF2F7");
            gv.ColumnHeadersDefaultCellStyle.ForeColor = Text;
            gv.ColumnHeadersDefaultCellStyle.Font = FontBase(10, FontStyle.Bold);
            gv.ColumnHeadersHeight = 36;

            gv.DefaultCellStyle.BackColor = Card;
            gv.DefaultCellStyle.ForeColor = Text;
            gv.DefaultCellStyle.Font = FontBase(10);
            gv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DBEAFE");
            gv.DefaultCellStyle.SelectionForeColor = Text;

            gv.RowTemplate.Height = 32;
            gv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FAFBFC");

            gv.ReadOnly = true;
            gv.RowHeadersVisible = false;
            gv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gv.MultiSelect = false;
        }

        private static void PanelBorderPaint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;

            using (Pen pen = new Pen(Border, 1))
            {
                Rectangle rect = p.ClientRectangle;
                rect.Width -= 1;
                rect.Height -= 1;
                e.Graphics.DrawRectangle(pen, rect);
            }
        }
    }
}
