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

namespace solidmuhendislik
{
    public partial class YöneticiGiris : Form
    {
        public YöneticiGiris()
        {
            InitializeComponent();
        }

        private void yoneticigiris_Load(object sender, EventArgs e)
        {

        }
        OleDbConnection baglanti;
        OleDbCommand cmd;
        OleDbDataReader dr;



        private void girisbtn_Click(object sender, EventArgs e)
        {
            string ad = kulltxtb.Text;
            string sifre = sifretxtb.Text;
            baglanti = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
            cmd = new OleDbCommand();

            baglanti.Open();
            cmd.Connection = baglanti;
            cmd.CommandText = "SELECT * FROM kullanici_giris where kullanici_ad='" + kulltxtb.Text + "' AND sifre='" + sifretxtb.Text + "'";
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {

                Anafrm f2 = new Anafrm();
                f2.Show();
                this.Visible = false;
                


            }
            else
            {
                MessageBox.Show("Kullanıcı adı ya da şifre yanlış");
            }
            baglanti.Close();
        }

        private void sifredegis_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            sifre f3 = new sifre();
            f3.Show();
            this.Visible = false;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        bool move;
        int mouse_x, mouse_y;
        private void yoneticigiris_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X;
            mouse_y = e.Y;
        }

        private void yoneticigiris_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void yoneticigiris_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mouse_x, MousePosition.Y - mouse_y);
            }
        }
    }
}
