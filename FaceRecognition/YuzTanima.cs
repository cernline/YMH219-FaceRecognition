using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    // Örnek klasöründeki yüzlerle LBPH modelini eğitip yeni yüzlerin kime ait olduğunu tahmin eden sınıf.
    public class YuzTanima : IDisposable
    {
        public const int YuzBoyutu = 100;

        private LBPHFaceRecognizer? model;
        private readonly List<string> etiketler = new List<string>();

        public string OrnekKlasoru { get; }

        // LBPH'nin verdiği değer bir uzaklık; bu eşiğin üstündeki tahminler kabul edilmiyor.
        public double Esik { get; set; } = 110;
        public bool Egitildi => model != null;
        public int EtiketSayisi => etiketler.Count;

        public YuzTanima(string ornekKlasoru)
        {
            OrnekKlasoru = ornekKlasoru;
        }

        // Her alt klasör bir kişi, içindeki resimler o kişinin yüz örnekleri.
        public void Egit()
        {
            model?.Dispose();
            model = null;
            etiketler.Clear();

            if (!Directory.Exists(OrnekKlasoru))
            {
                return;
            }

            List<Mat> resimler = new List<Mat>();
            List<int> numaralar = new List<int>();
            foreach (string klasor in Directory.GetDirectories(OrnekKlasoru))
            {
                string[] dosyalar = Directory.GetFiles(klasor, "*.png");
                if (dosyalar.Length == 0)
                {
                    continue;
                }

                etiketler.Add(Path.GetFileName(klasor));
                foreach (string dosya in dosyalar)
                {
                    Mat resim = Cv2.ImRead(dosya, ImreadModes.Grayscale);
                    if (resim.Empty())
                    {
                        resim.Dispose();
                        continue;
                    }
                    resimler.Add(resim);
                    numaralar.Add(etiketler.Count - 1);
                }
            }

            // Tanıma yapılabilmesi için en az iki kişinin örneği gerekiyor.
            if (etiketler.Count >= 2)
            {
                model = LBPHFaceRecognizer.Create();
                model.Train(resimler, numaralar);
            }

            foreach (Mat resim in resimler)
            {
                resim.Dispose();
            }
        }

        public TahminSonucu Tahmin(Mat goruntu, Rect yuz)
        {
            using Mat hazir = YuzuHazirla(goruntu, yuz);
            model!.Predict(hazir, out int numara, out double guven);
            if (guven > Esik)
            {
                return new TahminSonucu("Bilinmiyor", guven, false);
            }
            return new TahminSonucu(etiketler[numara], guven, true);
        }

        // Yüz bölgesi kesilip gri tona çevriliyor ve tüm örnekler aynı boyuta getiriliyor.
        public static Mat YuzuHazirla(Mat goruntu, Rect yuz)
        {
            using Mat kesit = new Mat(goruntu, yuz);
            Mat sonuc = new Mat();
            if (kesit.Channels() == 3)
            {
                Cv2.CvtColor(kesit, sonuc, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                kesit.CopyTo(sonuc);
            }
            Cv2.Resize(sonuc, sonuc, new OpenCvSharp.Size(YuzBoyutu, YuzBoyutu));
            Cv2.EqualizeHist(sonuc, sonuc);
            return sonuc;
        }

        public void Dispose()
        {
            model?.Dispose();
        }
    }

    public class TahminSonucu
    {
        public string Etiket { get; }
        public double Guven { get; }
        public bool Tanindi { get; }

        public TahminSonucu(string etiket, double guven, bool tanindi)
        {
            Etiket = etiket;
            Guven = guven;
            Tanindi = tanindi;
        }
    }
}
