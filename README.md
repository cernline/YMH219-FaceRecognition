# YMH219-FaceRecognition

Windows Forms ile yapılmış, OpenCV kullanarak yüz algılama ve basit yüz tanıma yapan bir uygulama. Bilgisayardan seçilen bir resimde ya da kamera görüntüsünde yüzler bulunup dikdörtgenle işaretleniyor. Kişilerin örnek yüzleri eklendikten sonra bulunan yüzün kime ait olduğu tahmin ediliyor ve güven değeriyle birlikte gösteriliyor.

YMH219 Nesne Tabanlı Programlama dersi ödevi olarak hazırlandı.

## Kullanılan Teknolojiler

- C#
- .NET 8 (Windows Forms)
- Visual Studio 2022
- OpenCvSharp4.Windows (NuGet paketi, sürüm 4.13.0.20261107)
  - `CascadeClassifier` ile Haar cascade modeliyle yüz algılama
  - `LBPHFaceRecognizer` ile yüz tanıma
  - `VideoCapture` ile kamera görüntüsü alma
- OpenCvSharp4.Extensions (NuGet paketi, sürüm 4.13.0.20261107)
  - `BitmapConverter` ile OpenCV görüntüsünü PictureBox'ta gösterme
- `haarcascade_frontalface_default.xml` yüz algılama modeli (OpenCV ile birlikte dağıtılan model, `Modeller` klasöründe)

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/cernline/YMH219-FaceRecognition.git
   ```
2. `FaceRecognition.sln` dosyasını Visual Studio ile açın. OpenCvSharp paketleri ilk derlemede otomatik indirilir.
3. F5 ile çalıştırın.

Komut satırından çalıştırmak için (.NET 8 SDK gerekli):
```
cd YMH219-FaceRecognition
dotnet run --project FaceRecognition
```

Yüz algılama modeli derleme sırasında çıktı klasörüne kopyalanıyor, ayrıca bir şey yapmak gerekmiyor. Kamera için bilgisayarda bir kamera olması ve Windows Ayarlar > Gizlilik ve güvenlik > Kamera bölümünden masaüstü uygulamalarına izin verilmesi gerekiyor.

### Tanıma için örnek ekleme

1. **Örnek Ekle** butonuna basın.
2. Kişinin adını yazıp **Resim Seç** ile o kişinin yüzünün net göründüğü birkaç resmi seçin (5-6 resim yeterli).
3. Aynı işlemi en az bir kişi daha için yapın ve pencereyi kapatın.

Pencere kapanınca model örneklerle eğitiliyor. Örnekler programın çalıştığı klasördeki `ornekler` klasöründe, her kişi için ayrı bir alt klasörde tutuluyor.

## Özellikler

- Görüntü Seç ile bilgisayardan resim açılıyor, açılamayan dosyalar için uyarı veriliyor
- Bulunan her yüz dikdörtgenle işaretleniyor, algılanan yüz sayısı etikette gösteriliyor; aynı resimde birden fazla yüz işaretlenebiliyor
- Kamerayı Başlat ile kamera görüntüsü gösteriliyor ve yüzler canlı olarak işaretleniyor, Kamerayı Durdur ile kamera kapatılıyor
- Kamera açılamazsa ya da görüntü gelmezse, model dosyası bulunamaz ya da bozuksa kullanıcıya hata mesajı gösteriliyor
- Örnek Ekle penceresinde seçilen resimlerdeki yüzler kesilip kişinin adıyla kaydediliyor, kayıtlı kişiler ve örnek sayıları listeleniyor
- En az iki kişinin örneği varsa LBPH modeli eğitiliyor ve bulunan yüzlerin kime ait olduğu tahmin ediliyor
- Tahmin edilen kişi ve güven değeri hem görüntüde hem de Tanıma sonuçları listesinde gösteriliyor
- Güven değeri tanıma eşiğinden büyükse yüz kırmızı çerçeveyle Bilinmiyor olarak işaretleniyor; eşik kaydırma çubuğuyla ayarlanabiliyor
- Form kapanırken kamera durduruluyor, kullanılan nesneler serbest bırakılıyor

LBPH'nin verdiği güven değeri aslında bir uzaklık; değer ne kadar küçükse yüz kayıtlı örneklere o kadar çok benziyor.

Kullanılan sınıflar:

| Sınıf | Görevi |
|---|---|
| `Form1` | Görüntü seçme, kamera, örnek ekleme ve tanıma eşiği kontrolleri; bulunan yüzleri işaretleyip sonuçları gösteriyor |
| `YuzAlgilayici` | Haar cascade modelini yüklüyor, verilen görüntüdeki yüzlerin yerlerini buluyor |
| `YuzTanima` | `ornekler` klasöründeki her kişiyi bir etiket kabul edip LBPH modelini eğitiyor, yüzün kime ait olduğunu tahmin ediyor |
| `TahminSonucu` | Tahmin edilen kişi adı, güven değeri ve tanınıp tanınmadığı bilgisini tutuyor |
| `OrnekEkleForm` | Seçilen resimlerdeki yüzü kesip gri tonlu ve aynı boyutta örnek olarak kaydediyor |

## Ekran Görüntüleri

İki kişinin örnekleri eklendikten sonra, örneklerde olmayan bir fotoğrafta yüzün tanınması:

![Tanıma](screenshots/tanima.png)

Tanıma eşiği düşürüldüğünde eşiği geçemeyen yüzün Bilinmiyor olarak işaretlenmesi:

![Bilinmiyor](screenshots/bilinmiyor.png)

Örnek ekleme penceresi:

![Örnek ekleme](screenshots/ornek_ekle.png)

## Kapsam ve Gizlilik

Uygulama yalnızca ders kapsamında, izin alınmış gönüllü örneklerle ya da kişinin kendi fotoğraflarıyla kullanılmak için hazırlandı. Kimseyi izinsiz tanımak ya da izlemek için kullanılmamalı.

Yüz örnekleri kişisel veri olduğu için depoya eklenmiyor; `ornekler` klasörü `.gitignore` içinde. Örnekler yalnızca uygulamanın çalıştığı bilgisayarda kalıyor ve `ornekler` klasörü silinerek kaldırılabiliyor.

Ekran görüntüleri alınırken uygulamada gerçek kişilerin yüzleri yerine yapay zekâ ile üretilmiş temsili yüzler kullanıldı. Uygulama gerçek fotoğraflarla da aynı şekilde çalışıyor.

## Bilinen Sınırlamalar

- Haar cascade modeli önden çekilmiş yüzlerde iyi çalışıyor; yüz yana dönükse ya da çok karanlıksa algılanmayabiliyor. Bazen yüz olmayan bir bölge de yüz sanılabiliyor.
- LBPH tanıma ışığa ve yüz ifadesine duyarlı. Örneklerdekinden çok farklı ışıkta çekilmiş bir fotoğrafta güven değeri yükseliyor ve kişi Bilinmiyor görünebiliyor; bu durumda eşik artırılabilir ya da o ortamda çekilmiş örnek eklenebilir.
- Tanıma için en az iki kişinin örneği gerekiyor. Her kişi için az örnek olduğunda tanıma doğruluğu düşüyor.
- Görüntünün üzerine yazılan kişi adlarında Türkçe karakterler (ç, ğ, ı, ö, ş, ü) OpenCV yazı tipinde görünmüyor; Tanıma sonuçları listesinde doğru görünüyor.

## Geliştirici

Ceren Çam – 250541073
