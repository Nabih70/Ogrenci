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
    public partial class Form1 : Form
    {
        Ogrenci_CRUD crud = new Ogrenci_CRUD();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetListe();
        }



        private void btn_Ekle_Click(object sender, EventArgs e)
        {
            frm_OgrenciEkle frm = new frm_OgrenciEkle();
            frm.ShowDialog();
            GetListe();
        }


        private void Liste1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Liste1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != 5 && e.ColumnIndex != 6)
                return;

            if (e.RowIndex == 1)
                return;
            
            int ID = Convert.ToInt32(Liste1.Rows[e.RowIndex].Cells[0].Value);

            if (e.ColumnIndex == 5)
            {
                frm_OgrenciEkle frm = new frm_OgrenciEkle();
                frm.ShowDialog();
                GetListe();
            }
            else
            {
                crud.OgrenciSil(ID);
                GetListe();
            }





        }
        private void btn_Guncelle_Click(object sender, EventArgs e)
        {
            GetListe();
        }


        public void GetListe()
        {
            Liste1.Rows.Clear();

            List<Ogrenci> ogrencis = crud.GetOgrenciListe();

            foreach (Ogrenci ogrenci in ogrencis)
            {
                Liste1.Rows.Add();
                Liste1.Rows[Liste1.Rows.Count - 1].Cells["ID"].Value = ogrenci.ID;
                Liste1.Rows[Liste1.Rows.Count - 1].Cells["Ad"].Value = ogrenci.Ad;
                Liste1.Rows[Liste1.Rows.Count - 1].Cells["Soyad"].Value = ogrenci.Soyad;
                Liste1.Rows[Liste1.Rows.Count - 1].Cells["Numara"].Value = ogrenci.Numara;
                Liste1.Rows[Liste1.Rows.Count - 1].Cells["DogumTarihi"].Value = ogrenci.DogumTarihi.ToString("dd/MM/yyyy");

            }

        }











    }
}
