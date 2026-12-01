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

namespace magaza_takip_v1._0
{
    public partial class M_Musteri_Guncelle : Form
    {
        public M_Musteri_Guncelle()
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

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Önce kayıt seçiniz!", "Güncelleme Uyarısı");
            }
            else
            {
                DialogResult cvp = MessageBox.Show("Kayıt güncellenecek emin misiniz?", "Güncelleme İşlemi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DialogResult.Yes == cvp)
                {
                    con = new OleDbConnection(bagcumlesi);

                    string sorgu = "UPDATE Customers SET " +
                                   "CustomerName = '" + txtMusteriAdi.Text + "', " +
                                   "ContactName = '" + txtMusteriBaglantiAdi.Text + "', " +
                                   "Address = '" + txtMusteriAdres.Text + "', " +
                                   "City = '" + txtMusteriSehir.Text + "', " +
                                   "PostalCode = '" + txtMusteriPostaKodu.Text + "', " +
                                   "Country = '" + txtUlke.Text + "', " +
                                   "TcKimlikNo = '" + txtMusteriTCKimlikNo.Text + "' " +
                                   "WHERE CustomerID = " + txtId.Text;

                    cmd = new OleDbCommand(sorgu, con);

                    if (con.State == ConnectionState.Closed) con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    Listele(); 
                    MessageBox.Show("Güncelleme işlemi tamamlandı!", "Tamamlandı");
                }
                else
                {
                    MessageBox.Show("Kayıt güncellenmedi.", "İptal");
                }
            }
        }

        private void M_Musteri_Guncelle_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtMusteriAdi.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtMusteriBaglantiAdi.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtMusteriAdres.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtMusteriSehir.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtMusteriPostaKodu.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtUlke.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            txtMusteriTCKimlikNo.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
        }
    }
}