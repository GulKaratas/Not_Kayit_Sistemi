using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Not_Kayit_Sistemi
{
    public partial class FrmGiriş : Form
    {
        public FrmGiriş()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox3_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text == "1111")
            {
                // Öğretmen açılacak
                FrmOgretmenDetay frmOgretmenDetay = new FrmOgretmenDetay();
                frmOgretmenDetay.Show();
                this.Hide();
            }
            else
            {
                // Öğrenci açılacak
                FrmOgrenciDetay frmOgrenciDetay = new FrmOgrenciDetay();
                frmOgrenciDetay.numara = maskedTextBox1.Text;
                frmOgrenciDetay.Show();
                this.Hide();
            }
        }


        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text == "1111")
            {
                FrmOgretmenDetay frmOgretmenDetay = new FrmOgretmenDetay();
                frmOgretmenDetay.Show();
            }
        }
    }
}
