using OpenCvSharp;

namespace FaceRecognition
{
    // Haar cascade modeliyle görüntüdeki yüzlerin yerini bulan sınıf.
    public class YuzAlgilayici : IDisposable
    {
        private readonly CascadeClassifier siniflandirici;

        public YuzAlgilayici(string modelYolu)
        {
            siniflandirici = new CascadeClassifier(modelYolu);
        }

        public Rect[] YuzleriBul(Mat goruntu)
        {
            // Algılama gri tonlu ve ışığı dengelenmiş görüntüde daha iyi çalışıyor.
            using Mat gri = new Mat();
            Cv2.CvtColor(goruntu, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);

            // Büyük fotoğraflarda arka plandaki küçük alanlar yüz sanılmasın diye en küçük yüz boyutu resme göre seçiliyor.
            int enKucuk = Math.Max(60, Math.Min(gri.Width, gri.Height) / 10);
            return siniflandirici.DetectMultiScale(gri, 1.1, 7, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(enKucuk, enKucuk));
        }

        public void Dispose()
        {
            siniflandirici.Dispose();
        }
    }
}
