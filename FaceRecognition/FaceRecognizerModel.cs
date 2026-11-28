using System;
using System.Collections;
using System.IO;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    // Örnek klasöründeki yüzlerle LBPH modelini eğiten ve yeni yüzü tahmin eden sınıf.
    // Klasör yapısı: dataset/KisiAdi/foto1.jpg, dataset/KisiAdi/foto2.jpg ...
    public class FaceRecognizerModel
    {
        public const int FaceSize = 100;          // eğitim ve tahminde kullanılan yüz boyutu
        public const double UnknownLimit = 80;    // bu mesafeden büyükse "Bilinmiyor" denir

        private LBPHFaceRecognizer recognizer;
        private ArrayList labelNames;   // etiket numarası = listedeki sıra
        private int sampleCount;
        private bool isTrained;

        public FaceRecognizerModel()
        {
            recognizer = LBPHFaceRecognizer.Create();
            labelNames = new ArrayList();
            sampleCount = 0;
            isTrained = false;
        }

        public bool IsTrained
        {
            get { return isTrained; }
        }

        public int LabelCount
        {
            get { return labelNames.Count; }
        }

        public int SampleCount
        {
            get { return sampleCount; }
        }

        // Klasördeki örnek resimlerden modeli eğitir. Klasör yoksa veya yüz bulunamazsa hata fırlatır.
        public void Train(string datasetPath, FaceDetector detector)
        {
            if (!Directory.Exists(datasetPath))
                throw new DirectoryNotFoundException("Örnek klasörü bulunamadı:\n" + datasetPath);

            ArrayList faces = new ArrayList();
            ArrayList labels = new ArrayList();
            labelNames.Clear();

            string[] personFolders = Directory.GetDirectories(datasetPath);
            for (int i = 0; i < personFolders.Length; i++)
            {
                string personName = Path.GetFileName(personFolders[i]);
                int label = labelNames.Count;
                bool hasSample = false;

                string[] files = Directory.GetFiles(personFolders[i]);
                for (int j = 0; j < files.Length; j++)
                {
                    Mat image = LoadImage(files[j]);
                    if (image == null)
                        continue; // resim olmayan dosya

                    Rect faceRect;
                    if (detector.DetectLargestFace(image, out faceRect))
                    {
                        faces.Add(PrepareFace(image, faceRect));
                        labels.Add(label);
                        hasSample = true;
                    }
                    image.Dispose();
                }

                if (hasSample)
                    labelNames.Add(personName);
            }

            if (faces.Count == 0)
                throw new Exception("Örnek klasöründeki resimlerde yüz bulunamadı.");

            // ArrayList içeriği dizilere aktarılır (Train metodu dizi bekler).
            Mat[] faceArray = new Mat[faces.Count];
            int[] labelArray = new int[labels.Count];
            for (int i = 0; i < faces.Count; i++)
            {
                faceArray[i] = (Mat)faces[i];
                labelArray[i] = (int)labels[i];
            }

            recognizer.Train(faceArray, labelArray);
            sampleCount = faces.Count;
            isTrained = true;
        }

        // Yüzün kime ait olduğunu tahmin eder. Mesafe ne kadar küçükse tahmin o kadar güvenilirdir.
        public void Predict(Mat image, Rect faceRect, out string name, out double distance)
        {
            Mat face = PrepareFace(image, faceRect);
            int label;
            recognizer.Predict(face, out label, out distance);
            face.Dispose();

            if (label < 0 || label >= labelNames.Count || distance > UnknownLimit)
                name = "Bilinmiyor";
            else
                name = (string)labelNames[label];
        }

        // Yüz bölgesini keser, gri yapar ve sabit boyuta getirir.
        private Mat PrepareFace(Mat image, Rect faceRect)
        {
            Mat gray = FaceDetector.ToGray(image);
            Mat cropped = new Mat(gray, faceRect);
            Mat resized = new Mat();
            Cv2.Resize(cropped, resized, new OpenCvSharp.Size(FaceSize, FaceSize));
            cropped.Dispose();
            gray.Dispose();
            return resized;
        }

        // Resim dosyasını okur. Okunamazsa null döner.
        public static Mat LoadImage(string filePath)
        {
            // Dosya önce byte dizisi olarak okunur; böylece Türkçe karakterli yollarda da çalışır.
            byte[] bytes = File.ReadAllBytes(filePath);
            Mat image = Cv2.ImDecode(bytes, ImreadModes.Color);
            if (image.Empty())
            {
                image.Dispose();
                return null;
            }
            return image;
        }
    }
}