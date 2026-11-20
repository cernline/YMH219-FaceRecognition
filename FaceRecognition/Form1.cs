using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzAlgilayici? algilayici;
        private readonly YuzTanima tanima;
        private VideoCapture? kamera;
        private readonly Mat kare = new Mat();

        public Form1()
        {
            InitializeComponent();
            tanima = new YuzTanima(Path.Combine(Application.StartupPath, "ornekler"));
            KameraDurumu(false);
            AlgilayiciyiYukle();
            ModeliEgit();
        }

        private void AlgilayiciyiYukle()
        {
            string modelYolu = Path.Combine(Application.StartupPath, "Modeller", "haarcascade_frontalface_default.xml");
            try
            {
                algilayici = new YuzAlgilayici(modelYolu);
            }
            catch (FileNotFoundException)
            {
                ModelHatasi("Yüz algılama model dosyası bulunamadı:\n" + modelYolu);
            }
            catch (InvalidDataException)
            {
                ModelHatasi("Yüz algılama model dosyası okunamadı. Dosyanın bozuk olmadığından emin olun.");
            }
        }

        // Model yüklenemezse yüz algılama gerektiren butonlar kapatılıyor.
        private void ModelHatasi(string mesaj)
        {
            MessageBox.Show(mesaj, "Model Hatası");
            btnGoruntuSec.Enabled = false;
            btnKameraBaslat.Enabled = false;
            btnOrnekEkle.Enabled = false;
            lblDurum.Text = "Durum: Model yüklenemedi";
            lblDurum.ForeColor = Color.Red;
        }

        // ---- Görüntü seçme ----

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dosyaSec = new OpenFileDialog();
            dosyaSec.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            if (dosyaSec.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            using Mat resim = Cv2.ImRead(dosyaSec.FileName);
            if (resim.Empty())
            {
                MessageBox.Show("Seçilen dosya resim olarak açılamadı.", "Hata");
                return;
            }

            YuzleriIsle(resim);
            GoruntuyuGoster(resim);
            lblDurum.Text = "Durum: " + Path.GetFileName(dosyaSec.FileName);
        }

        // PictureBox'taki eski resim bırakılıp yenisi gösteriliyor.
        private void GoruntuyuGoster(Mat goruntu)
        {
            Image? eski = pbGoruntu.Image;
            pbGoruntu.Image = goruntu.ToBitmap();
            eski?.Dispose();
        }

        // Bulunan her yüz dikdörtgenle işaretleniyor, model eğitildiyse tahmin edilen kişi yazılıyor.
        private void YuzleriIsle(Mat goruntu)
        {
            if (algilayici == null)
            {
                return;
            }

            Rect[] yuzler = algilayici.YuzleriBul(goruntu);
            lstSonuclar.Items.Clear();
            // Büyük resimler küçültülerek gösterildiği için çizgi ve yazı kalınlığı resmin boyutuna göre seçiliyor.
            int kalinlik = Math.Max(2, goruntu.Width / 300);
            double yaziBoyutu = Math.Max(0.7, goruntu.Width / 600.0);
            foreach (Rect yuz in yuzler)
            {
                Scalar renk = Scalar.LimeGreen;
                string yazi = "";
                if (tanima.Egitildi)
                {
                    TahminSonucu sonuc = tanima.Tahmin(goruntu, yuz);
                    yazi = sonuc.Etiket + " " + sonuc.Guven.ToString("F0");
                    lstSonuclar.Items.Add(sonuc.Etiket + "  (güven değeri: " + sonuc.Guven.ToString("F1") + ")");
                    if (!sonuc.Tanindi)
                    {
                        renk = Scalar.Red;
                    }
                }

                Cv2.Rectangle(goruntu, yuz, renk, kalinlik);
                if (yazi != "")
                {
                    OpenCvSharp.Point konum = new OpenCvSharp.Point(yuz.X, Math.Max(yuz.Y - 10, 30));
                    Cv2.PutText(goruntu, yazi, konum, HersheyFonts.HersheySimplex, yaziBoyutu, renk, kalinlik);
                }
            }
            lblYuzSayisi.Text = "Algılanan yüz: " + yuzler.Length;
        }

        // ---- Kamera ----

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            kamera = new VideoCapture(0);
            if (!kamera.IsOpened())
            {
                kamera.Dispose();
                kamera = null;
                MessageBox.Show("Kamera açılamadı. Kameranın takılı olduğundan ve başka bir uygulama tarafından kullanılmadığından emin olun.", "Kamera Hatası");
                return;
            }

            tmrKamera.Start();
            KameraDurumu(true);
        }

        private void tmrKamera_Tick(object sender, EventArgs e)
        {
            if (kamera == null)
            {
                return;
            }

            // Kamera çıkarılırsa ya da görüntü gelmezse kamera durduruluyor.
            if (!kamera.Read(kare) || kare.Empty())
            {
                KamerayiDurdur();
                MessageBox.Show("Kameradan görüntü alınamadı, kamera durduruldu.", "Kamera Hatası");
                return;
            }

            YuzleriIsle(kare);
            GoruntuyuGoster(kare);
        }

        private void btnKameraDurdur_Click(object sender, EventArgs e)
        {
            KamerayiDurdur();
        }

        private void KamerayiDurdur()
        {
            tmrKamera.Stop();
            kamera?.Release();
            kamera?.Dispose();
            kamera = null;
            KameraDurumu(false);
        }

        // Kamera açıkken resim seçme kapatılıyor, durum etiketi güncelleniyor.
        private void KameraDurumu(bool acik)
        {
            btnKameraBaslat.Enabled = !acik;
            btnKameraDurdur.Enabled = acik;
            btnGoruntuSec.Enabled = !acik;
            btnOrnekEkle.Enabled = !acik;
            lblDurum.Text = acik ? "Durum: Kamera açık" : "Durum: Kamera kapalı";
            lblDurum.ForeColor = acik ? Color.Green : SystemColors.ControlText;
        }

        // ---- Örnekler ve tanıma ----

        private void btnOrnekEkle_Click(object sender, EventArgs e)
        {
            using OrnekEkleForm form = new OrnekEkleForm(algilayici!, tanima.OrnekKlasoru);
            form.ShowDialog(this);
            ModeliEgit();
        }

        private void ModeliEgit()
        {
            try
            {
                tanima.Egit();
            }
            catch (OpenCVException ex)
            {
                MessageBox.Show("Örneklerle model eğitilemedi: " + ex.Message, "Tanıma Hatası");
            }

            lblModel.Text = tanima.Egitildi
                ? "Model: " + tanima.EtiketSayisi + " kişiyle eğitildi"
                : "Model: Tanıma için en az iki kişinin örneği gerekiyor";
        }

        private void trbEsik_ValueChanged(object sender, EventArgs e)
        {
            tanima.Esik = trbEsik.Value;
            lblEsik.Text = "Tanıma eşiği: " + trbEsik.Value;
        }

        // Kamera, model ve görüntü kaynakları form kapanırken serbest bırakılıyor.
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            KamerayiDurdur();
            algilayici?.Dispose();
            tanima.Dispose();
            kare.Dispose();
        }
    }
}
