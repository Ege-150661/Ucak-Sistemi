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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        OleDbConnection con;
        OleDbCommand cmd;

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string bagcumlesi = "Provider=Microsoft.ACE.OLEDB.12.0; Data Source = UcakBiletSatis.accdb";
            con = new OleDbConnection(bagcumlesi);
            string sorgu = "SELECT * FROM AdminGiris WHERE kad = @kad and sifre = @sifre";
            cmd = new OleDbCommand(sorgu, con);
            cmd.Parameters.AddWithValue("@kad", txtKullaniciAdi.Text);
            cmd.Parameters.AddWithValue("@sifre", txtParola.Text);

            if (con.State == ConnectionState.Closed) con.Open();

            OleDbDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                frmAnaSayfa frm = new frmAnaSayfa();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
