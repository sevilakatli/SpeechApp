using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private readonly MetinOkuyucu _okuyucu = new MetinOkuyucu();
        private readonly SesTanimaMotoru _tanimaMotoru = new SesTanimaMotoru();

        public Form1()
        {
            InitializeComponent();
            SesleriYukle();
            OlaylariBagla();
        }

        private void SesleriYukle()
        {
            var sesler = _okuyucu.YukluSesleriGetir();
            cmbSesSecimi.Items.Clear();
            foreach (var ses in sesler)
                cmbSesSecimi.Items.Add(ses);

            if (cmbSesSecimi.Items.Count > 0)
                cmbSesSecimi.SelectedIndex = 0;
        }

        private void OlaylariBagla()
        {
            // Hız ve ses seviyesi kaydırıcıları
            trkHiz.Scroll += (s, e) =>
            {
                lblHiz.Text = $"Konuşma Hızı: {trkHiz.Value}";
                _okuyucu.HizVeSeviyeAyarla(trkHiz.Value, trkSesSeviyesi.Value);
            };

            trkSesSeviyesi.Scroll += (s, e) =>
            {
                lblSesSeviyesi.Text = $"Ses Seviyesi: %{trkSesSeviyesi.Value}";
                _okuyucu.HizVeSeviyeAyarla(trkHiz.Value, trkSesSeviyesi.Value);
            };

            cmbSesSecimi.SelectedIndexChanged += (s, e) =>
            {
                if (cmbSesSecimi.SelectedItem is string secilenSes)
                    _okuyucu.SesSec(secilenSes);
            };

            // Text-to-Speech (TTS) butonları
            btnOku.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtOkunacakMetin.Text))
                {
                    MessageBox.Show("Lütfen okunacak bir metin girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _okuyucu.HizVeSeviyeAyarla(trkHiz.Value, trkSesSeviyesi.Value);
                _okuyucu.Oku(txtOkunacakMetin.Text);
            };

            btnDuraklat.Click += (s, e) => _okuyucu.DuraklatVeyaDevamEt();
            btnDurdur.Click += (s, e) => _okuyucu.Durdur();

            _okuyucu.DurumDegisti += durum => ArayuzGuncelle(() =>
            {
                lblDurum.Text = $"DURUM: {durum}";
                lblDurum.ForeColor = Color.DeepSkyBlue;
            });

            // Speech-to-Text (STT) butonları
            btnDinleBaslat.Click += (s, e) =>
            {
                _tanimaMotoru.DinlemeyiBaslat();
                if (_tanimaMotoru.DinliyorMu)
                {
                    btnDinleBaslat.Enabled = false;
                    btnDinleDurdur.Enabled = true;
                    lblDurum.Text = "DURUM: Mikrofon dinleniyor... Konuşabilirsiniz.";
                    lblDurum.ForeColor = Color.MediumSpringGreen;
                }
            };

            btnDinleDurdur.Click += (s, e) =>
            {
                _tanimaMotoru.DinlemeyiDurdur();
                btnDinleBaslat.Enabled = true;
                btnDinleDurdur.Enabled = false;
                lblDurum.Text = "DURUM: Mikrofon dinlemesi durduruldu.";
                lblDurum.ForeColor = Color.LightGray;
            };

            _tanimaMotoru.MetinTanindi += metin => ArayuzGuncelle(() =>
            {
                txtTaninanMetin.AppendText($"[{DateTime.Now:HH:mm:ss}] {metin}{Environment.NewLine}");
            });

            _tanimaMotoru.HataOlustu += hata => ArayuzGuncelle(() =>
            {
                btnDinleBaslat.Enabled = true;
                btnDinleDurdur.Enabled = false;
                lblDurum.Text = "DURUM: Ses tanıma başlatılamadı.";
                lblDurum.ForeColor = Color.Salmon;
                MessageBox.Show(hata, "Ses Tanıma Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });

            // Metni dosyaya kaydet
            btnMetniKaydet.Click += BtnMetniKaydet_Click;

            this.FormClosing += (s, e) =>
            {
                _tanimaMotoru.Dispose();
                _okuyucu.Dispose();
            };
        }

        private void ArayuzGuncelle(Action islem)
        {
            if (InvokeRequired) Invoke(islem);
            else islem();
        }

        private void BtnMetniKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaninanMetin.Text))
            {
                MessageBox.Show("Kaydedilecek tanınmış metin bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"SesKaydiMetni_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, txtTaninanMetin.Text);
                MessageBox.Show("Tanınan metin başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}