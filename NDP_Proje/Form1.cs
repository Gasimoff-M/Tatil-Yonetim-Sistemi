using System.Net.Http.Headers;

namespace NDP_Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

    
        private void button1_Click(object sender, EventArgs e)
        {
            Mekan1 mk = new Mekan1();
            mk.Show();
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            HavuzFitness hf = new HavuzFitness();
            hf.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Oturan oturan = new Oturan();
            oturan.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Ödeme ödeme = new Ödeme();
            ödeme.Show();
            this.Hide();
        }
    }
}
