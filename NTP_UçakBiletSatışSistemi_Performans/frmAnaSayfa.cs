using magaza_takip_v1._0;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NTP_UçakBiletSatışSistemi_Performans
{
    public partial class frmAnaSayfa : Form
    {
        public frmAnaSayfa()
        {
            InitializeComponent();
        }

        private void biletlerToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void yeniUçuşEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UY_Ucus_Ekle Sefer_ekle = new UY_Ucus_Ekle();
            Sefer_ekle.MdiParent = this;
            Sefer_ekle.Show();

        }

        private void uçuşİptaliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UY_Ucus_İptali bilet_iptal = new UY_Ucus_İptali();
            bilet_iptal.MdiParent = this;
            bilet_iptal.Show();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void uçuşGüncellemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UY_Ucus_Guncelle sefer_guncelle = new UY_Ucus_Guncelle();
            sefer_guncelle.MdiParent = this;
            sefer_guncelle.Show();
        }

        private void seferleriListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UY_Ucus_Ara sefer_ara = new UY_Ucus_Ara();
            sefer_ara.MdiParent = this;
            sefer_ara.Show();
        }

        private void müşteriEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Ekle musteri_ekle = new M_Musteri_Ekle();
            musteri_ekle.MdiParent = this;
            musteri_ekle.Show();
        }

        private void müşteriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Sil musteri_sil = new M_Musteri_Sil();
            musteri_sil.MdiParent = this;
            musteri_sil.Show();
        }

        private void müşteriGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Guncelle musteri_guncelle = new M_Musteri_Guncelle();
            musteri_guncelle.MdiParent = this;
            musteri_guncelle.Show();
        }

        private void müşteriListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            M_Musteri_Listele musteri_ara = new M_Musteri_Listele();
            musteri_ara.MdiParent = this;
            musteri_ara.Show();
        }

        private void menüToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menüEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UM_Menu_Ekle musteri_ekle = new UM_Menu_Ekle();
            musteri_ekle.MdiParent = this;
            musteri_ekle.Show();
        }

        private void menüSilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UM_Menu_Sil musteri_sil = new UM_Menu_Sil();
            musteri_sil.MdiParent = this;
            musteri_sil.Show();
        }

        private void menüGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UM_Menu_Guncelle musteri_guncelle = new UM_Menu_Guncelle();
            musteri_guncelle.MdiParent = this;
            musteri_guncelle.Show();
        }

        private void seferListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UY_Sefer_Listele sefer_listele = new UY_Sefer_Listele();
            sefer_listele.MdiParent = this;
            sefer_listele.Show();
        }

        private void müşteriListeleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            M_listele Musteri_Listele = new M_listele();
            Musteri_Listele.MdiParent = this;
            Musteri_Listele.Show();
        }

        private void menüListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UM_Menu_Listele menu_listele = new UM_Menu_Listele();
            menu_listele.MdiParent = this;
            menu_listele.Show();
        }

        private void menüAraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UM_Menu_Ara menu_ara = new UM_Menu_Ara();
            menu_ara.MdiParent = this;
            menu_ara.Show();
        }

        private void modelleriListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UM_Ucak_Modelleri_Listele model_listele = new UM_Ucak_Modelleri_Listele();
            model_listele.MdiParent = this;
            model_listele.Show();
        }

        private void modelleriAraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UM_Ucak_Modeli_Ara ucak_ara = new UM_Ucak_Modeli_Ara();
            ucak_ara.MdiParent = this;
            ucak_ara.Show();
        }
    }
}
