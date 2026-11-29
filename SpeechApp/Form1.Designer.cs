namespace SpeechApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpTts = new System.Windows.Forms.GroupBox();
            this.txtOkunacakMetin = new System.Windows.Forms.TextBox();
            this.lblHiz = new System.Windows.Forms.Label();
            this.trkHiz = new System.Windows.Forms.TrackBar();
            this.lblSesSeviyesi = new System.Windows.Forms.Label();
            this.trkSesSeviyesi = new System.Windows.Forms.TrackBar();
            this.cmbSesSecimi = new System.Windows.Forms.ComboBox();
            this.btnOku = new System.Windows.Forms.Button();
            this.btnDuraklat = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.grpStt = new System.Windows.Forms.GroupBox();
            this.txtTaninanMetin = new System.Windows.Forms.TextBox();
            this.btnDinleBaslat = new System.Windows.Forms.Button();
            this.btnDinleDurdur = new System.Windows.Forms.Button();
            this.btnMetniKaydet = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();

            this.grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkHiz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkSesSeviyesi)).BeginInit();
            this.grpStt.SuspendLayout();
            this.SuspendLayout();

            // Form1 (Gece Laciverti & Mor Tema)
            this.BackColor = System.Drawing.Color.FromArgb(15, 16, 42);
            this.ClientSize = new System.Drawing.Size(780, 560);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sesli Asistan: Text-to-Speech & Speech-to-Text - YMH219";

            // lblBaslik
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(192, 132, 252);
            this.lblBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblBaslik.Size = new System.Drawing.Size(740, 28);
            this.lblBaslik.Text = "SES SENTEZLEME (TTS) VE SES TANIMA (STT) STÜDYOSU";

            // grpTts (Metinden Sese)
            this.grpTts.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.grpTts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpTts.Location = new System.Drawing.Point(16, 48);
            this.grpTts.Size = new System.Drawing.Size(748, 235);
            this.grpTts.Text = "1. METİNDEN SESE (TEXT-TO-SPEECH)";

            this.txtOkunacakMetin.BackColor = System.Drawing.Color.FromArgb(26, 27, 65);
            this.txtOkunacakMetin.ForeColor = System.Drawing.Color.FromArgb(243, 232, 255);
            this.txtOkunacakMetin.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtOkunacakMetin.Location = new System.Drawing.Point(15, 28);
            this.txtOkunacakMetin.Multiline = true;
            this.txtOkunacakMetin.Size = new System.Drawing.Size(470, 145);
            this.txtOkunacakMetin.Text = "Merhaba! Nesne Yönelimli Programlama dersi ses sentezleme uygulaması başarıyla çalışıyor.";

            this.cmbSesSecimi.BackColor = System.Drawing.Color.FromArgb(26, 27, 65);
            this.cmbSesSecimi.ForeColor = System.Drawing.Color.White;
            this.cmbSesSecimi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSesSecimi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSesSecimi.Location = new System.Drawing.Point(500, 28);
            this.cmbSesSecimi.Size = new System.Drawing.Size(232, 25);

            this.lblHiz.ForeColor = System.Drawing.Color.FromArgb(216, 180, 254);
            this.lblHiz.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHiz.Location = new System.Drawing.Point(500, 62);
            this.lblHiz.Size = new System.Drawing.Size(230, 20);
            this.lblHiz.Text = "Konuşma Hızı: 0";

            this.trkHiz.Location = new System.Drawing.Point(500, 82);
            this.trkHiz.Minimum = -5;
            this.trkHiz.Maximum = 5;
            this.trkHiz.Value = 0;
            this.trkHiz.Size = new System.Drawing.Size(232, 35);

            this.lblSesSeviyesi.ForeColor = System.Drawing.Color.FromArgb(216, 180, 254);
            this.lblSesSeviyesi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSesSeviyesi.Location = new System.Drawing.Point(500, 122);
            this.lblSesSeviyesi.Size = new System.Drawing.Size(230, 20);
            this.lblSesSeviyesi.Text = "Ses Seviyesi: %100";

            this.trkSesSeviyesi.Location = new System.Drawing.Point(500, 142);
            this.trkSesSeviyesi.Minimum = 0;
            this.trkSesSeviyesi.Maximum = 100;
            this.trkSesSeviyesi.Value = 100;
            this.trkSesSeviyesi.TickFrequency = 10;
            this.trkSesSeviyesi.Size = new System.Drawing.Size(232, 35);

            this.btnOku.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnOku.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOku.ForeColor = System.Drawing.Color.White;
            this.btnOku.Location = new System.Drawing.Point(15, 185);
            this.btnOku.Size = new System.Drawing.Size(160, 36);
            this.btnOku.Text = "Sesli Oku";

            this.btnDuraklat.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnDuraklat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuraklat.ForeColor = System.Drawing.Color.White;
            this.btnDuraklat.Location = new System.Drawing.Point(185, 185);
            this.btnDuraklat.Size = new System.Drawing.Size(150, 36);
            this.btnDuraklat.Text = "Duraklat / Devam";

            this.btnDurdur.BackColor = System.Drawing.Color.FromArgb(190, 24, 93);
            this.btnDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurdur.ForeColor = System.Drawing.Color.White;
            this.btnDurdur.Location = new System.Drawing.Point(345, 185);
            this.btnDurdur.Size = new System.Drawing.Size(140, 36);
            this.btnDurdur.Text = "Durdur";

            this.grpTts.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.txtOkunacakMetin, this.cmbSesSecimi, this.lblHiz, this.trkHiz,
                this.lblSesSeviyesi, this.trkSesSeviyesi, this.btnOku, this.btnDuraklat, this.btnDurdur
            });

            // grpStt (Sesten Metne)
            this.grpStt.ForeColor = System.Drawing.Color.FromArgb(192, 132, 252);
            this.grpStt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpStt.Location = new System.Drawing.Point(16, 295);
            this.grpStt.Size = new System.Drawing.Size(748, 220);
            this.grpStt.Text = "2. SESTEN METNE (SPEECH-TO-TEXT / MİKROFON)";

            this.txtTaninanMetin.BackColor = System.Drawing.Color.FromArgb(26, 27, 65);
            this.txtTaninanMetin.ForeColor = System.Drawing.Color.FromArgb(233, 213, 255);
            this.txtTaninanMetin.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTaninanMetin.Location = new System.Drawing.Point(15, 28);
            this.txtTaninanMetin.Multiline = true;
            this.txtTaninanMetin.ReadOnly = true;
            this.txtTaninanMetin.Size = new System.Drawing.Size(717, 130);

            this.btnDinleBaslat.BackColor = System.Drawing.Color.FromArgb(147, 51, 234);
            this.btnDinleBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDinleBaslat.ForeColor = System.Drawing.Color.White;
            this.btnDinleBaslat.Location = new System.Drawing.Point(15, 170);
            this.btnDinleBaslat.Size = new System.Drawing.Size(210, 36);
            this.btnDinleBaslat.Text = "Mikrofonu Başlat (Dinle)";

            this.btnDinleDurdur.BackColor = System.Drawing.Color.FromArgb(55, 48, 107);
            this.btnDinleDurdur.Enabled = false;
            this.btnDinleDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDinleDurdur.ForeColor = System.Drawing.Color.White;
            this.btnDinleDurdur.Location = new System.Drawing.Point(235, 170);
            this.btnDinleDurdur.Size = new System.Drawing.Size(180, 36);
            this.btnDinleDurdur.Text = "Dinlemeyi Durdur";

            this.btnMetniKaydet.BackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            this.btnMetniKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMetniKaydet.ForeColor = System.Drawing.Color.White;
            this.btnMetniKaydet.Location = new System.Drawing.Point(542, 170);
            this.btnMetniKaydet.Size = new System.Drawing.Size(190, 36);
            this.btnMetniKaydet.Text = "Metni Kaydet (.txt)";

            this.grpStt.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.txtTaninanMetin, this.btnDinleBaslat, this.btnDinleDurdur, this.btnMetniKaydet
            });

            // lblDurum
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(196, 181, 253);
            this.lblDurum.Location = new System.Drawing.Point(16, 524);
            this.lblDurum.Size = new System.Drawing.Size(748, 24);
            this.lblDurum.Text = "DURUM: Hazır.";

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblBaslik, this.grpTts, this.grpStt, this.lblDurum
            });

            this.grpTts.ResumeLayout(false);
            this.grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkHiz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkSesSeviyesi)).EndInit();
            this.grpStt.ResumeLayout(false);
            this.grpStt.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpTts;
        private System.Windows.Forms.TextBox txtOkunacakMetin;
        private System.Windows.Forms.ComboBox cmbSesSecimi;
        private System.Windows.Forms.Label lblHiz;
        private System.Windows.Forms.TrackBar trkHiz;
        private System.Windows.Forms.Label lblSesSeviyesi;
        private System.Windows.Forms.TrackBar trkSesSeviyesi;
        private System.Windows.Forms.Button btnOku;
        private System.Windows.Forms.Button btnDuraklat;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.GroupBox grpStt;
        private System.Windows.Forms.TextBox txtTaninanMetin;
        private System.Windows.Forms.Button btnDinleBaslat;
        private System.Windows.Forms.Button btnDinleDurdur;
        private System.Windows.Forms.Button btnMetniKaydet;
        private System.Windows.Forms.Label lblDurum;
    }
}