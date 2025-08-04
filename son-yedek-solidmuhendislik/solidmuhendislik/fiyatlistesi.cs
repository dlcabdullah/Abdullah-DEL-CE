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
    public partial class fiyatlistesi : Form
    {
        OleDbConnection con;
        OleDbDataAdapter da;
        DataSet ds;
        public fiyatlistesi()
        {
            InitializeComponent();
        }
        private void fiyatlistesi_Load(object sender, EventArgs e)
        {

            con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=solidveritabanı.accdb");
            da = new OleDbDataAdapter("SElect *from urunler", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "urunler");
            dataGridView1.DataSource = ds.Tables["urunler"];
            con.Close();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        bool move;
        int mouse_x, mouse_y;

        private void fiyatlistesi_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void fiyatlistesi_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mouse_x, MousePosition.Y - mouse_y);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void fiyatlistesi_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X;
            mouse_y = e.Y;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {

        }
    }
}