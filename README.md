# YMH219 - OpenCV ile Yüz Algılama ve Tanıma

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilen Windows Forms uygulaması. Kameradan veya seçilen resimden alınan görüntüde yüz bölgesi tespit edilir, dikdörtgenle işaretlenir ve yerel örnek klasörüyle eğitilen model ile kişinin etiketi ve güven skoru gösterilir.

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 10
- Windows Forms (PictureBox, Button, Label, Timer, OpenFileDialog)
- **OpenCvSharp4.Windows** (NuGet): OpenCV'nin C# sürümü
  - `CascadeClassifier` (Haar Cascade) ile yüz algılama
  - `LBPHFaceRecognizer` ile yüz tanıma
  - `VideoCapture` ile kamera görüntüsü
- Model dosyası: `haarcascade_frontalface_default.xml` (OpenCV deposundan)
- Visual Studio 2022

## Kurulum ve Çalıştırma
1. Depoyu indirin: `git clone https://github.com/elifikrac/YMH219-FaceRecognition.git`
2. `FaceRecognition.slnx` dosyasını Visual Studio ile açın (NuGet paketi otomatik geri yüklenir).
3. Örnek veri seti `FaceRecognition/dataset` klasöründe hazırdır (3 kişi × 10 fotoğraf). Yeni kişi eklemek için `dataset` içine kişi adıyla bir klasör açıp fotoğraflarını koymak yeterlidir (klasör adında Türkçe karakter ve boşluk kullanmayın).
4. **F5** ile çalıştırın. Uygulama açılışta örneklerle modeli eğitir.
5. **Kamerayı Başlat** veya **Görüntü Seç** ile deneyin.

## Temel Özellikler
- Kamera görüntüsü veya seçilen resim uygulama içinde gösterilir.
- Algılanan yüz yeşil dikdörtgenle işaretlenir.
- Yerel örneklerle eğitilen LBPH modeli ile tahmin edilen etiket ve güven skoru (mesafe) arayüzde ve görüntü üzerinde gösterilir.
- Mesafe 80'in üzerindeyse sonuç **Bilinmiyor** olarak gösterilir.
- **Kamerayı Başlat / Durdur** ve **Görüntü Seç** işlevleri vardır.
- Kamera, model dosyası veya örnek klasörü bulunamazsa kullanıcıya hata mesajı gösterilir.

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `FaceDetector` | Haar Cascade model dosyasını yükler, görüntüdeki en büyük yüzü bulur |
| `FaceRecognizerModel` | `dataset` klasöründeki örneklerle LBPH modelini eğitir, yüz için etiket ve mesafe tahmini yapar |
| `CameraService` | Kamerayı açar, kare okur ve kapatır |
| `Form1` | Arayüz, Timer ile kamera görüntüsünün işlenmesi, buton işlemleri |

## Ekran Görüntüleri
**Seçilen resimde tanıma (modelde olan kişi)**

![Tanıma](screenshots/resim.png)

**Modelde olmayan kişi: "Bilinmiyor"**

![Bilinmiyor](screenshots/bilinmiyor.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Her karede yalnızca en büyük yüz işaretlenir ve tanınır.
- LBPH modeli ışık ve açı değişimlerinden etkilenir; örnek sayısı arttıkça sonuç iyileşir.
- Etiket adları görüntü üzerine yazılırken Türkçe karakterler desteklenmez.
- Yeni örnek eklendiğinde modelin yeniden eğitilmesi için uygulama yeniden başlatılmalıdır.
- Gizlilik nedeniyle ekran görüntüleri veri setindeki test resimleriyle alınmıştır; kamera ile algılama da aynı yöntemle çalışır.

## Veri Seti Kaynağı
Örnek yüz fotoğrafları, Yale Üniversitesi tarafından gönüllü katılımcılarla oluşturulup araştırma/eğitim amaçlı yayımlanan **Yale Face Database**'den alınmıştır (subject01–03 → Kisi1–Kisi3). Eğitimde kullanılmayan test resimleri ayrı tutulmuştur.

## Kapsam ve Güvenlik Sınırı
Bu çalışma yalnızca ders kapsamında, yerel ve gönüllü örneklerle yapılmıştır. Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya uzaktan izleme amacıyla kullanılmamalıdır.

## Öğrenci Bilgileri
- **Ad Soyad:** Elif İkra Çakmak
- **Öğrenci No:** 250541010
