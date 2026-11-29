using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace SpeechApp
{
    public class MetinOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer _sentezleyici;

        public event Action<string>? DurumDegisti;

        public MetinOkuyucu()
        {
            _sentezleyici = new SpeechSynthesizer();
            _sentezleyici.SetOutputToDefaultAudioDevice();
            _sentezleyici.SpeakStarted += (s, e) => DurumDegisti?.Invoke("Metin sesli okunuyor...");
            _sentezleyici.SpeakCompleted += (s, e) => DurumDegisti?.Invoke("Okuma tamamlandı.");
        }

        public List<string> YukluSesleriGetir()
        {
            return _sentezleyici.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }

        public void SesSec(string sesAdi)
        {
            if (!string.IsNullOrWhiteSpace(sesAdi))
                _sentezleyici.SelectVoice(sesAdi);
        }

        public void HizVeSeviyeAyarla(int hiz, int seviye)
        {
            _sentezleyici.Rate = Math.Clamp(hiz, -10, 10);
            _sentezleyici.Volume = Math.Clamp(seviye, 0, 100);
        }

        public void Oku(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return;
            _sentezleyici.SpeakAsyncCancelAll();
            _sentezleyici.SpeakAsync(metin);
        }

        public void DuraklatVeyaDevamEt()
        {
            if (_sentezleyici.State == SynthesizerState.Speaking)
            {
                _sentezleyici.Pause();
                DurumDegisti?.Invoke("Okuma duraklatıldı.");
            }
            else if (_sentezleyici.State == SynthesizerState.Paused)
            {
                _sentezleyici.Resume();
                DurumDegisti?.Invoke("Okumaya devam ediliyor...");
            }
        }

        public void Durdur()
        {
            _sentezleyici.SpeakAsyncCancelAll();
            DurumDegisti?.Invoke("Okuma durduruldu.");
        }

        public void Dispose()
        {
            _sentezleyici.Dispose();
        }
    }

    public class SesTanimaMotoru : IDisposable
    {
        private SpeechRecognitionEngine? _tanimaMotoru;
        public bool DinliyorMu { get; private set; }

        public event Action<string>? MetinTanindi;
        public event Action<string>? HataOlustu;

        public void DinlemeyiBaslat()
        {
            if (DinliyorMu) return;

            try
            {
                var yukluDiller = SpeechRecognitionEngine.InstalledRecognizers();
                if (yukluDiller.Count == 0)
                {
                    HataOlustu?.Invoke("Sistemde yüklü Windows Konuşma Tanıma dili bulunamadı. (Denetim Masası > Konuşma Tanıma ayarlarını kontrol edin)");
                    return;
                }

                // Türkçe varsa Türkçe, yoksa sistemdeki ilk uygun tanıyıcıyı seç
                RecognizerInfo secilenDil = yukluDiller.FirstOrDefault(r => r.Culture.Name.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                                          ?? yukluDiller[0];

                _tanimaMotoru = new SpeechRecognitionEngine(secilenDil);
                _tanimaMotoru.LoadGrammar(new DictationGrammar());
                _tanimaMotoru.SetInputToDefaultAudioDevice();

                _tanimaMotoru.SpeechRecognized += (s, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(e.Result?.Text))
                        MetinTanindi?.Invoke(e.Result.Text);
                };

                _tanimaMotoru.RecognizeAsync(RecognizeMode.Multiple);
                DinliyorMu = true;
            }
            catch (Exception ex)
            {
                DinliyorMu = false;
                HataOlustu?.Invoke($"Mikrofon veya ses tanıma başlatılamadı:\n{ex.Message}");
            }
        }

        public void DinlemeyiDurdur()
        {
            if (!DinliyorMu || _tanimaMotoru == null) return;

            _tanimaMotoru.RecognizeAsyncStop();
            _tanimaMotoru.Dispose();
            _tanimaMotoru = null;
            DinliyorMu = false;
        }

        public void Dispose()
        {
            DinlemeyiDurdur();
        }
    }
}