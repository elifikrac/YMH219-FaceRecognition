using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private const string ModelFileName = "haarcascade_frontalface_default.xml";
        private const string DatasetFolderName = "dataset";

        private FaceDetector detector;        // model yüklenemezse null
        private FaceRecognizerModel model;
        private CameraService camera;

        public Form1()
        {
            InitializeComponent();
            camera = new CameraService();
            model = new FaceRecognizerModel();
            LoadModels();
            UpdateButtons();
        }

        // Yüz algılama modelini yükler ve örnek klasöründen tanıma modelini eğitir.
        private void LoadModels()
        {
            string modelPath = Path.Combine(Application.StartupPath, ModelFileName);
            string datasetPath = Path.Combine(Application.StartupPath, DatasetFolderName);

            try
            {
                detector = new FaceDetector(modelPath);
            }
            catch (Exception ex)
            {
                detector = null;
                lblModel.Text = "Model: Yüklenemedi";
                MessageBox.Show(ex.Message, "Model Dosyası Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                model.Train(datasetPath, detector);
                lblModel.Text = "Model: " + model.LabelCount + " etiket, " + model.SampleCount + " örnek";
            }
            catch (Exception ex)
            {
                lblModel.Text = "Model: Eğitilemedi (sadece yüz algılama)";
                MessageBox.Show("Tanıma modeli eğitilemedi, yalnızca yüz algılama yapılacak.\n\n" + ex.Message,
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            try
            {
                camera.Start();
                cameraTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kamera Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateButtons();
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            StopCamera();
        }

        private void StopCamera()
        {
            cameraTimer.Stop();
            camera.Stop();
            UpdateButtons();
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            StopCamera();

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                Mat image = FaceRecognizerModel.LoadImage(openFileDialog.FileName);
                if (image == null)
                {
                    MessageBox.Show("Seçilen dosya geçerli bir resim değil.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ProcessAndShow(image);
                image.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim açılamadı.\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kamera açıkken her Timer adımında yeni bir kare işlenir.
        private void cameraTimer_Tick(object sender, EventArgs e)
        {
            Mat frame = camera.ReadFrame();
            if (frame == null)
                return;

            ProcessAndShow(frame);
            frame.Dispose();
        }

        // Görüntüde yüz arar, dikdörtgenle işaretler, tahmini yapar ve ekranda gösterir.
        private void ProcessAndShow(Mat image)
        {
            Rect faceRect;
            if (detector != null && detector.DetectLargestFace(image, out faceRect))
            {
                lblFace.Text = "Yüz: Algılandı";
                Cv2.Rectangle(image, faceRect, new Scalar(0, 255, 0), 2);

                if (model.IsTrained)
                {
                    string name;
                    double distance;
                    model.Predict(image, faceRect, out name, out distance);

                    lblResult.Text = "Tahmin: " + name;
                    lblScore.Text = "Güven skoru (mesafe): " + distance.ToString("0.0");
                    Cv2.PutText(image, name + " (" + distance.ToString("0") + ")",
                        new OpenCvSharp.Point(faceRect.X, faceRect.Y - 10),
                        HersheyFonts.HersheySimplex, 0.8, new Scalar(0, 255, 0), 2);
                }
                else
                {
                    lblResult.Text = "Tahmin: (model eğitilmedi)";
                    lblScore.Text = "Güven skoru (mesafe): -";
                }
            }
            else
            {
                lblFace.Text = "Yüz: Bulunamadı";
                lblResult.Text = "Tahmin: -";
                lblScore.Text = "Güven skoru (mesafe): -";
            }

            ShowImage(image);
        }

        // OpenCV görüntüsünü (Mat) PictureBox'ta gösterilecek Bitmap'e çevirir.
        private void ShowImage(Mat image)
        {
            byte[] bytes = image.ToBytes(".bmp");
            MemoryStream stream = new MemoryStream(bytes);
            Bitmap bitmap = new Bitmap(stream);

            Image oldImage = picImage.Image;
            picImage.Image = bitmap;
            if (oldImage != null)
                oldImage.Dispose(); // eski kare bellekten silinir
        }

        private void UpdateButtons()
        {
            btnStartCamera.Enabled = !camera.IsRunning && detector != null;
            btnStopCamera.Enabled = camera.IsRunning;

            if (camera.IsRunning)
            {
                lblCameraStatus.Text = "Kamera: Açık";
                lblCameraStatus.ForeColor = Color.ForestGreen;
            }
            else
            {
                lblCameraStatus.Text = "Kamera: Kapalı";
                lblCameraStatus.ForeColor = Color.Firebrick;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
        }
    }
}