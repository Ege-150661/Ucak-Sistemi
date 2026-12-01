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
    public partial class UY_Ucus_Ara : Form
    {
        public UY_Ucus_Ara()
        {
            InitializeComponent();
        }

        OleDbConnection con;
        OleDbCommand cmd;
        OleDbDataAdapter da;
        DataSet ds;

        void DataGridRenk()
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Yellow;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.Black;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Beige;
        }

        void Listele()
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
            con = new OleDbConnection(bagcumlesi);

            string sorgu = "SELECT ID as ID, Kalkış as [Kalkış], Varış as [Varış], Tarih as [Tarih], KalkışSaati as [Kalkış Saati], VarışSaati as [Varış Saati], SeferNumarası as [Sefer Numarası], UçakModeli as [Uçak Modeli], DolulukOranı as [Doluluk Oranı], BiletFiyatı as [Bilet Fiyatı] FROM UcusSeferleri";

            da = new OleDbDataAdapter(sorgu, con);
            ds = new DataSet();

            if (con.State == ConnectionState.Closed) con.Open();
            da.Fill(ds, "UcusSeferleri");

            dataGridView1.DataSource = ds.Tables["UcusSeferleri"];

            dataGridView1.ReadOnly = true;

            dataGridView1.Columns[0].Visible = false; 
            dataGridView1.Columns[1].Width = 100;
            dataGridView1.Columns[2].Width = 100;
            dataGridView1.Columns[3].Width = 100;
            dataGridView1.Columns[4].Width = 100;
            dataGridView1.Columns[5].Width = 100;
            dataGridView1.Columns[6].Width = 100;
            dataGridView1.Columns[7].Width = 200;
            dataGridView1.Columns[8].Width = 100;
            dataGridView1.Columns[9].Width = 100;

            if (con.State == ConnectionState.Open) con.Close();
        }

        private void UY_Ucus_Ara_Load(object sender, EventArgs e)
        {
            DataGridRenk();
            Listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtTarih_TextChanged(object sender, EventArgs e)
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
            con = new OleDbConnection(bagcumlesi);

            string sorgu = "SELECT ID as ID, Kalkış as [Kalkış], Varış as [Varış], Tarih as [Tarih], KalkışSaati as [Kalkış Saati], VarışSaati as [Varış Saati], SeferNumarası as [Sefer Numarası], UçakModeli as [Uçak Modeli], DolulukOranı as [Doluluk Oranı], FiyatTL as [Bilet Fiyatı] FROM UcusSeferleri WHERE Tarih LIKE @tarih & '%'";

            cmd = new OleDbCommand(sorgu, con);
            cmd.Parameters.AddWithValue("@tarih", txtTarih.Text);

            da = new OleDbDataAdapter(cmd);
            ds = new DataSet();

            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                da.Fill(ds, "UcusSeferleri");

                dataGridView1.DataSource = ds.Tables["UcusSeferleri"];

                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 100;
                dataGridView1.Columns[2].Width = 100;
                dataGridView1.Columns[3].Width = 100;
                dataGridView1.Columns[4].Width = 100;
                dataGridView1.Columns[5].Width = 100;
                dataGridView1.Columns[6].Width = 100;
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

        private void txtGeriDön_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}