using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace solidmuhendislik
{
    public partial class Anafrm : Form
    {
        public Anafrm()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            yeni_siparis ye_sip = new yeni_siparis();
            ye_sip.TopLevel = false;
            panel.Controls.Add(ye_sip);
            ye_sip.Show();
            
        }

        private void Anafrm_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            urunler urun = new urunler();
            urun.TopLevel = false;
            panel.Controls.Add(urun);
            urun.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            siparis sip = new siparis();
            sip.TopLevel = false;
            panel.Controls.Add(sip);
            sip.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            musteri_bilgileri must = new musteri_bilgileri();
            must.TopLevel = false;
            panel.Controls.Add(must);
            must.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            teknik_servis teknik = new teknik_servis();
            teknik.TopLevel = false;
            panel.Controls.Add(teknik);
            teknik.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            Fatura fat = new Fatura();
            fat.TopLevel = false;
            panel.Controls.Add(fat);
            fat.Show();
        }
    }
}
