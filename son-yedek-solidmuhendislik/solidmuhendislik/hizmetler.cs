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
    public partial class hizmetler : Form
    {
        OleDbConnection con;
        OleDbDataAdapter da;
        OleDbCommand cmd;
        OleDbDataReader dr;
        DataSet ds;
        public hizmetler()
        {
            InitializeComponent();
        }
        void griddoldur()
        {
            con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=solidveritabanı.accdb");
            da = new OleDbDataAdapter("SElect *from teknik_servis", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "teknik_servis");
            dataGridView1.DataSource = ds.Tables["teknik_servis"];
            con.Close();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "")
            {
                if (MessageBox.Show("İşlemi Silmek İstediğinize Eminmisiniz.", "Bilgi",
     MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
     == DialogResult.Yes)
                {
                    cmd = new OleDbCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandText = "delete * from teknik_servis where sip_kodu=" + textBox1.Text + "";
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Silmek İstediğiniz Alanı Seçin.", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "")
            {
                cmd = new OleDbCommand();
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "update teknik_servis set islem='" + "Yapıldı" + "' where sip_kodu=" + textBox1.Text + "";
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("İşlem Gerçekleşti");
                griddoldur();
            }
            else
            {
                MessageBox.Show("İşlem Yapmak İstediğiniz Alanı Seçin.", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
        }

        private void hizmetler_Load(object sender, EventArgs e)
        {
            griddoldur();
        }
        bool move;
        int mouse_x, mouse_y;
        private void hizmetler_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X;
            mouse_y = e.Y;
        }

        private void hizmetler_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void hizmetler_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mouse_x, MousePosition.Y - mouse_y);
            }
        }
    }
}
