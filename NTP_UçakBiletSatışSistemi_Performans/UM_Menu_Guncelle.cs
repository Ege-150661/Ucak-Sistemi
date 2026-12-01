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
    public partial class UM_Menu_Guncelle : Form
    {
        public UM_Menu_Guncelle()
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

        private void btnMenuEkle_Click(object sender, EventArgs e)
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

                    string sorgu = "UPDATE MenuListesi SET " +
                                   "UrunKodu = '" + txtUrunKodu.Text + "', " +
                                   "UrunAdi = '" + txtUrunAdi.Text + "', " +
                                   "Kategori = '" + txtUrunKategorisi.Text + "', " +
                                   "FiyatTL = '" + txtUrunFiyati.Text + "' " + 
                                   "WHERE ID = " + txtId.Text; 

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

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void UM_Menu_Guncelle_Load(object sender, EventArgs e)
        {
            Listele();
            DataGridRenk();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtUrunKodu.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtUrunAdi.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtUrunKategorisi.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtUrunFiyati.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();

        }
    }
}
