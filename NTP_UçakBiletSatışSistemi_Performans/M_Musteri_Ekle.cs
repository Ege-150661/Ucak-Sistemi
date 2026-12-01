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
    public partial class M_Musteri_Ekle : Form
    {
        public M_Musteri_Ekle()
        {
            InitializeComponent();
        }
        OleDbConnection con;
        OleDbCommand cmd;
        OleDbDataAdapter da;
        DataSet ds;
        void Listele()
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "SELECT CustomerID as id, CustomerName as [Müşteri Adı], ContactName as [İrtibatlı Kişi], Address as [Adres], City as [Şehir], PostalCode as [Posta Kodu], Country as [Ülke], TCKimlikNo as [TC Kimlik No] FROM Customers";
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

        public bool TCVar(string tcno)
        {
            bool donen = false;
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "SELECT * FROM tblkullanicilar WHERE TcKimlikNo=@TcKimlikNo";
            cmd = new OleDbCommand(sorgu, con);
            cmd.Parameters.AddWithValue("@TcKimlikNo", tcno);

            if (con.State == ConnectionState.Closed)
                con.Open();
            OleDbDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                donen = true;
            }
            con.Close();
            return donen;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            bool donen = false;
            if (donen)
            {
                MessageBox.Show("Bu kayıt zaten var", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
                con = new OleDbConnection(bagcumlesi);
                string sorgu = "INSERT INTO Customers(CustomerName, ContactName, Address, City, PostalCode, Country, TcKimlikNo) VALUES(@CustomerName, @ContactName, @Address, @City, @PostalCode, @Country, @TcKimlikNo)";

                cmd = new OleDbCommand(sorgu, con);

                cmd.Parameters.AddWithValue("@CustomerName", txtMusteriAdi.Text);
                cmd.Parameters.AddWithValue("@ContactName", txtMusteriBaglantiAdi.Text);
                cmd.Parameters.AddWithValue("@Address", txtMusteriAdres.Text);
                cmd.Parameters.AddWithValue("@City", txtMusteriSehir.Text);
                cmd.Parameters.AddWithValue("@PostalCode", txtMusteriPostaKodu.Text);
                cmd.Parameters.AddWithValue("@Country", txtUlke.Text);
                cmd.Parameters.AddWithValue("@TcKimlikNo", txtMusteriTCKimlikNo.Text);

                DialogResult cevap = MessageBox.Show("Müşteri eklemek isteniğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap == DialogResult.Yes)
                {
                    if (con.State == ConnectionState.Closed) { con.Open(); }
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kayıt işlemi tamamlandı", "Kaydet");
                    Listele();
                }
                else
                {
                    MessageBox.Show("Kayıt işlemi iptal edildi", "Uyarı");
                }
                con.Close();
            }
        }

        private void M_Musteri_Ekle_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }
    }
}
