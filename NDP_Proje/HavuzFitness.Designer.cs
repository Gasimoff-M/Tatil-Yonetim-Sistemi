namespace NDP_Proje
{
    partial class HavuzFitness
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HavuzFitness));
            txtAd = new TextBox();
            label3 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            cmbMekan = new ComboBox();
            button3 = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Constantia", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtAd.Location = new Point(328, 196);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(198, 36);
            txtAd.TabIndex = 52;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Constantia", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(163, 199);
            label3.Name = "label3";
            label3.Size = new Size(159, 28);
            label3.TabIndex = 51;
            label3.Text = "Ad Ve Soyad  :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Constantia", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(176, 250);
            label2.Name = "label2";
            label2.Size = new Size(146, 28);
            label2.TabIndex = 50;
            label2.Text = "Mekan Seç  :";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(221, 247, 253);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(-9, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(702, 156);
            panel1.TabIndex = 49;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Constantia", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(12, 5);
            label1.Name = "label1";
            label1.Size = new Size(506, 146);
            label1.TabIndex = 9;
            label1.Text = "Havuz Ve Fitness\r\n       İşlemleri";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(518, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(178, 148);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // cmbMekan
            // 
            cmbMekan.Font = new Font("Constantia", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbMekan.FormattingEnabled = true;
            cmbMekan.Items.AddRange(new object[] { "Fitness", "Havuz" });
            cmbMekan.Location = new Point(328, 247);
            cmbMekan.Name = "cmbMekan";
            cmbMekan.Size = new Size(198, 36);
            cmbMekan.TabIndex = 55;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 235, 160);
            button3.Font = new Font("Constantia", 13.8F, FontStyle.Bold);
            button3.ForeColor = Color.MidnightBlue;
            button3.Location = new Point(350, 327);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(325, 50);
            button3.TabIndex = 57;
            button3.Text = "Kullan";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 235, 160);
            button2.Font = new Font("Constantia", 13.8F, FontStyle.Bold);
            button2.ForeColor = Color.MidnightBlue;
            button2.Location = new Point(13, 327);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(325, 50);
            button2.TabIndex = 56;
            button2.Text = "Geri";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // HavuzFitness
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(688, 390);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(cmbMekan);
            Controls.Add(txtAd);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "HavuzFitness";
            Text = "HavuzFitness";
            Load += HavuzFitness_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtAd;
        private Label label3;
        private Label label2;
        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox2;
        private ComboBox cmbMekan;
        private Button button3;
        private Button button2;
    }
}