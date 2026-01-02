using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ogrenci.CRUD;
namespace Ogrenci
{
    public partial class frm_OgrenciEkle : Form
    {
        Ogrenci_CRUD crud2 = new Ogrenci_CRUD();
        public frm_OgrenciEkle()
        {
            InitializeComponent();
        }
        private int ID;
        public frm_OgrenciEkle(int ID_)
        {
            ID = ID_;

            InitializeComponent();
        }
        private void frm_OgrenciEkle_Load(object sender, EventArgs e)
        {
            if(ID > 0)
            {
                Ogrenci ogrenci = crud2.GetOgrenci(ID);

                if (ogrenci != null)
                {
                    txt_Ad.Text = ogrenci.Ad.ToString();
                    txt_Soyad.Text = ogrenci.Soyad.ToString();
                    txt_Numara.Text = ogrenci.Numara.ToString();
                    dateT.Value = ogrenci.DogumTarihi;


                }
            }
            else
            {

            }
        }



        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Ogrenci ogrenci = new Ogrenci();

            ogrenci.ID = ID;
            ogrenci.Ad = txt_Ad.Text;   
            ogrenci.Soyad = txt_Soyad.Text;
            ogrenci.Numara = Convert.ToInt32(txt_Numara.Text);
            ogrenci.DogumTarihi = dateT.Value;

            if (ID == 0)
              crud2.OgrenciEkle(ogrenci);

            else
              crud2.OgrenciGuncelle(ogrenci);
            this.Close();
        }






        private void txt_Ad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_Soyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_Numara_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateT_ValueChanged(object sender, EventArgs e)
        {

        }


    }
}
