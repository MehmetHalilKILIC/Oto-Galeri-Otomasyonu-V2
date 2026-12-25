using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace GaleriV2
{
    // Zaman çizelgesinin birimi milisaniye.
    internal static class Sunum
    {
        internal const int Sure = 66000;
        static readonly int[] baslangic = { 0, 6000, 12000, 19000, 25000, 31000, 37000, 43000, 51000, 58000 };

        internal static int Slayt(int zaman)
        {
            int i = Array.BinarySearch(baslangic, zaman);
            return i >= 0 ? i : Math.Max(0, ~i - 1);
        }

        internal static int Konum(int index)
        {
            return index >= baslangic.Length ? Sure : baslangic[Math.Max(0, index)];
        }

        internal static Bitmap Resim(int index)
        {
            string ad = "Slayt" + index.ToString("00") + ".png";
            using (var stream = typeof(Sunum).Assembly.GetManifestResourceStream(ad))
            {
                if (stream == null) throw new InvalidOperationException(ad + " bulunamadı.");
                using (var image = Image.FromStream(stream)) return new Bitmap(image);
            }
        }
    }

    internal sealed class Tanitim : Form
    {
        readonly PictureBox ekran = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
        readonly TrackBar zaman = new TrackBar { Maximum = Sunum.Sure / 100, TickStyle = TickStyle.None, Dock = DockStyle.Fill };
        readonly Label sure = new Label { TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill };
        readonly Button oynat, tam;
        readonly Stopwatch saat = new Stopwatch();
        readonly Timer timer = new Timer { Interval = 80 };
        int konum, index = -1;
        FormWindowState oncekiDurum;

        internal Tanitim()
        {
            Text = "Oto Galeri V2  /  Tanıtım";
            BackColor = Color.FromArgb(8, 24, 38);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1024, 640);
            MinimumSize = new Size(740, 410);
            KeyPreview = true;
            var panel = new TableLayoutPanel {
                Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(8),
                ColumnCount = 6, RowCount = 1
            };
            foreach (int w in new[] { 110, 94, 94, 0, 122, 128 })
                panel.ColumnStyles.Add(w == 0 ? new ColumnStyle(SizeType.Percent, 100) : new ColumnStyle(SizeType.Absolute, w));
            oynat = Dugme("Oynat", Oynat);
            oynat.BackColor = Color.FromArgb(0, 110, 96);
            tam = Dugme("Tam ekran", TamEkran);
            panel.Controls.Add(oynat);
            panel.Controls.Add(Dugme("Önceki", () => Git(Sunum.Konum(index - 1))));
            panel.Controls.Add(Dugme("Sonraki", () => Git(Sunum.Konum(index + 1))));
            panel.Controls.Add(zaman);
            panel.Controls.Add(sure);
            panel.Controls.Add(tam);
            Controls.Add(ekran);
            Controls.Add(panel);
            ekran.Cursor = Cursors.Hand;
            ekran.Click += (s, e) => Oynat();
            zaman.AccessibleName = "Sunum konumu";
            zaman.Scroll += (s, e) => Git(zaman.Value * 100);
            timer.Tick += (s, e) => Goster();
            Goster();
        }

        static Button Dugme(string metin, Action islem)
        {
            var b = new Button { Text = metin, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(23, 51, 75), ForeColor = Color.White };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => islem();
            return b;
        }

        void Oynat()
        {
            if (saat.IsRunning) saat.Stop();
            else
            {
                if (konum + saat.ElapsedMilliseconds >= Sunum.Sure) Git(0);
                saat.Start();
            }
            Goster();
        }

        void Git(int ms)
        {
            bool devam = saat.IsRunning;
            konum = ms;
            saat.Reset();
            if (devam) saat.Start();
            Goster();
        }

        void Goster()
        {
            int ms = (int)Math.Min(Sunum.Sure, konum + saat.ElapsedMilliseconds);
            if (ms == Sunum.Sure) saat.Stop();
            timer.Enabled = saat.IsRunning;
            int yeni = Sunum.Slayt(ms);
            if (yeni != index)
            {
                var eski = ekran.Image;
                ekran.Image = Sunum.Resim(yeni);
                if (eski != null) eski.Dispose();
                index = yeni;
            }
            zaman.Value = ms / 100;
            sure.Text = String.Format("{0}:{1:00} / 1:06", ms / 60000, ms / 1000 % 60);
            oynat.Text = saat.IsRunning ? "Duraklat" : ms == Sunum.Sure ? "Tekrar" : "Oynat";
        }

        void TamEkran()
        {
            if (FormBorderStyle == FormBorderStyle.None)
            {
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.Sizable;
                WindowState = oncekiDurum;
                tam.Text = "Tam ekran";
            }
            else
            {
                oncekiDurum = WindowState;
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                tam.Text = "Pencere";
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys key)
        {
            if (key == Keys.F11 || (key == Keys.Escape && FormBorderStyle == FormBorderStyle.None))
            { TamEkran(); return true; }
            if (key == Keys.Escape) { Close(); return true; }
            return base.ProcessCmdKey(ref msg, key);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                if (ekran.Image != null) { ekran.Image.Dispose(); ekran.Image = null; }
            }
            base.Dispose(disposing);
        }
    }
}
