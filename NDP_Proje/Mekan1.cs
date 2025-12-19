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
    public partial class Mekan1 : Form
    {
        public Mekan1()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Daire dr = new Daire();
            dr.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Fitness ft = new Fitness();
            ft.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Havuz hvz = new Havuz();
            hvz.Show();
            this.Hide();
        }

        private void Mekan1_Load(object sender, EventArgs e)
        {

        }


        private void Mekan1_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            
            Form1 frm1 = Application.OpenForms["Form1"] as Form1;
            if (frm1 != null)
            {
               frm1.Show();
            }
        }
    }
}
