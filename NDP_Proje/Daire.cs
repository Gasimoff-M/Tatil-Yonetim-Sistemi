using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NDP_Proje
{
    public partial class Daire : Form
    {
        public Daire()
        {
            InitializeComponent();
        }

        StreamWriter sw;

        
        

        private void button1_Click(object sender, EventArgs e)
        {

            string dosyaYolu = "Daire.txt"; 
            string yeniMetin = "Daire Adı : " + txtAd.Text + " , Oda Sayı : " + txtOdaSayi.Text + " , Metrekare : " + txtMetrekare.Text;

            string dosyaYolu1 = "SadeceDaire.txt";
            string yeniMetin1 = txtAd.Text;

            if (!string.IsNullOrWhiteSpace(yeniMetin1))
            {
                File.AppendAllText(dosyaYolu1, yeniMetin1 + Environment.NewLine);
            }

            if (File.Exists(dosyaYolu))
            {
                // Dosya varsa, yazıyı sonuna ekle
                if (!string.IsNullOrWhiteSpace(yeniMetin))
                {
                    File.AppendAllText(dosyaYolu, yeniMetin + Environment.NewLine);
                    MessageBox.Show("Daire Başarıyla Eklenmiştir.");
                    txtAd.Clear();
                    txtOdaSayi.Clear();
                    txtMetrekare.Clear();
                }
            }
            else
            {
                MessageBox.Show("Dosya bulunamadı. Lütfen 'Daire.txt' dosyasını oluştur.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            string dosyaYolu = "Daire.txt"; // Eklemek istediğin dosya adı

            string[] satirlar = File.ReadAllLines(dosyaYolu); // Tüm satırları oku (dizi olarak)

            listBox1.Items.Clear(); // Önceki verileri temizle

            foreach (string satir in satirlar)
            {
                listBox1.Items.Add(satir); // Her satırı listeye ekle
            }
        }


        //Sil Butonu
        private void button2_Click(object sender, EventArgs e)
        {

            if (listBox1.SelectedItem != null)
            {
                string secilenSatir = listBox1.SelectedItem.ToString();
                listBox1.Items.Remove(secilenSatir); // ListBox'tan sil

                string dosyaYolu = "Daire.txt"; // Eklemek istediğin dosya adı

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

                MessageBox.Show("Daire Başarı İle silindi.");
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir satır seçin.");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (listBox1.SelectedItem != null)
            {
                string[] parcalar = listBox1.SelectedItem.ToString().Split(';');

                if (parcalar.Length == 3)
                {
                    txtAd.Text = parcalar[0];
                    txtOdaSayi.Text = parcalar[1];
                    txtMetrekare.Text = parcalar[2];
                }
            }
        }


        //Düzenle Butonu
        private void button3_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Daire.txt";
            string yeniMetin = "Daire Adı : " + txtAd.Text + " , Oda Sayı : " + txtOdaSayi.Text + " , Metrekare : " + txtMetrekare.Text;

            string dosyaYolu1 = "SadeceDaire.txt";
            string yeniMetin1 = txtAd.Text;

            if (listBox1.SelectedItem != null)
            {
                string secilenSatir = listBox1.SelectedItem.ToString();
                listBox1.Items.Remove(secilenSatir); // ListBox'tan sil

                string dosyaYolu2 = "Daire.txt"; // Eklemek istediğin dosya adı

                if (File.Exists(dosyaYolu2))
                {
                    // Tüm satırları oku
                    List<string> satirlar = File.ReadAllLines(dosyaYolu2).ToList();

                    // Seçilen satırı listeden sil (ilk eşleşeni)
                    if (satirlar.Contains(secilenSatir))
                    {
                        satirlar.Remove(secilenSatir);
                        File.WriteAllLines(dosyaYolu2, satirlar); // Dosyayı güncelle
                    }
                }

            }

            if (!string.IsNullOrWhiteSpace(yeniMetin1))
            {
                File.AppendAllText(dosyaYolu1, yeniMetin1 + Environment.NewLine);
            }

            if (File.Exists(dosyaYolu))
            {
                
                if (!string.IsNullOrWhiteSpace(yeniMetin))
                {
                    File.AppendAllText(dosyaYolu, yeniMetin + Environment.NewLine);
                    MessageBox.Show("Daire Başarıyla Düzenlenmiştir.");
                    txtAd.Clear();
                    txtOdaSayi.Clear();
                    txtMetrekare.Clear();
                }
            }
            else
            {
                MessageBox.Show("Dosya bulunamadı. Lütfen 'Daire.txt' dosyasını oluştur.");
            }
        }



        private void button6_Click(object sender, EventArgs e)
        {
            
            Mekan1 mkn = new Mekan1();
            mkn.Show();
            this.Close();
        }

        private void Daire_Load(object sender, EventArgs e)
        {

        }

        int seciliIndex = -1;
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
                    txtAd.Text = parcalar[3];
                    txtOdaSayi.Text = parcalar[8];
                    txtMetrekare.Text = parcalar[12];
                }
            }
        }
    }
}
