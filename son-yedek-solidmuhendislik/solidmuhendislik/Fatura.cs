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
    public partial class Fatura : Form
    {
        public Fatura()
        {
            InitializeComponent();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //Yazı fontumu ve çizgi çizmek için fırçamı ve kalem nesnemi oluşturdum
            Font myFont = new Font("Calibri", 28);
            SolidBrush sbrush = new SolidBrush(Color.Black);
            Pen myPen = new Pen(Color.Black);

            //logo için
            e.Graphics.DrawImage(Properties.Resources.resim, 90, 70);

            //Bu kısımda sipariş formu yazısını ve çizgileri yazdırıyorum
            e.Graphics.DrawLine(myPen, 90, 230, 770, 230);
            e.Graphics.DrawLine(myPen, 100, 270, 500, 270);
            e.Graphics.DrawLine(myPen, 100, 270, 100, 360);
            e.Graphics.DrawLine(myPen, 100, 360, 500, 360);
            e.Graphics.DrawLine(myPen, 500, 270, 500, 360);
            e.Graphics.DrawString("Fatura", myFont, sbrush, 500, 120);

            e.Graphics.DrawLine(myPen, 90, 492, 770, 492);
            myFont = new Font("Calibri", 12, FontStyle.Bold);
            e.Graphics.DrawString("Firma", myFont, sbrush, 100, 250);
            e.Graphics.DrawString(richTextBox1.Text, myFont, sbrush, 105, 280);//firma adı
            e.Graphics.DrawString(richTextBox2.Text, myFont, sbrush, 105, 295); //adres
            e.Graphics.DrawString(comboBox1.Text, myFont, sbrush, 105, 310);//il
            e.Graphics.DrawString("Tarih :", myFont, sbrush, 600, 280);
            e.Graphics.DrawString(comboBox4.Text + "/" + comboBox5.Text + "/" + comboBox6.Text, myFont, sbrush, 645, 280);

            myFont = new Font("Calibri", 12, FontStyle.Bold);
            e.Graphics.DrawString("Vergi Dairesi :", myFont, sbrush, 100, 450);
            e.Graphics.DrawString(textBox1.Text, myFont, sbrush, 200, 450);
            e.Graphics.DrawString("Vergi No :", myFont, sbrush, 350, 450);
            e.Graphics.DrawString(textBox2.Text, myFont, sbrush, 420, 450);
            e.Graphics.DrawString("İrsaliye No :", myFont, sbrush, 560, 450);
            e.Graphics.DrawString(textBox8.Text, myFont, sbrush, 650, 450);

            myFont = new Font("Calibri", 12, FontStyle.Bold);
            e.Graphics.DrawString("Model", myFont, sbrush, 260, 500);
            e.Graphics.DrawString("Adet", myFont, sbrush, 530, 500);
            e.Graphics.DrawString("Net Fiyatı", myFont, sbrush, 650, 500);

            e.Graphics.DrawLine(myPen, 630, 492, 630, 1000);
            e.Graphics.DrawLine(myPen, 500, 492, 500, 1000);
            e.Graphics.DrawLine(myPen, 770, 492, 770, 1000);
            e.Graphics.DrawLine(myPen, 90, 492, 90, 1000);
            // e.Graphics.DrawLine(myPen, 210, 492, 210, 1000);

            e.Graphics.DrawLine(myPen, 90, 520, 770, 520);
            e.Graphics.DrawLine(myPen, 90, 1000, 770, 1000);

            int y = 525;

            StringFormat myStringFormat = new StringFormat();
            myStringFormat.Alignment = StringAlignment.Far;

            decimal a = 0;
            decimal gTotal = 0;
            decimal kdv = 0;

            foreach (ListViewItem lvi in listView1.Items)
            {
                e.Graphics.DrawString(lvi.SubItems[1].Text, myFont, sbrush, 450, y, myStringFormat);
                //e.Graphics.DrawString(lvi.Text, myFont, sbrush, 220, y);
                //  e.Graphics.DrawString(lvi.SubItems[2].Text, myFont, sbrush, 550, y, myStringFormat);
                int bFiyat = Convert.ToInt32(lvi.SubItems[2].Text);
                decimal fiyat = Convert.ToDecimal(lvi.SubItems[3].Text) * Convert.ToDecimal(lvi.SubItems[2].Text);
                
                gTotal += fiyat;

                e.Graphics.DrawString(bFiyat.ToString(), myFont, sbrush, 560, y, myStringFormat);
                e.Graphics.DrawString(fiyat.ToString("c"), myFont, sbrush, 720, y, myStringFormat);
                kdv = (gTotal / 100) * 18;


                y += 20;

            }

            e.Graphics.DrawString(kdv.ToString("c"), myFont, sbrush, 760, 1010, myStringFormat);
            decimal top = kdv + gTotal;
            e.Graphics.DrawString(top.ToString("c"), myFont, sbrush, 760, 1025, myStringFormat);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text.Trim() != "" & richTextBox2.Text.Trim() != "" &
textBox1.Text.Trim() != "" & textBox2.Text.Trim() != "" & textBox5.Text.Trim() != "" & comboBox1.Text.Trim() != "" & comboBox2.Text.Trim() != "" & comboBox3.Text.Trim() != "" & textBox8.Text.Trim() != ""
& comboBox4.Text.Trim() != ""
& textBox7.Text.Trim() != ""
& comboBox5.Text.Trim() != ""
& comboBox6.Text.Trim() != "")
            {
                printPreviewDialog1.ShowDialog();
                int b = 0;
                b = Convert.ToInt32(textBox5.Text);
                double a = 0, kdv = 0, net = 0, fiyat = 0;
                a = Convert.ToDouble(textBox7.Text);
                fiyat = a * b;
                kdv = ((fiyat) * 18) / 100;
                net = fiyat + kdv;
                label1.Text = kdv.ToString();
                label2.Text = net.ToString();
            }
            else
            {
                MessageBox.Show("Alanları Kontrol Ediniz", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            fiyatlistesi liste = new fiyatlistesi();
            liste.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
        }

        private void Fatura_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'solidveritabanıDataSet.urunler' table. You can move, or remove it, as needed.
            this.urunlerTableAdapter.Fill(this.solidveritabanıDataSet.urunler);
            listView1.View = View.Details;
            listView1.GridLines = true;
            listView1.FullRowSelect = true;

            listView1.Columns.Add("Kategori", 100);
            listView1.Columns.Add("Model", 70);
            listView1.Columns.Add("Adet", 70);
            listView1.Columns.Add("Fiyatı", 70);
            listView1.Columns.Add("Ürün Kodu", 70);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text.Trim() != "" & richTextBox2.Text.Trim() != "" &
textBox1.Text.Trim() != "" & textBox2.Text.Trim() != "" & textBox5.Text.Trim() != "" & comboBox1.Text.Trim() != "" & comboBox2.Text.Trim() != "" & comboBox3.Text.Trim() != "" & textBox8.Text.Trim() != ""
& comboBox4.Text.Trim() != ""
& textBox7.Text.Trim() != ""
& comboBox5.Text.Trim() != ""
& comboBox6.Text.Trim() != "")
            {
                OleDbDataReader dr;
                OleDbConnection bag = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=solidveritabanı.accdb");
                OleDbCommand km = new OleDbCommand();
                bag = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=solidveritabanı.accdb");
                km = new OleDbCommand();
                bag.Open();
                km.Connection = bag;
                km.CommandText = "SELECT * FROM siparisler where vergi_no='" + textBox2.Text + "'";
                dr = km.ExecuteReader();
                if (dr.Read())
                {
                    int c = 0;
                    c = c + 1;
                    string[] row = { comboBox2.Text, comboBox3.Text, textBox5.Text, textBox7.Text };
                    var satir = new ListViewItem(row);
                    listView1.Items.Add(satir);

                }
                else
                {
                    MessageBox.Show("İlk Önce Sipariş Verin", "Bilgi",
MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                bag.Close();
            }
            else
            {
                MessageBox.Show("Alanları Kontrol Ediniz", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
