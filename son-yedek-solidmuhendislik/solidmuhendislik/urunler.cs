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

    public partial class urunler : Form
    {
        OleDbConnection baglanti;
        OleDbConnection con;
        OleDbDataAdapter da;
        OleDbCommand cmd;
        DataSet ds;
        OleDbDataReader dr;

        public urunler()
        {
            InitializeComponent();

        }
        void griddoldur()
        {
            con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=solidveritabanı.accdb");
            da = new OleDbDataAdapter("SElect *from urunler", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "urunler");
           dataGridView1.DataSource = ds.Tables["urunler"];
            con.Close();

        }


        private void urunler_Load(object sender, EventArgs e)
        {
            griddoldur();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "" & textBox2.Text.Trim() != "" &
textBox3.Text.Trim() != "" & comboBox1.Text.Trim() != "" & textBox4.Text.Trim() != "")
            {
                if (MessageBox.Show("Ürünü Güncellemek İstediğinizden Eminmisiniz.", "Bilgi",
MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
== DialogResult.Yes)
                {
                    cmd = new OleDbCommand();
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = "update urunler set MODEL='" + textBox1.Text + "',FİYAT='" + textBox2.Text + "',KATEGORİ='" + comboBox1.Text + "',adet='" + textBox3.Text + "' where id=" + textBox4.Text + "";
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Ürün Güncellendi.");
                    griddoldur();

                }

            }
            else
            {
                MessageBox.Show("Güncellemek istediğiniz ürünü seçin", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox4.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox1.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            comboBox1.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "" & textBox2.Text.Trim() != "" &
textBox3.Text.Trim() != "" & comboBox1.Text.Trim() != "")
            {
                Random rastgele = new Random();
                int sayi = rastgele.Next(120, 100000000);

                string ad = sayi.ToString();
                baglanti = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                cmd = new OleDbCommand();
                baglanti.Open();
                cmd.Connection = baglanti;
                cmd.CommandText = "SELECT * FROM urunler where urun_kodu='" + ad + "'";
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    this.Refresh ();
                }
                else
                {

                    baglanti = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                    cmd = new OleDbCommand();
                    baglanti.Open();
                    cmd.Connection = baglanti;
                    cmd.CommandText = "SELECT * FROM urunler where KATEGORİ='" + comboBox1.Text + "' AND MODEL='" + textBox1.Text + "'";
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {

                            MessageBox.Show("Ürün Bulunmaktadır.");

                    }
                    else
                    {
                        if (MessageBox.Show("Ürün Eklemek İstediğinize Eminmisiniz.", "Bilgi", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                        {

                            OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=solidveritabanı.accdb");
                            OleDbCommand komut = new OleDbCommand();
                            OleDbDataAdapter adtr = new OleDbDataAdapter();
                            DataSet ds = new DataSet();
                            komut.Connection = baglanti;
                            komut.CommandText = "INSERT INTO urunler(MODEL,FİYAT,KATEGORİ,adet,urun_kodu) Values ('" + textBox1.Text + "','" + textBox2.Text + "TL" + "','" + comboBox1.Text + "','" + textBox3.Text + "','" + ad + "')";
                            baglanti.Open();
                            komut.ExecuteNonQuery();
                            komut.Dispose();
                            ///////
                            baglanti.Close();
                            griddoldur();

                        }
                    }
                    baglanti.Close();

                }
                baglanti.Close();


   
            }             
            else
                {
                    MessageBox.Show("Alanları Kontrol Ediniz", "Bilgi",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            //  32734636
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "" & textBox2.Text.Trim() != "" &
textBox3.Text.Trim() != "" & comboBox1.Text.Trim() != "" & textBox4.Text.Trim() != "")
            {
                if (MessageBox.Show("Ürün Silmek İstediğinize Eminmisiniz.", "Bilgi",
     MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
     == DialogResult.Yes)
                {
                    cmd = new OleDbCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandText = "delete * from urunler where id=" + textBox4.Text + "";
                    cmd.ExecuteNonQuery();
                    con.Close();
                    textBox4.Clear();
                    griddoldur();


                }
            }
            else
            {
                MessageBox.Show("Silmek İstediğiniz Alanı Seçin.", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}