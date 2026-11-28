using System.IO;
using OpenCvSharp;

namespace FaceRecognition
{
    // Haar Cascade modeli ile görüntüdeki yüzü bulan sınıf.
    public class FaceDetector
    {
        private CascadeClassifier cascade;

        // Model dosyasını yükler. Dosya yoksa veya bozuksa hata fırlatır.
        public FaceDetector(string modelPath)
        {
            if (!File.Exists(modelPath))
                throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı:\n" + modelPath);

            // Dosya içeriği bellekten okunur; böylece klasör yolunda Türkçe karakter olsa da sorun çıkmaz.
            string xml = File.ReadAllText(modelPath);
            FileStorage storage = new FileStorage(xml, FileStorage.Modes.Read | FileStorage.Modes.Memory);
            cascade = new CascadeClassifier();
            cascade.Read(storage.GetFirstTopLevelNode());
            storage.Dispose();

            if (cascade.Empty())
                throw new FileLoadException("Yüz algılama model dosyası okunamadı:\n" + modelPath);
        }

        // Görüntüdeki en büyük yüzü bulur. Yüz varsa true döner ve konumu faceRect'e yazılır.
        public bool DetectLargestFace(Mat image, out Rect faceRect)
        {
            faceRect = new Rect();

            Mat gray = ToGray(image);
            Rect[] faces = cascade.DetectMultiScale(gray, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
            gray.Dispose();

            if (faces.Length == 0)
                return false;

            faceRect = faces[0];
            for (int i = 1; i < faces.Length; i++)
            {
                if (faces[i].Width * faces[i].Height > faceRect.Width * faceRect.Height)
                    faceRect = faces[i];
            }
            return true;
        }

        // Renkli görüntüyü gri tonlamaya çevirir ve ışık farklarını azaltır.
        public static Mat ToGray(Mat image)
        {
            Mat gray = new Mat();
            Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);
            return gray;
        }
    }
}