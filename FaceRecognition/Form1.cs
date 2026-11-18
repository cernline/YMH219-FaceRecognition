using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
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
    }
}
