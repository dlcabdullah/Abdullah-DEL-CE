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
    public partial class yeni_siparis : Form
    {
        OleDbConnection con;
        OleDbDataAdapter da;
        OleDbCommand cmd;
        OleDbDataReader dr;
        DataSet dc;
        public yeni_siparis()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {


            if (richTextBox1.Text.Trim() != "" & richTextBox2.Text.Trim() != "" &
textBox1.Text.Trim() != "" & textBox2.Text.Trim() != "" & textBox3.Text.Trim() != "" & textBox4.Text.Trim() != "" & textBox5.Text.Trim() != "" & comboBox1.Text.Trim() != "" & comboBox2.Text.Trim() != "" & comboBox3.Text.Trim() != "" & textBox8.Text.Trim() != ""
& comboBox4.Text.Trim() != ""
& comboBox5.Text.Trim() != ""
& comboBox6.Text.Trim() != "")
            {




                OleDbConnection bag = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=solidveritabanı.accdb");
                OleDbCommand km = new OleDbCommand();
                bag = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                km = new OleDbCommand();
                bag.Open();
                km.Connection = bag;
                km.CommandText = "SELECT * FROM urunler where urun_kodu='" + textBox7.Text + "'";
                dr = km.ExecuteReader();
                if (dr.Read())
                {
                    OleDbConnection co = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=solidveritabanı.accdb");
                    OleDbCommand ct = new OleDbCommand();
                    co = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                    ct = new OleDbCommand();
                    co.Open();
                    ct.Connection = co;
                    int f = 0;
                    ct.CommandText = "SELECT *  FROM urunler where  adet>" + f +" AND urun_kodu='" + textBox7.Text + "'";
                    dr = ct.ExecuteReader();
                    if (dr.Read())
                    {
                        int b;
                        b = Convert.ToInt32(textBox5.Text);//adet
                        double a, kdv, net, fiyat;
                        a = Convert.ToDouble(textBox6.Text);//fiyat
                        fiyat = a * b;
                        kdv = ((fiyat) * 18) / 100;
                        net = fiyat + kdv;
                        label1.Text = kdv.ToString();
                        label2.Text = net.ToString();
                        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=solidveritabanı.accdb");
                        OleDbCommand komut = new OleDbCommand();
                        OleDbDataAdapter adtr = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        komut.Connection = baglanti;
                        komut.CommandText = "INSERT INTO siparisler(Tarih,firma_adi,adres,il,vergi_dairesi,vergi_no,tel_no,fax_no,u_katagori,u_modeli,u_adeti,fiyat,kdv_fiyati,net_fiyat,Durumu,kod) Values ('" + comboBox4.Text + "/" + comboBox5.Text + "/" + comboBox6.Text + "','" + richTextBox1.Text + "','" + richTextBox2.Text + "','" + comboBox1.Text + "','" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + comboBox2.Text + "','" + comboBox3.Text + "','" + textBox5.Text + "','" + fiyat + "','" + label1.Text + "','" + label2.Text + "','" + "Teslim Edilmedi" + "','" + textBox7.Text + "')";
                        baglanti.Open();
                        komut.ExecuteNonQuery();
                        komut.Dispose();
                        baglanti.Close();

                        baglanti = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                        komut = new OleDbCommand();
                        baglanti.Open();
                        komut.Connection = baglanti;
                        komut.CommandText = "SELECT * FROM Musteriler where Firma_vergino='" + textBox2.Text + "'";
                        dr = komut.ExecuteReader();
                        if (dr.Read())
                        {


                        }
                        else
                        {
                            OleDbConnection conn;
                            OleDbCommand com = new OleDbCommand();
                            conn = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                            com.Connection = conn;
                            com.CommandText = "INSERT INTO Musteriler(Firma_Ad,Firma_Adres,Firma_Tel,Firma_Fax,Firma_vergino,Firma_vergidairesi,Firma_sehri) Values ('" + richTextBox1.Text + "','" + richTextBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox2.Text + "','" + textBox1.Text + "','" + comboBox1.Text + "')";
                            conn.Open();
                            com.ExecuteNonQuery();
                            com.Dispose();
                            conn.Close();
                            komut.Connection = baglanti;

                        }
                        baglanti.Close();

                        //////
                        komut.Connection = baglanti;
                        komut.CommandText = "update urunler set adet=adet-'" + textBox5.Text + "' where urun_kodu='" + textBox7.Text + "'";
                        baglanti.Open();
                        komut.ExecuteNonQuery();
                        komut.Dispose();
                        baglanti.Close();
                        /////
                        komut.Connection = baglanti;
                        komut.CommandText = "update Musteriler set Borc=Borc+'" + label2.Text + "' where Firma_vergino = '" + textBox2.Text + "'";
                        baglanti.Open();
                        komut.ExecuteNonQuery();
                        komut.Dispose();
                        baglanti.Close();
                        ds.Clear();
                        MessageBox.Show("Kayıt Tamamlandı!");

                    }
                    else
                    {
                        MessageBox.Show("Stokta Ürün Bulunmamakta", "Bilgi",
MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    co.Close();
                }
                else
                {
                    MessageBox.Show("Ürün Kodunu Fiyat Listesinden Kontrol Ediniz.");
                }
                bag.Close();

            }
            else
            {
                MessageBox.Show("Alanları Kontrol Ediniz", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void yeni_siparis_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'solidveritabanıDataSet1.urunler' table. You can move, or remove it, as needed.
            this.urunlerTableAdapter.Fill(this.solidveritabanıDataSet1.urunler);

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            fiyatlistesi liste = new fiyatlistesi();
            liste.Show();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
        }

        private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}