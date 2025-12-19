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
    public partial class Oturan : Form
    {
       
        public Oturan()
        {
            InitializeComponent();
            

        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Oturan.txt";
            string yeniMetin = "Adı ve Soyadı : " + txtAd.Text + " , Türü : " + txtTür.Text + " , Daire Adı : " + txtDaireAd.Text;

            string daireYolu1 = "SadeceDaire.txt";
            string daire = txtDaireAd.Text.Trim();

            

           

            string[] satirlar = File.ReadAllLines(daireYolu1);
            bool varMi = satirlar.Any(ad => ad.Equals(daire, StringComparison.OrdinalIgnoreCase));
            if (varMi)
            {
                string OturanYolu1 = "OturanAdSoyad.txt";
                string oturan = txtAd.Text;

                if (!string.IsNullOrWhiteSpace(oturan))
                {
                    File.AppendAllText(OturanYolu1, oturan + Environment.NewLine);
                }


                if (File.Exists(dosyaYolu))
                {
                    // Dosya varsa, yazıyı sonuna ekle  
                    if (!string.IsNullOrWhiteSpace(yeniMetin))
                    {
                        File.AppendAllText(dosyaYolu, yeniMetin + Environment.NewLine);
                        MessageBox.Show("Oturan Başarıyla Eklenmiştir.");
                        txtAd.Clear();
                        //txtTür.Clear();
                        txtDaireAd.Clear();

                    }
                }
            }
            else
            {
                MessageBox.Show("Kayıtlı Daire Değil");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Oturan.txt"; // Eklemek istediğin dosya adı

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

                string dosyaYolu = "Oturan.txt"; // Eklemek istediğin dosya adı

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

                MessageBox.Show("Oturan Başarı İle silindi.");
            }
            else
            {
                MessageBox.Show("Lütfen Silmek İçin Bir Oturan Seçin.");
            }
        }
        int seciliIndex = -1;
        private void button3_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "Oturan.txt";
            string yeniMetin = "Adı ve Soyadı : " + txtAd.Text + " , Türü : " + txtTür.Text + " , Daire Adı : " + txtDaireAd.Text;

            string daireYolu1 = "SadeceDaire.txt";
            string daire = txtDaireAd.Text.Trim();





            string[] satirlar = File.ReadAllLines(daireYolu1);
            bool varMi = satirlar.Any(ad => ad.Equals(daire, StringComparison.OrdinalIgnoreCase));
            if (varMi)
            {
                if (listBox1.SelectedItem != null)
                {
                    string secilenSatir = listBox1.SelectedItem.ToString();
                    listBox1.Items.Remove(secilenSatir); // ListBox'tan sil

                    string dosyaYolu2 = "Oturan.txt"; // Eklemek istediğin dosya adı

                    if (File.Exists(dosyaYolu2))
                    {
                        // Tüm satırları oku
                        List<string> satirlar2 = File.ReadAllLines(dosyaYolu2).ToList();

                        // Seçilen satırı listeden sil (ilk eşleşeni)
                        if (satirlar2.Contains(secilenSatir))
                        {
                            satirlar2.Remove(secilenSatir);
                            File.WriteAllLines(dosyaYolu2, satirlar2); // Dosyayı güncelle
                        }
                    }


                }

                string OturanYolu1 = "OturanAdSoyad.txt";
                string oturan = txtAd.Text;

                if (!string.IsNullOrWhiteSpace(oturan))
                {
                    File.AppendAllText(OturanYolu1, oturan + Environment.NewLine);
                }


                if (File.Exists(dosyaYolu))
                {
                    // Dosya varsa, yazıyı sonuna ekle  
                    if (!string.IsNullOrWhiteSpace(yeniMetin))
                    {
                        File.AppendAllText(dosyaYolu, yeniMetin + Environment.NewLine);
                        MessageBox.Show("Oturan Başarıyla Düzenlenmiştir.");
                        txtAd.Clear();
                        //txtTür.Clear();
                        txtDaireAd.Clear();

                    }
                }
            }
            else
            {
                MessageBox.Show("Kayıtlı Daire Değil");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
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
                    txtAd.Text = parcalar[4] + " " + parcalar[5];
                    txtTür.Text = parcalar[9];
                    txtDaireAd.Text = parcalar[14];
                }
            }
        }
    }
}
