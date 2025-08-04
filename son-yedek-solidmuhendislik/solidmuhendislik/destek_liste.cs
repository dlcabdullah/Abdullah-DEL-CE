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
    public partial class destek_liste : Form
    {  
        OleDbConnection con;
        OleDbDataAdapter da;
        DataSet ds;
        public destek_liste()
        {
            InitializeComponent();
        }
      
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
        }

        private void destek_liste_Load(object sender, EventArgs e)
        {
            con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=solidveritabanı.accdb");
            da = new OleDbDataAdapter("SElect *from servis", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "servis");
            dataGridView1.DataSource = ds.Tables["servis"];
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() != "" & textBox2.Text.Trim() != "" & textBox4.Text.Trim() != "")
            {
                if (MessageBox.Show("Ürünü Güncellemek İstediğinizden Eminmisiniz.", "Bilgi",
MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
== DialogResult.Yes)
                {
                    OleDbCommand cmd;
                    cmd = new OleDbCommand();
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = "update Servis set Hizmet_adi='" + textBox4.Text + "',Hizmet_Fiyati='" + textBox2.Text + "' where id='" + textBox1.Text + "'";
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Güncellendi.");


                }

            }
            else
            {
                MessageBox.Show("Güncellemek istediğiniz Hizmeti seçin", "Bilgi",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        bool move;
        int mouse_x, mouse_y;

        private void destek_liste_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mouse_x, MousePosition.Y - mouse_y);
            }
        }

        private void destek_liste_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void destek_liste_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X;
            mouse_y = e.Y;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
