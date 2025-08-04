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
    public partial class siparis : Form
    {
        OleDbConnection con;
        OleDbDataAdapter da;
        OleDbCommand cmd;
        OleDbDataReader dr;
        DataSet ds;
        public siparis()
        {
            InitializeComponent();
        }
        void griddoldur()
        {
            con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=solidveritabanı.accdb");
            da = new OleDbDataAdapter("SElect *from siparisler", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "siparisler");
            dataGridView1.DataSource = ds.Tables["siparisler"];
            con.Close();

        }

        private void siparis_Load(object sender, EventArgs e)
        {
            griddoldur();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "")
            {
                cmd = new OleDbCommand();
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "update siparisler set Durumu='" + "Teslim Edildi" + "' where sip_kodu=" + textBox1.Text + "";
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("İşlem Gerçekleşti");
                griddoldur();
            }
            else
            {
                MessageBox.Show("İşlem Yapmak İstediğiniz Ürünü Seçin", "Bilgi",
MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[15].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells[11].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells[16].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "")
            {
                if (MessageBox.Show("Ürün Silmek İstediğinize Eminmisiniz.", "Bilgi",
     MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
     == DialogResult.Yes)
                {
                    OleDbConnection bag = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=solidveritabanı.accdb");
                    OleDbCommand km = new OleDbCommand();
                    bag = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                    km = new OleDbCommand();
                    bag.Open();
                    km.Connection = bag;
                    km.CommandText = "SELECT * FROM siparisler where 'Teslim Edilmedi'='" + textBox2.Text + "'";
                    dr = km.ExecuteReader();
                    if (dr.Read())
                    {
                        cmd = new OleDbCommand();
                        cmd.Connection = con;
                        con.Open();
                        cmd.CommandText = "delete * from siparisler where sip_kodu=" + textBox1.Text + "";
                        cmd.ExecuteNonQuery();
                        con.Close();

                        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=solidveritabanı.accdb");
                        OleDbCommand komut = new OleDbCommand();
                        komut.Connection = baglanti;
                        komut.CommandText = "update urunler set adet=adet+'" + textBox4.Text + "' where urun_kodu='" + textBox3.Text + "'";
                        baglanti.Open();
                        komut.ExecuteNonQuery();
                        komut.Dispose();
                        baglanti.Close();
                        griddoldur();
                    }
                    else
                    {
                        cmd = new OleDbCommand();
                        cmd.Connection = con;
                        con.Open();
                        cmd.CommandText = "delete * from siparisler where sip_kodu=" + textBox1.Text + "";
                        cmd.ExecuteNonQuery();
                        con.Close();
                        griddoldur();

                    }
                }
            }
            else
            {
                MessageBox.Show("Silmek İstediğiniz Alanı Seçin.", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
