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
    public partial class UY_Ucus_Ekle : Form
    {
        public UY_Ucus_Ekle()
        {
            InitializeComponent();
        }
        void DataGridRenk()
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Yellow;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.Black;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Bisque;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Beige;
        }

        OleDbConnection con;
        OleDbCommand cmd;
        OleDbDataAdapter da;
        DataSet ds;

        void Listele()
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "SELECT ID as ID, Kalkış as [Kalkış], Varış as [Varış], Tarih as [Tarih], KalkışSaati as [Kalkış Saati], VarışSaati as [Varış Saati], SeferNumarası as [Sefer Numarası], UçakModeli as [Uçak Modeli], BiletFiyatı as [Bilet Fiyatı], DolulukOranı as [Doluluk Oranı] FROM UcusSeferleri";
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
            dataGridView1.Columns[7].Width = 100;
            dataGridView1.Columns[8].Width = 100;
            dataGridView1.Columns[9].Width = 100;


            if (con.State == ConnectionState.Open) con.Close();


        }

        private void UY_Ucus_Ekle_Load(object sender, EventArgs e)
        {
            DataGridRenk();
            Listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "INSERT INTO UcusSeferleri(Kalkış, Varış, Tarih, KalkışSaati, VarışSaati, SeferNumarası, UçakModeli, BiletFiyatı) VALUES(@Kalkış, @Varış, @Tarih, @KalkışSaati, @VarışSaati, @SeferNumarası, @UçakModeli, @BiletFiyatı)";

            cmd = new OleDbCommand(sorgu, con);

            cmd.Parameters.AddWithValue("@Kalkış", txtKalkis.Text);
            cmd.Parameters.AddWithValue("@Varış", txtVaris.Text);
            cmd.Parameters.AddWithValue("@Tarih", txtTarih.Text);
            cmd.Parameters.AddWithValue("@KalkışSaati", txtKalkisSaati.Text);
            cmd.Parameters.AddWithValue("@VarışSaati", txtVarisSaati.Text);
            cmd.Parameters.AddWithValue("@SeferNumarası", txtSeferNO.Text);
            cmd.Parameters.AddWithValue("@UçakModeli", txtUcakModeli.Text);
            cmd.Parameters.AddWithValue("@BiletFiyatı", txtBiletFiyati.Text);



            DialogResult cevap = MessageBox.Show("Sefer eklemek isteniğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                if (con.State == ConnectionState.Closed) { con.Open(); }
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sefer eklendi.", "Ekleme");

                txtKalkis.Clear();
                txtVaris.Clear();
                txtTarih.Clear();
                txtKalkisSaati.Clear();
                txtVarisSaati.Clear();
                txtSeferNO.Clear();
                Listele();

            }
            else
            {
                MessageBox.Show("Sefer eklenmedi.", "İptal");
            }
            con.Close();
        }
    }
}
