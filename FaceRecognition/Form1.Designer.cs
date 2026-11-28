namespace FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            cameraTimer = new System.Windows.Forms.Timer(components);
            openFileDialog = new System.Windows.Forms.OpenFileDialog();
            picImage = new System.Windows.Forms.PictureBox();
            btnStartCamera = new System.Windows.Forms.Button();
            btnStopCamera = new System.Windows.Forms.Button();
            btnSelectImage = new System.Windows.Forms.Button();
            lblCameraStatus = new System.Windows.Forms.Label();
            lblModel = new System.Windows.Forms.Label();
            lblFace = new System.Windows.Forms.Label();
            lblResult = new System.Windows.Forms.Label();
            lblScore = new System.Windows.Forms.Label();
            lblInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
            SuspendLayout();
            //
            // picImage
            //
            picImage.BackColor = System.Drawing.Color.Black;
            picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picImage.Location = new System.Drawing.Point(12, 12);
            picImage.Name = "picImage";
            picImage.Size = new System.Drawing.Size(640, 480);
            //
            // btnStartCamera
            //
            btnStartCamera.Location = new System.Drawing.Point(668, 12);
            btnStartCamera.Name = "btnStartCamera";
            btnStartCamera.Size = new System.Drawing.Size(260, 36);
            btnStartCamera.TabIndex = 1;
            btnStartCamera.Text = "Kamerayı Başlat";
            btnStartCamera.UseVisualStyleBackColor = true;
            btnStartCamera.Click += new System.EventHandler(btnStartCamera_Click);
            //
            // btnStopCamera
            //
            btnStopCamera.Location = new System.Drawing.Point(668, 54);
            btnStopCamera.Name = "btnStopCamera";
            btnStopCamera.Size = new System.Drawing.Size(260, 36);
            btnStopCamera.TabIndex = 2;
            btnStopCamera.Text = "Kamerayı Durdur";
            btnStopCamera.UseVisualStyleBackColor = true;
            btnStopCamera.Click += new System.EventHandler(btnStopCamera_Click);
            //
            // btnSelectImage
            //
            btnSelectImage.Location = new System.Drawing.Point(668, 96);
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new System.Drawing.Size(260, 36);
            btnSelectImage.TabIndex = 3;
            btnSelectImage.Text = "Görüntü Seç";
            btnSelectImage.UseVisualStyleBackColor = true;
            btnSelectImage.Click += new System.EventHandler(btnSelectImage_Click);
            //
            // lblCameraStatus
            //
            lblCameraStatus.AutoSize = true;
            lblCameraStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCameraStatus.Location = new System.Drawing.Point(668, 150);
            lblCameraStatus.Name = "lblCameraStatus";
            lblCameraStatus.Text = "Kamera: Kapalı";
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new System.Drawing.Point(668, 178);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model: -";
            //
            // lblFace
            //
            lblFace.AutoSize = true;
            lblFace.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblFace.Location = new System.Drawing.Point(668, 220);
            lblFace.Name = "lblFace";
            lblFace.Text = "Yüz: -";
            //
            // lblResult
            //
            lblResult.AutoSize = true;
            lblResult.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblResult.ForeColor = System.Drawing.Color.RoyalBlue;
            lblResult.Location = new System.Drawing.Point(668, 250);
            lblResult.Name = "lblResult";
            lblResult.Text = "Tahmin: -";
            //
            // lblScore
            //
            lblScore.AutoSize = true;
            lblScore.Location = new System.Drawing.Point(668, 290);
            lblScore.Name = "lblScore";
            lblScore.Text = "Güven skoru (mesafe): -";
            //
            // lblInfo
            //
            lblInfo.ForeColor = System.Drawing.Color.DimGray;
            lblInfo.Location = new System.Drawing.Point(668, 330);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new System.Drawing.Size(260, 150);
            lblInfo.Text = "Not: Güven skoru LBPH mesafesidir; değer ne kadar küçükse tahmin o kadar güvenilirdir. 80 üzerindeki değerlerde \"Bilinmiyor\" gösterilir.\n\nBu uygulama yalnızca gönüllü ve yerel örneklerle ders amaçlı kullanılmalıdır.";
            //
            // cameraTimer
            //
            cameraTimer.Interval = 33;
            cameraTimer.Tick += new System.EventHandler(cameraTimer_Tick);
            //
            // openFileDialog
            //
            openFileDialog.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Görüntü Seç";
            //
            // Form1
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(940, 504);
            Controls.Add(picImage);
            Controls.Add(btnStartCamera);
            Controls.Add(btnStopCamera);
            Controls.Add(btnSelectImage);
            Controls.Add(lblCameraStatus);
            Controls.Add(lblModel);
            Controls.Add(lblFace);
            Controls.Add(lblResult);
            Controls.Add(lblScore);
            Controls.Add(lblInfo);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - OpenCV ile Yüz Algılama ve Tanıma";
            FormClosing += new System.Windows.Forms.FormClosingEventHandler(Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picImage;
        private System.Windows.Forms.Button btnStartCamera;
        private System.Windows.Forms.Button btnStopCamera;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Label lblCameraStatus;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblFace;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Timer cameraTimer;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
    }
}