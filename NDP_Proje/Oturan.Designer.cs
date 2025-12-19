namespace NDP_Proje
{
    partial class Oturan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Oturan));
            txtAd = new TextBox();
            txtDaireAd = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            listBox1 = new ListBox();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            txtTür = new ComboBox();
            button6 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Constantia", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtAd.Location = new Point(179, 203);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(198, 36);
            txtAd.TabIndex = 34;
            // 
            // txtDaireAd
            // 
            txtDaireAd.Font = new Font("Constantia", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtDaireAd.Location = new Point(179, 311);
            txtDaireAd.Name = "txtDaireAd";
            txtDaireAd.Size = new Size(198, 36);
            txtDaireAd.TabIndex = 33;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Constantia", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(54, 314);
            label4.Name = "label4";
            label4.Size = new Size(119, 28);
            label4.TabIndex = 31;
            label4.Text = "Daire Ad :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Constantia", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(6, 260);
            label3.Name = "label3";
            label3.Size = new Size(167, 28);
            label3.TabIndex = 30;
            label3.Text = "Oturan Türü  :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Constantia", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(16, 206);
            label2.Name = "label2";
            label2.Size = new Size(157, 28);
            label2.TabIndex = 29;
            label2.Text = "Ad ve Soyad  :";
            label2.Click += label2_Click;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Tahoma", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 22;
            listBox1.Location = new Point(401, 173);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(542, 246);
            listBox1.TabIndex = 28;
            listBox1.DoubleClick += listBox1_DoubleClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(221, 247, 253);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(-9, -6);
            panel1.Name = "panel1";
            panel1.Size = new Size(970, 156);
            panel1.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Constantia", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(155, 42);
            label1.Name = "label1";
            label1.Size = new Size(506, 73);
            label1.TabIndex = 9;
            label1.Text = "Oturan İşlemleri";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(753, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(178, 148);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 235, 160);
            button4.Font = new Font("Constantia", 13.8F, FontStyle.Bold);
            button4.ForeColor = Color.MidnightBlue;
            button4.Location = new Point(282, 367);
            button4.Margin = new Padding(4);
            button4.Name = "button4";
            button4.Size = new Size(95, 41);
            button4.TabIndex = 26;
            button4.Text = "Listele";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 235, 160);
            button3.Font = new Font("Constantia", 13.8F, FontStyle.Bold);
            button3.ForeColor = Color.MidnightBlue;
            button3.Location = new Point(522, 426);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(113, 41);
            button3.TabIndex = 25;
            button3.Text = "Düzenle";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 235, 160);
            button2.Font = new Font("Constantia", 13.8F, FontStyle.Bold);
            button2.ForeColor = Color.MidnightBlue;
            button2.Location = new Point(401, 426);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(113, 41);
            button2.TabIndex = 24;
            button2.Text = "Sil";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 235, 160);
            button1.Font = new Font("Constantia", 13.8F, FontStyle.Bold);
            button1.ForeColor = Color.MidnightBlue;
            button1.Location = new Point(179, 367);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(95, 41);
            button1.TabIndex = 23;
            button1.Text = "Ekle";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtTür
            // 
            txtTür.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtTür.FormattingEnabled = true;
            txtTür.Items.AddRange(new object[] { "Sakin", "Misafir" });
            txtTür.Location = new Point(179, 256);
            txtTür.Name = "txtTür";
            txtTür.Size = new Size(198, 36);
            txtTür.TabIndex = 35;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(255, 235, 160);
            button6.Font = new Font("Constantia", 13.8F, FontStyle.Bold);
            button6.ForeColor = Color.MidnightBlue;
            button6.Location = new Point(848, 426);
            button6.Margin = new Padding(4);
            button6.Name = "button6";
            button6.Size = new Size(95, 41);
            button6.TabIndex = 36;
            button6.Text = "Geri";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // Oturan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(955, 477);
            Controls.Add(button6);
            Controls.Add(txtTür);
            Controls.Add(txtAd);
            Controls.Add(txtDaireAd);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(listBox1);
            Controls.Add(panel1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Oturan";
            Text = "Oturan";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtDaireAd;
        private Label label4;
        private Label label3;
        private Label label2;
        private ListBox listBox1;
        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox2;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private ComboBox txtTür;
        private Button button6;
    }
}