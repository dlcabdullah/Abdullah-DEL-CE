using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Net.Mail;

namespace solidmuhendislik
{
    public partial class sifre : Form
    {
        public sifre()
        {
            InitializeComponent();
            Random rastgele = new Random();
            int sayi = rastgele.Next(1000, 10000);
            güvenlik.Text = sayi.ToString();
 
        } 
        OleDbConnection musConn = new OleDbConnection
    ("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
        OleDbCommand musCmd = new OleDbCommand();

        int islemDurumu;
        public string id;
        private void KomutCalistir(string komut)
        {
            try
            {
                if (musConn.State == ConnectionState.Closed)
                    musConn.Open();
                musCmd.Connection = musConn;
                musCmd.CommandText = komut;
                islemDurumu = musCmd.ExecuteNonQuery();
            }
            catch (Exception msg)
            {
                MessageBox.Show(msg.Message, "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (musConn.State == ConnectionState.Open)
                    musConn.Close();
            }
        }

        private void girisbtn_Click(object sender, EventArgs e)
        {
            if (kulad.Text != "" & eposta.Text != "" & guvenlik.Text != "")
            {
                OleDbConnection baglanti;
                OleDbCommand cmr;
                OleDbDataReader dr;
                string ad = kulad.Text;
                baglanti = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                cmr = new OleDbCommand();
                baglanti.Open();
                cmr.Connection = baglanti;
                cmr.CommandText = "SELECT * FROM kullanici_giris where kullanici_ad='" + kulad.Text + "'AND e_posta='" + eposta.Text + "'";
                dr = cmr.ExecuteReader();
                if (dr.Read())
                {
                    
                    if (kulad.Text != "" & eposta.Text != "" & guvenlik.Text != "")
                    {

                        if (guvenlik.Text == güvenlik.Text)
                        {
                                                        string sayi2;
                            sayi2 = Convert.ToString(textBox1.Text);
                            OleDbConnection conn;
                            OleDbCommand komut = new OleDbCommand();
                            conn = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                            komut.Connection = conn;
                            komut.CommandText = "update kullanici_giris set sifre='" + textBox1.Text + "' where e_posta='" + eposta.Text + "'";
                            conn.Open();
                            komut.ExecuteNonQuery();
                            komut.Dispose();
                            conn.Close();
                            button1.Enabled = true;
                                    MessageBox.Show("\nŞifre Güncellendi.", "Bilgi",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                YöneticiGiris f3 = new YöneticiGiris();
                                f3.Show();
                                this.Close();
          
                        }
                        else
                            MessageBox.Show("\nGüvenlik kodu yanlış!", "Bilgi",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("\nBoş yer bırakmayınız!", "Bilgi",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }
                }
                else
                {
                    MessageBox.Show("\nKullanıcı  adı veya E_posta yanlış!", "Bilgi",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Boş alan bırakmayınız.");
            }
        }

        private void güvenlik_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        bool move;
        int mouse_x, mouse_y;
        private void sifre_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X;
            mouse_y = e.Y;
        }

        private void sifre_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void sifre_Load(object sender, EventArgs e)
        {

        }

        private void guvenlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void sifre_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mouse_x, MousePosition.Y - mouse_y);
            }
        }
    }
}
