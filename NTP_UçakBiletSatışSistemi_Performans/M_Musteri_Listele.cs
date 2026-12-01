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


namespace NTP_UçakBiletSatışSistemi_Performans
{
    public partial class M_Musteri_Listele : Form
    {
        public M_Musteri_Listele()
        {
            InitializeComponent();
        }
        OleDbConnection con;
        OleDbDataAdapter da;
        DataSet ds;

        string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";

        void Listele()
        {
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "SELECT CustomerID as id, CustomerName as [Müşteri Adı], ContactName as [İrtibatlı Kişi], Address as [Adres], City as [Şehir], PostalCode as [Posta Kodu], Country as [Ülke], TcKimlikNo as [TC Kimlik No] FROM Customers";
            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();

            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "Customers");

            dataGridView1.DataSource = ds.Tables["Customers"];

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Width = 250;
            dataGridView1.Columns[2].Width = 250;
            dataGridView1.Columns[3].Width = 250;
            dataGridView1.Columns[4].Width = 250;
            dataGridView1.Columns[5].Width = 250;
            dataGridView1.Columns[6].Width = 250;
            dataGridView1.Columns[7].Width = 250;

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

        private void btnGeriDön_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtMusteriAdi_TextChanged(object sender, EventArgs e)
        {
            con = new OleDbConnection(bagcumlesi);

            string sorgu = "SELECT CustomerID as id, CustomerName as [Müşteri Adı], ContactName as [İrtibatlı Kişi], Address as [Adres], City as [Şehir], PostalCode as [Posta Kodu], Country as [Ülke], TcKimlikNo as [TC Kimlik No] " +
                           "FROM Customers WHERE CustomerName LIKE '%" + txtMusteriAdi.Text + "%'";

            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();

            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "Customers");

            dataGridView1.DataSource = ds.Tables["Customers"];

            if (con.State == ConnectionState.Open) con.Close();
        }

        private void M_Musteri_Listele_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }
    }
}