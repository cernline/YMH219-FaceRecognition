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
            pbGoruntu = new PictureBox();
            btnGoruntuSec = new Button();
            btnKameraBaslat = new Button();
            btnKameraDurdur = new Button();
            btnOrnekEkle = new Button();
            lblDurum = new Label();
            lblYuzSayisi = new Label();
            lblModel = new Label();
            lblSonuclar = new Label();
            lstSonuclar = new ListBox();
            lblEsik = new Label();
            trbEsik = new TrackBar();
            tmrKamera = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trbEsik).BeginInit();
            SuspendLayout();
            //
            // pbGoruntu
            //
            pbGoruntu.BorderStyle = BorderStyle.FixedSingle;
            pbGoruntu.Location = new Point(12, 12);
            pbGoruntu.Name = "pbGoruntu";
            pbGoruntu.Size = new Size(640, 480);
            pbGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            pbGoruntu.TabIndex = 0;
            pbGoruntu.TabStop = false;
            //
            // btnGoruntuSec
            //
            btnGoruntuSec.Location = new Point(668, 12);
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(230, 34);
            btnGoruntuSec.TabIndex = 1;
            btnGoruntuSec.Text = "Görüntü Seç";
            btnGoruntuSec.UseVisualStyleBackColor = true;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            //
            // btnKameraBaslat
            //
            btnKameraBaslat.Location = new Point(668, 54);
            btnKameraBaslat.Name = "btnKameraBaslat";
            btnKameraBaslat.Size = new Size(230, 34);
            btnKameraBaslat.TabIndex = 2;
            btnKameraBaslat.Text = "Kamerayı Başlat";
            btnKameraBaslat.UseVisualStyleBackColor = true;
            btnKameraBaslat.Click += btnKameraBaslat_Click;
            //
            // btnKameraDurdur
            //
            btnKameraDurdur.Location = new Point(668, 96);
            btnKameraDurdur.Name = "btnKameraDurdur";
            btnKameraDurdur.Size = new Size(230, 34);
            btnKameraDurdur.TabIndex = 3;
            btnKameraDurdur.Text = "Kamerayı Durdur";
            btnKameraDurdur.UseVisualStyleBackColor = true;
            btnKameraDurdur.Click += btnKameraDurdur_Click;
            //
            // btnOrnekEkle
            //
            btnOrnekEkle.Location = new Point(668, 138);
            btnOrnekEkle.Name = "btnOrnekEkle";
            btnOrnekEkle.Size = new Size(230, 34);
            btnOrnekEkle.TabIndex = 4;
            btnOrnekEkle.Text = "Örnek Ekle";
            btnOrnekEkle.UseVisualStyleBackColor = true;
            btnOrnekEkle.Click += btnOrnekEkle_Click;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(668, 190);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(97, 20);
            lblDurum.TabIndex = 5;
            lblDurum.Text = "Durum: Hazır";
            //
            // lblYuzSayisi
            //
            lblYuzSayisi.AutoSize = true;
            lblYuzSayisi.Location = new Point(668, 216);
            lblYuzSayisi.Name = "lblYuzSayisi";
            lblYuzSayisi.Size = new Size(124, 20);
            lblYuzSayisi.TabIndex = 6;
            lblYuzSayisi.Text = "Algılanan yüz: 0";
            //
            // lblModel
            //
            lblModel.Location = new Point(668, 242);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(230, 44);
            lblModel.TabIndex = 7;
            lblModel.Text = "Model: Eğitilmedi";
            //
            // lblSonuclar
            //
            lblSonuclar.AutoSize = true;
            lblSonuclar.Location = new Point(668, 294);
            lblSonuclar.Name = "lblSonuclar";
            lblSonuclar.Size = new Size(129, 20);
            lblSonuclar.TabIndex = 8;
            lblSonuclar.Text = "Tanıma sonuçları:";
            //
            // lstSonuclar
            //
            lstSonuclar.FormattingEnabled = true;
            lstSonuclar.Location = new Point(668, 318);
            lstSonuclar.Name = "lstSonuclar";
            lstSonuclar.Size = new Size(230, 104);
            lstSonuclar.TabIndex = 9;
            //
            // lblEsik
            //
            lblEsik.AutoSize = true;
            lblEsik.Location = new Point(668, 432);
            lblEsik.Name = "lblEsik";
            lblEsik.Size = new Size(124, 20);
            lblEsik.TabIndex = 10;
            lblEsik.Text = "Tanıma eşiği: 110";
            //
            // trbEsik
            //
            trbEsik.LargeChange = 10;
            trbEsik.Location = new Point(668, 454);
            trbEsik.Maximum = 200;
            trbEsik.Minimum = 20;
            trbEsik.Name = "trbEsik";
            trbEsik.Size = new Size(230, 56);
            trbEsik.TabIndex = 11;
            trbEsik.TickFrequency = 10;
            trbEsik.Value = 110;
            trbEsik.ValueChanged += trbEsik_ValueChanged;
            //
            // tmrKamera
            //
            tmrKamera.Interval = 33;
            tmrKamera.Tick += tmrKamera_Tick;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 506);
            Controls.Add(trbEsik);
            Controls.Add(lblEsik);
            Controls.Add(lstSonuclar);
            Controls.Add(lblSonuclar);
            Controls.Add(lblModel);
            Controls.Add(lblYuzSayisi);
            Controls.Add(lblDurum);
            Controls.Add(btnOrnekEkle);
            Controls.Add(btnKameraDurdur);
            Controls.Add(btnKameraBaslat);
            Controls.Add(btnGoruntuSec);
            Controls.Add(pbGoruntu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Yüz Algılama ve Tanıma";
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).EndInit();
            ((System.ComponentModel.ISupportInitialize)trbEsik).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbGoruntu;
        private Button btnGoruntuSec;
        private Button btnKameraBaslat;
        private Button btnKameraDurdur;
        private Button btnOrnekEkle;
        private Label lblDurum;
        private Label lblYuzSayisi;
        private Label lblModel;
        private Label lblSonuclar;
        private ListBox lstSonuclar;
        private Label lblEsik;
        private TrackBar trbEsik;
        private System.Windows.Forms.Timer tmrKamera;
    }
}
