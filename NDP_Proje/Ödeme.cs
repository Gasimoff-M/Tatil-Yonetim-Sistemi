using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NDP_Proje
{
    public partial class Ödeme : Form
    {
        public Ödeme()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Odeme.txt";
            string yeniMetin = "Ödeme Yapan : " + txtYapan.Text + " , Miktar : " + txtMiktar.Text + " ";




            string YapanYolu1 = "OturanAdSoyad.txt";
            string Yapan = txtYapan.Text.Trim();

            string[] satirlar = File.ReadAllLines(YapanYolu1);
            bool varMi = satirlar.Any(ad => ad.Equals(Yapan, StringComparison.OrdinalIgnoreCase));

            if (varMi)
            {
                string BorcYolu = "Borclar.txt";
                string Borc = txtYapan.Text + "," + txtMiktar.Text;

                if (!string.IsNullOrWhiteSpace(Borc))
                {
                    File.AppendAllText(BorcYolu, Borc + Environment.NewLine);
                }

                if (File.Exists(dosyaYolu))
                {
                    // Dosya varsa, yazıyı sonuna ekle
                    if (!string.IsNullOrWhiteSpace(yeniMetin))
                    {
                        File.AppendAllText(dosyaYolu, yeniMetin + Environment.NewLine);
                        MessageBox.Show("Ödeme Başarıyla Eklenmiştir.");
                        txtYapan.Clear();
                        txtMiktar.Clear();

                    }
                }


            }
            else
            {
                MessageBox.Show("Kayıtlı Oturan Giriniz !");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Odeme.txt"; // Eklemek istediğin dosya adı

            string[] satirlar = File.ReadAllLines(dosyaYolu); // Tüm satırları oku (dizi olarak)

            listBox1.Items.Clear(); // Önceki verileri temizle

            foreach (string satir in satirlar)
            {
                listBox1.Items.Add(satir); // Her satırı listeye ekle
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string secilenSatir = listBox1.SelectedItem.ToString();
                listBox1.Items.Remove(secilenSatir); // ListBox'tan sil

                string dosyaYolu = "Odeme.txt"; // Eklemek istediğin dosya adı

                if (File.Exists(dosyaYolu))
                {
                    // Tüm satırları oku
                    List<string> satirlar = File.ReadAllLines(dosyaYolu).ToList();

                    // Seçilen satırı listeden sil (ilk eşleşeni)
                    if (satirlar.Contains(secilenSatir))
                    {
                        satirlar.Remove(secilenSatir);
                        File.WriteAllLines(dosyaYolu, satirlar); // Dosyayı güncelle
                    }
                }

                MessageBox.Show("Ödeme Başarı İle Silindi.");
            }
            else
            {
                MessageBox.Show("Lütfen Silmek İçin Bir Ödeme Seçin.");
            }
        }
        int seciliIndex = -1;
        private void button3_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Odeme.txt";
            string yeniMetin = "Ödeme Yapan : " + txtYapan.Text + " , Miktar : " + txtMiktar.Text + " ";

            if (listBox1.SelectedItem != null)
            {
                string secilenSatir = listBox1.SelectedItem.ToString();
                listBox1.Items.Remove(secilenSatir); 

                string dosyaYolu2 = "Odeme.txt"; 

                if (File.Exists(dosyaYolu))
                {
                    // Tüm satırları oku
                    List<string> satirlar2 = File.ReadAllLines(dosyaYolu2).ToList();

                    // Seçilen satırı listeden sil (ilk eşleşeni)
                    if (satirlar2.Contains(secilenSatir))
                    {
                        satirlar2.Remove(secilenSatir);
                        File.WriteAllLines(dosyaYolu, satirlar2); 
                    }
                }
            }


                string YapanYolu1 = "OturanAdSoyad.txt";
            string Yapan = txtYapan.Text.Trim();

            string[] satirlar = File.ReadAllLines(YapanYolu1);
            bool varMi = satirlar.Any(ad => ad.Equals(Yapan, StringComparison.OrdinalIgnoreCase));

            if (varMi)
            {
                string BorcYolu = "Borclar.txt";
                string Borc = txtYapan.Text + "," + txtMiktar.Text;

                if (!string.IsNullOrWhiteSpace(Borc))
                {
                    File.AppendAllText(BorcYolu, Borc + Environment.NewLine);
                }

                if (File.Exists(dosyaYolu))
                {
                    // Dosya varsa, yazıyı sonuna ekle
                    if (!string.IsNullOrWhiteSpace(yeniMetin))
                    {
                        File.AppendAllText(dosyaYolu, yeniMetin + Environment.NewLine);
                        MessageBox.Show("Ödeme Başarıyla Eklenmiştir.");
                        txtYapan.Clear();
                        txtMiktar.Clear();

                    }
                }


            }
            else
            {
                MessageBox.Show("Kayıtlı Oturan Giriniz !");
            }

        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                seciliIndex = listBox1.SelectedIndex;
                string secili = listBox1.Items[seciliIndex].ToString();

                // Ad ve soyadı ayır
                string[] parcalar = secili.Split(' ');
                if (parcalar.Length >= 2)
                {
                    txtYapan.Text = parcalar[3] + " " + parcalar[4];
                    txtMiktar.Text = parcalar[8];

                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}
