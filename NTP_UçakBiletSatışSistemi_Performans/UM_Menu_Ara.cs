using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NTP_UçakBiletSatışSistemi_Performans
{
    public partial class UM_Menu_Ara : Form
    {
        public UM_Menu_Ara()
        {
            InitializeComponent();
        }

        OleDbConnection con;
        OleDbCommand cmd;
        OleDbDataAdapter da;
        DataSet ds;

        string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";

        void Listele()
        {
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "SELECT ID as id, UrunKodu as [Ürün Kodu], UrunAdi as [Ürün Adı], Kategori , FiyatTL as [Fiyat] FROM MenuListesi";
            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();

            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "MenuListesi");

            dataGridView1.DataSource = ds.Tables["MenuListesi"];

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Width = 100;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 100;
            dataGridView1.Columns[4].Width = 100;

            if (con.State == ConnectionState.Open) con.Close();
        }

        void DataGridRenk()
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Yellow;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.Black;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Bisque;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Beige;
        }


        private void txtGeriDön_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtMusteriAdi_TextChanged(object sender, EventArgs e)
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
            con = new OleDbConnection(bagcumlesi);

            string sorgu = "SELECT ID as id, UrunKodu as [Ürün Kodu], UrunAdi as [Ürün Adı], Kategori , FiyatTL as [Fiyat] FROM MenuListesi WHERE UrunAdi LIKE @UrunAdi & '%'";

            cmd = new OleDbCommand(sorgu, con);
            cmd.Parameters.AddWithValue("@UrunAdi", txtUrun.Text);

            da = new OleDbDataAdapter(cmd);
            ds = new DataSet();

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                da.Fill(ds, "MenuListesi");

                dataGridView1.DataSource = ds.Tables["MenuListesi"];

                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 100;
                dataGridView1.Columns[2].Width = 100;
                dataGridView1.Columns[3].Width = 100;
                dataGridView1.Columns[4].Width = 100;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void UM_Menu_Ara_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }
    }
}
