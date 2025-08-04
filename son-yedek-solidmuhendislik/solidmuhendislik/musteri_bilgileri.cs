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
    public partial class musteri_bilgileri : Form
    {
        OleDbConnection con;
        OleDbConnection cor;
        OleDbDataAdapter da;
        OleDbCommand cmd;
        OleDbCommand cmd2;
        OleDbDataReader dr;
        DataSet ds;
        public musteri_bilgileri()
        {
            InitializeComponent();
        }
        void griddoldur()
        {
            con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=solidveritabanı.accdb");
            da = new OleDbDataAdapter("SElect *from Musteriler", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Musteriler");
            dataGridView1.DataSource = ds.Tables["Musteriler"];
            con.Close();

        }

        private void musteri_bilgileri_Load(object sender, EventArgs e)
        {
            griddoldur();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "" &
textBox3.Text.Trim() != "" & comboBox1.Text.Trim() != "" & textBox4.Text.Trim() != "" & richTextBox1.Text.Trim() != "" & richTextBox2.Text.Trim() != "")
            {
                if (textBox6.Text.Trim() != "")
                {


                    if (MessageBox.Show("İşlemi Yapmak İstediğinizden Eminmisiniz.", "Bilgi",
MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
== DialogResult.Yes)
                    {
                        con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                        cmd = new OleDbCommand();
                        con.Open();
                        cmd.Connection = con;
                        cmd.CommandText = "SELECT * FROM Musteriler where Firma_vergino='" + label1.Text + "' AND  Borc<=0";
                        dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            MessageBox.Show("Borç Bulunmamaktadır.");
                        }
                        else
                        {
                            cor = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                        cmd2 = new OleDbCommand();
                        double c;
                        c = Convert.ToDouble(textBox6.Text);
                        cor.Open();
                        cmd2.Connection = cor;
                        cmd2.CommandText = "SELECT * FROM Musteriler where Firma_vergino='" + label1.Text + "' AND  Borc>=" + c + "";
                        dr = cmd2.ExecuteReader();
                            if (dr.Read())
                            {

                                decimal a;
                                a = Convert.ToDecimal(textBox6.Text);
                                OleDbConnection conn;
                                OleDbCommand com = new OleDbCommand();
                                conn = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                                com.Connection = conn;
                                com.CommandText = "update Musteriler set Borc=Borc-'" + a + "' where Firma_vergino='" + label1.Text + "'";
                                conn.Open();
                                com.ExecuteNonQuery();
                                com.Dispose();
                                MessageBox.Show("İşleminiz Gerçekleşti.");
                                griddoldur();
                                conn.Close();
                                label1.Text = "0";
                                richTextBox1.Clear();
                                richTextBox2.Clear();
                                textBox1.Clear();
                                textBox3.Clear();
                                textBox4.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Miktar Bulunan Borçtan Yüksek.");
                            }
                            cor.Close();

                        }
                        con.Close();

                    }
                    
                }
                else
                {
                    MessageBox.Show("Silinecek Tutarı Girmediniz", "Bilgi",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Değişiklik Yapmak istediğiniz ürünü seçin", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            richTextBox1.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            richTextBox2.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            label1.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            textBox1.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            comboBox1.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "" &
textBox3.Text.Trim() != "" & comboBox1.Text.Trim() != "" & textBox4.Text.Trim() != "" & richTextBox1.Text.Trim() != "" & richTextBox2.Text.Trim() != "")
            {

                if (MessageBox.Show("Ürünü Güncellemek İstediğinizden Eminmisiniz.", "Bilgi",
MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
== DialogResult.Yes)
                {

                    con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=solidveritabanı.accdb");
                    cmd = new OleDbCommand();
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = "UPDATE Musteriler set Firma_ad='" + richTextBox1.Text + "',Firma_Adres='" + richTextBox2.Text + "',Firma_Tel='" + textBox3.Text + "',Firma_Fax='" + textBox4.Text + "',Firma_vergidairesi='" + textBox1.Text + "',Firma_sehri='" + comboBox1.Text + "' where Firma_vergino='" + label1.Text + "'";
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Ürün Güncellendi.");
                    label1.Text = "0";
                    richTextBox1.Clear();
                    richTextBox2.Clear();
                    textBox1.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    griddoldur();
                }
            }
            else
            {
                MessageBox.Show("Güncellemek istediğiniz ürünü seçin", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "" &
textBox3.Text.Trim() != "" & comboBox1.Text.Trim() != "" & textBox4.Text.Trim() != "" & richTextBox1.Text.Trim() != "" & richTextBox2.Text.Trim() != "")
            {
                if (MessageBox.Show("Ürün Silmek İstediğinize Eminmisiniz.", "Bilgi",
     MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
     == DialogResult.Yes)
                {
                    cmd = new OleDbCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandText = "delete * from Musteriler where  Firma_vergino='" + label1.Text + "'";
                    cmd.ExecuteNonQuery();
                    con.Close();
                    label1.Text = "0";
                    richTextBox1.Clear();
                    richTextBox2.Clear();
                    textBox1.Clear();
                    textBox3.Clear();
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

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
