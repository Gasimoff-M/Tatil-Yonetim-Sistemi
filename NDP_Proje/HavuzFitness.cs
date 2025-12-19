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
    public partial class HavuzFitness : Form
    {
        public HavuzFitness()
        {
            InitializeComponent();
        }

        private void HavuzFitness_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string BorcYolu = "Borclar.txt";
            string arananAd = txtAd.Text.Trim();

            decimal toplamBorc = 0;

            //Borc
            foreach (var satir in File.ReadAllLines(BorcYolu))
            {
                // Satır boşsa atla
                if (string.IsNullOrWhiteSpace(satir))
                    continue;

                var parcalar = satir.Split(',');

                if (parcalar.Length != 2)
                    continue;

                string adSoyad = parcalar[0].Trim();
                if (decimal.TryParse(parcalar[1].Trim(), out decimal miktar))
                {
                    if (adSoyad.Equals(arananAd, StringComparison.OrdinalIgnoreCase))
                    {
                        toplamBorc += miktar;

                    }
                }
            }


            //Fitness Kullanımı
            string FitnessYolu = "FitnessKul.txt";
            string yeniMetin2 = "Kullanan : " + txtAd.Text + " , Mekan : " + cmbMekan.Text + " ,Kullandırıldı ";
            string yeniMetin3 = "Kullanan : " + txtAd.Text + " , Mekan : " + cmbMekan.Text + " ,Kullandırılmadı";

            //Havuz Kullanımı
            string HavuzYolu = "HavuzKul.txt";
            string yeniMetin = "Kullanan : " + txtAd.Text + " , Mekan : " + cmbMekan.Text + " ,Kullandırıldı ";
            string yeniMetin1 = "Kullanan : " + txtAd.Text + " , Mekan : " + cmbMekan.Text + " ,Kullandırılmadı";

            string MekanSec = cmbMekan.SelectedItem?.ToString();

            string dosyaYolu1 = "OturanAdSoyad.txt";
            string bilgi = txtAd.Text.Trim();

            string[] satirlar = File.ReadAllLines(dosyaYolu1);
            bool varMi = satirlar.Any(ad => ad.Equals(bilgi, StringComparison.OrdinalIgnoreCase));
            if (varMi)
            {

                if (MekanSec == "Havuz")
                {
                    if (File.Exists(HavuzYolu))
                    {

                        if (!string.IsNullOrWhiteSpace(yeniMetin))
                        {
                            if (toplamBorc < 5000)
                            {
                                File.AppendAllText(HavuzYolu, yeniMetin1 + Environment.NewLine);
                                MessageBox.Show("Kullandırılmadı . Borc Var !");
                                txtAd.Clear();

                            }
                            else
                            {
                                File.AppendAllText(HavuzYolu, yeniMetin + Environment.NewLine);
                                MessageBox.Show("Kullandırıldı");
                                txtAd.Clear();
                            }

                        }

                    }
                }

                if (MekanSec == "Fitness")
                {
                    if (File.Exists(FitnessYolu))
                    {

                        if (!string.IsNullOrWhiteSpace(yeniMetin))
                        {

                            if (toplamBorc < 5000)
                            {
                                File.AppendAllText(FitnessYolu, yeniMetin3 + Environment.NewLine);
                                MessageBox.Show("Kullandırılmadı . Borc Var !");
                                txtAd.Clear();

                            }
                            else
                            {
                                File.AppendAllText(FitnessYolu, yeniMetin2 + Environment.NewLine);
                                MessageBox.Show("Kullandırıldı");
                                txtAd.Clear();
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Kayıtlı Oturan Giriniz !");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}
