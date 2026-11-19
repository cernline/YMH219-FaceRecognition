namespace FaceRecognition
{
    partial class OrnekEkleForm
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
            lblEtiket = new Label();
            txtEtiket = new TextBox();
            btnResimSec = new Button();
            lblBilgi = new Label();
            lblOrnekler = new Label();
            lstOrnekler = new ListBox();
            btnKapat = new Button();
            SuspendLayout();
            //
            // lblEtiket
            //
            lblEtiket.AutoSize = true;
            lblEtiket.Location = new Point(12, 16);
            lblEtiket.Name = "lblEtiket";
            lblEtiket.Size = new Size(68, 20);
            lblEtiket.TabIndex = 0;
            lblEtiket.Text = "Kişi adı:";
            //
            // txtEtiket
            //
            txtEtiket.Location = new Point(90, 13);
            txtEtiket.Name = "txtEtiket";
            txtEtiket.Size = new Size(200, 27);
            txtEtiket.TabIndex = 1;
            //
            // btnResimSec
            //
            btnResimSec.Location = new Point(300, 10);
            btnResimSec.Name = "btnResimSec";
            btnResimSec.Size = new Size(108, 32);
            btnResimSec.TabIndex = 2;
            btnResimSec.Text = "Resim Seç";
            btnResimSec.UseVisualStyleBackColor = true;
            btnResimSec.Click += btnResimSec_Click;
            //
            // lblBilgi
            //
            lblBilgi.Location = new Point(12, 52);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(396, 40);
            lblBilgi.TabIndex = 3;
            lblBilgi.Text = "Kişinin adını yazıp yüzünün göründüğü resimleri seçin.";
            //
            // lblOrnekler
            //
            lblOrnekler.AutoSize = true;
            lblOrnekler.Location = new Point(12, 96);
            lblOrnekler.Name = "lblOrnekler";
            lblOrnekler.Size = new Size(126, 20);
            lblOrnekler.TabIndex = 4;
            lblOrnekler.Text = "Kayıtlı örnekler:";
            //
            // lstOrnekler
            //
            lstOrnekler.FormattingEnabled = true;
            lstOrnekler.Location = new Point(12, 120);
            lstOrnekler.Name = "lstOrnekler";
            lstOrnekler.Size = new Size(396, 144);
            lstOrnekler.TabIndex = 5;
            //
            // btnKapat
            //
            btnKapat.Location = new Point(300, 278);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(108, 34);
            btnKapat.TabIndex = 6;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            //
            // OrnekEkleForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 324);
            Controls.Add(btnKapat);
            Controls.Add(lstOrnekler);
            Controls.Add(lblOrnekler);
            Controls.Add(lblBilgi);
            Controls.Add(btnResimSec);
            Controls.Add(txtEtiket);
            Controls.Add(lblEtiket);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrnekEkleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Örnek Ekle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEtiket;
        private TextBox txtEtiket;
        private Button btnResimSec;
        private Label lblBilgi;
        private Label lblOrnekler;
        private ListBox lstOrnekler;
        private Button btnKapat;
    }
}
