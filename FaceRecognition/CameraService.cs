using System;
using OpenCvSharp;

namespace FaceRecognition
{
    // Bilgisayarın kamerasından kare (frame) almayı sağlayan sınıf.
    public class CameraService
    {
        private VideoCapture capture;

        public CameraService()
        {
            capture = null;
        }

        public bool IsRunning
        {
            get { return capture != null; }
        }

        // Varsayılan kamerayı açar. Kamera yoksa hata fırlatır.
        public void Start()
        {
            if (capture != null)
                return;

            VideoCapture camera = new VideoCapture(0);
            if (!camera.IsOpened())
            {
                camera.Dispose();
                throw new Exception("Kamera bulunamadı veya başka bir uygulama tarafından kullanılıyor.");
            }
            capture = camera;
        }

        // Kameradan bir kare okur. Okunamazsa null döner.
        public Mat ReadFrame()
        {
            if (capture == null)
                return null;

            Mat frame = new Mat();
            if (!capture.Read(frame) || frame.Empty())
            {
                frame.Dispose();
                return null;
            }
            return frame;
        }

        public void Stop()
        {
            if (capture == null)
                return;

            capture.Release();
            capture.Dispose();
            capture = null;
        }
    }
}