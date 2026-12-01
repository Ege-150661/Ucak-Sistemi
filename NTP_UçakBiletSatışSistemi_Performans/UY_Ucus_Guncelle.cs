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
    public partial class UY_Ucus_Guncelle : Form
    {
        public UY_Ucus_Guncelle()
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

        void DataGridRenk()
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Yellow;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.Black;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Beige;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                txtKalkis.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtVaris.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                txtTarih.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                txtKalkisSaati.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                txtVarisSaati.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                txtSeferNO.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
                txtUcakModeli.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
                txtBiletFiyati.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void UY_Ucus_Guncelle_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz uçuşu tablodan seçiniz!", "Seçim Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DialogResult cvp = MessageBox.Show("Bilet alan yolcular var uçuş seferinin bilgilerini güncellemek istediğinize emin misiniz?", "Uçuş Güncelleme İşlemi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DialogResult.Yes == cvp)
                {
                    string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=UcakBiletSatis.accdb";
                    con = new OleDbConnection(bagcumlesi);

                    string sorgu = "UPDATE UcusSeferleri SET Kalkış=@Kalkış, Varış=@Varış, Tarih=@Tarih, KalkışSaati=@KalkışSaati, VarışSaati=@VarışSaati, SeferNumarası=@SeferNumarası WHERE ID=@id";

                    cmd = new OleDbCommand(sorgu, con);

                    cmd.Parameters.AddWithValue("@Kalkış", txtKalkis.Text);
                    cmd.Parameters.AddWithValue("@Varış", txtVaris.Text);
                    cmd.Parameters.AddWithValue("@Tarih", txtTarih.Text);
                    cmd.Parameters.AddWithValue("@KalkışSaati", txtKalkisSaati.Text);
                    cmd.Parameters.AddWithValue("@VarışSaati", txtVarisSaati.Text);
                    cmd.Parameters.AddWithValue("@SeferNumarası", txtSeferNO.Text);

                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));

                    try
                    {
                        if (con.State == ConnectionState.Closed) con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Uçuş seferi başarıyla güncellendi!", "Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txtID.Clear();
                        txtKalkis.Clear();
                        txtVaris.Clear();
                        txtTarih.Clear();
                        txtKalkisSaati.Clear();
                        txtVarisSaati.Clear();
                        txtSeferNO.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        con.Close();
                        Listele(); 
                    }
                }
                else
                {
                    MessageBox.Show("Güncelleme işlemi kullanıcı tarafından iptal edildi.", "İptal");
                }
            }
        }
    }
}