using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzAlgilayici? algilayici;

        public Form1()
        {
            InitializeComponent();
            AlgilayiciyiYukle();
        }

        private void AlgilayiciyiYukle()
        {
            string modelYolu = Path.Combine(Application.StartupPath, "Modeller", "haarcascade_frontalface_default.xml");
            algilayici = new YuzAlgilayici(modelYolu);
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

        // Bulunan her yüz dikdörtgenle işaretleniyor.
        private void YuzleriIsle(Mat goruntu)
        {
            Rect[] yuzler = algilayici!.YuzleriBul(goruntu);
            foreach (Rect yuz in yuzler)
            {
                Cv2.Rectangle(goruntu, yuz, Scalar.LimeGreen, 2);
            }
            lblYuzSayisi.Text = "Algılanan yüz: " + yuzler.Length;
        }
    }
}
