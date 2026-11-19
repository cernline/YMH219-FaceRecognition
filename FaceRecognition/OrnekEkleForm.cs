using OpenCvSharp;

namespace FaceRecognition
{
    // Seçilen resimlerdeki yüzü kesip kişinin adıyla örnek klasörüne kaydeden form.
    public partial class OrnekEkleForm : Form
    {
        private readonly YuzAlgilayici algilayici;
        private readonly string ornekKlasoru;

        public OrnekEkleForm(YuzAlgilayici algilayici, string ornekKlasoru)
        {
            InitializeComponent();
            this.algilayici = algilayici;
            this.ornekKlasoru = ornekKlasoru;
            OrnekleriListele();
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            string etiket = txtEtiket.Text.Trim();
            if (etiket == "")
            {
                MessageBox.Show("Önce kişinin adını yazın.", "Uyarı");
                return;
            }
            if (etiket.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show("Ad, dosya adında kullanılamayan karakterler içeriyor.", "Uyarı");
                return;
            }

            using OpenFileDialog dosyaSec = new OpenFileDialog();
            dosyaSec.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            dosyaSec.Multiselect = true;
            if (dosyaSec.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string klasor = Path.Combine(ornekKlasoru, etiket);
            Directory.CreateDirectory(klasor);
            int eklenen = 0;
            foreach (string dosya in dosyaSec.FileNames)
            {
                using Mat resim = Cv2.ImRead(dosya);
                if (resim.Empty())
                {
                    continue;
                }

                Rect[] yuzler = algilayici.YuzleriBul(resim);
                if (yuzler.Length == 0)
                {
                    continue;
                }

                // Resimde birden fazla yüz varsa en büyüğü alınıyor.
                Rect yuz = yuzler.OrderByDescending(r => r.Width * r.Height).First();
                using Mat hazir = YuzuHazirla(resim, yuz);
                Cv2.ImWrite(YeniDosyaYolu(klasor), hazir);
                eklenen++;
            }

            lblBilgi.Text = dosyaSec.FileNames.Length + " resimden " + eklenen + " yüz örneği eklendi.";
            OrnekleriListele();
        }

        // Yüz bölgesi kesilip gri tona çevriliyor ve tüm örnekler aynı boyuta getiriliyor.
        private static Mat YuzuHazirla(Mat goruntu, Rect yuz)
        {
            using Mat kesit = new Mat(goruntu, yuz);
            Mat sonuc = new Mat();
            Cv2.CvtColor(kesit, sonuc, ColorConversionCodes.BGR2GRAY);
            Cv2.Resize(sonuc, sonuc, new OpenCvSharp.Size(100, 100));
            Cv2.EqualizeHist(sonuc, sonuc);
            return sonuc;
        }

        // Klasördeki dosyaların üzerine yazılmaması için sıradaki boş numara bulunuyor.
        private static string YeniDosyaYolu(string klasor)
        {
            int numara = Directory.GetFiles(klasor, "*.png").Length + 1;
            string yol = Path.Combine(klasor, numara + ".png");
            while (File.Exists(yol))
            {
                numara++;
                yol = Path.Combine(klasor, numara + ".png");
            }
            return yol;
        }

        private void OrnekleriListele()
        {
            lstOrnekler.Items.Clear();
            if (!Directory.Exists(ornekKlasoru))
            {
                return;
            }

            foreach (string klasor in Directory.GetDirectories(ornekKlasoru))
            {
                int sayi = Directory.GetFiles(klasor, "*.png").Length;
                lstOrnekler.Items.Add(Path.GetFileName(klasor) + " - " + sayi + " örnek");
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
