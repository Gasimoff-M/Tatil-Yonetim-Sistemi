namespace NDP_Proje
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            flowLayoutPanel1 = new FlowLayoutPanel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(221, 247, 253);
            flowLayoutPanel1.Location = new Point(-5, -4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(783, 150);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 235, 160);
            button1.Font = new Font("Constantia", 16.2F, FontStyle.Bold);
            button1.ForeColor = Color.MidnightBlue;
            button1.Location = new Point(37, 187);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(330, 81);
            button1.TabIndex = 0;
            button1.Text = "Mekan İlşemleri";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 235, 160);
            button2.Font = new Font("Constantia", 16.2F, FontStyle.Bold);
            button2.ForeColor = Color.MidnightBlue;
            button2.Location = new Point(398, 187);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(330, 81);
            button2.TabIndex = 2;
            button2.Text = "Kişi ve Daire Bilgileri";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 235, 160);
            button3.Font = new Font("Constantia", 16.2F, FontStyle.Bold);
            button3.ForeColor = Color.MidnightBlue;
            button3.Location = new Point(398, 292);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(330, 81);
            button3.TabIndex = 3;
            button3.Text = "Ödeme İlşemleri";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 235, 160);
            button4.Font = new Font("Constantia", 16.2F, FontStyle.Bold);
            button4.ForeColor = Color.MidnightBlue;
            button4.Location = new Point(37, 292);
            button4.Margin = new Padding(4);
            button4.Name = "button4";
            button4.Size = new Size(330, 81);
            button4.TabIndex = 4;
            button4.Text = "Havuz Ve Fitness Kullanımı";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(581, -2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(178, 148);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(53, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(515, 148);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(765, 411);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(button1);
            Font = new Font("Constantia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
    }
}
