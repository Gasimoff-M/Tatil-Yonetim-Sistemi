using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NDP_Proje
{
    public partial class Havuz : Form
    {
        public Havuz()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Havuz.txt";
            string yeniMetin = "Havuz Adı : " + txtAd.Text + " , Kapasitesi : " + txtKapasite.Text + " , Boyutu : " + txtBoyut.Text;

            if (File.Exists(dosyaYolu))
            {
                // Dosya varsa, yazıyı sonuna ekle
                if (!string.IsNullOrWhiteSpace(yeniMetin))
                {
                    File.AppendAllText(dosyaYolu, yeniMetin + Environment.NewLine);
                    MessageBox.Show("Havuz Başarıyla Eklenmiştir.");
                    txtAd.Clear();
                    txtKapasite.Clear();
                    txtBoyut.Clear();
                }
            }
            else
            {
                MessageBox.Show("Dosya bulunamadı. Lütfen 'Havuz.txt' dosyasını oluştur.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Havuz.txt"; // Eklemek istediğin dosya adı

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

                string dosyaYolu = "Havuz.txt"; // Eklemek istediğin dosya adı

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

                MessageBox.Show("Havuz Başarı İle Silindi.");
            }
            else
            {
                MessageBox.Show("Lütfen Silmek İçin Bir Havuz Seçin.");
            }
        }
        int seciliIndex = -1;
        private void button3_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Havuz.txt";
            string yeniMetin = "Havuz Adı : " + txtAd.Text + " , Kapasitesi : " + txtKapasite.Text + " , Boyutu : " + txtBoyut.Text;

            if (listBox1.SelectedItem != null)
            {
                string secilenSatir = listBox1.SelectedItem.ToString();
                listBox1.Items.Remove(secilenSatir); // ListBox'tan sil

                string dosyaYolu2 = "Havuz.txt"; // Eklemek istediğin dosya adı

                if (File.Exists(dosyaYolu2))
                {
                    // Tüm satırları oku
                    List<string> satirlar = File.ReadAllLines(dosyaYolu2).ToList();

                    
                    if (satirlar.Contains(secilenSatir))
                    {
                        satirlar.Remove(secilenSatir);
                        File.WriteAllLines(dosyaYolu2, satirlar); 
                    }
                }
            }

                if (File.Exists(dosyaYolu))
            {
                // Dosya varsa, yazıyı sonuna ekle
                if (!string.IsNullOrWhiteSpace(yeniMetin))
                {
                    File.AppendAllText(dosyaYolu, yeniMetin + Environment.NewLine);
                    MessageBox.Show("Havuz Başarıyla Düzenlenmiştir.");
                    txtAd.Clear();
                    txtKapasite.Clear();
                    txtBoyut.Clear();
                }
            }
            else
            {
                MessageBox.Show("Dosya bulunamadı. Lütfen 'Havuz.txt' dosyasını oluştur.");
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
                    txtAd.Text = parcalar[3];
                    txtKapasite.Text = parcalar[7];
                    txtBoyut.Text = parcalar[11];
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Mekan1 mkn = new Mekan1();
            mkn.Show();
            this.Hide();    
        }
    }
}
