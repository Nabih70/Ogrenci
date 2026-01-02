using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogrenci.CRUD
{
    public class Ogrenci_CRUD
    {
        // ogrenci listele 

        public List <Ogrenci> GetOgrenciListe()
        {
            List<Ogrenci> ogrencis = new List<Ogrenci>();
            using (SqlConnection con = Baglanti.GetBaglanti())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Ogrenci",con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    ogrencis.Add(
                        new Ogrenci
                        {
                            ID = Convert.ToInt32(dr["ID"]),
                            Ad = dr["Ad"].ToString(),
                            Soyad = dr["Soyad"].ToString(),
                            Numara = Convert.ToInt32(dr["Numara"]),
                            DogumTarihi = Convert.ToDateTime(dr["DogumTarihi"]),
                        }
                        );
                }
            }
            return ogrencis;
        }

        // Tek Ogrenci liste 

        public Ogrenci GetOgrenci(int ID)
        {
            Ogrenci ogrenci = new Ogrenci();

            using (SqlConnection con = Baglanti.GetBaglanti())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Ogrenci WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", ID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while(dr.Read())
                {
                    ogrenci.ID = Convert.ToInt32(dr["ID"]); 
                    ogrenci.Ad = dr["Ad"].ToString();
                    ogrenci.Soyad = dr["Soyad"].ToString();
                    ogrenci.Numara = Convert.ToInt32(dr["Numara"]);
                    ogrenci.DogumTarihi = Convert.ToDateTime(dr["DogumTarihi"]);

                }

            }
                return ogrenci;
        }

        // Ogrenci Ekle 

        public void OgrenciEkle(Ogrenci ogrenci)
        {
            using (SqlConnection con = Baglanti.GetBaglanti())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Ogrenci (Ad,Soyad,Numara,DogumTarihi) VALUES (@Ad,@Soyad,@Numara,@DogumTarihi)",con);
                cmd.Parameters.AddWithValue("@Ad", ogrenci.Ad);
                cmd.Parameters.AddWithValue("@Soyad", ogrenci.Soyad);
                cmd.Parameters.AddWithValue("@Numara", ogrenci.Numara);
                cmd.Parameters.AddWithValue("@DogumTarihi", ogrenci.DogumTarihi);

                con.Open();
                cmd.ExecuteNonQuery();

            }

        }

        // Ogrenci Guncelle
        public void OgrenciGuncelle(Ogrenci ogrenci)
        {
            using (SqlConnection con = Baglanti.GetBaglanti())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Ogrenci SET Ad = @Ad, Numara = @Numara, Soyad = @Soyad, DogumTarihi = @DogumTarihi WHERE ID = @ID", con);
                cmd.Parameters.AddWithValue("@Ad", ogrenci.Ad);
                cmd.Parameters.AddWithValue("@Soyad", ogrenci.Soyad);
                cmd.Parameters.AddWithValue("@Numara", ogrenci.Numara);
                cmd.Parameters.AddWithValue("@ID", ogrenci.ID);
                cmd.Parameters.AddWithValue("@DogumTarihi", ogrenci.DogumTarihi);

                con.Open();
                cmd.ExecuteNonQuery();



            }


        }

        // ogrenci sil

        public void OgrenciSil(int ID)
        {
            using (SqlConnection con = Baglanti.GetBaglanti())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Ogrenci WHERE ID = @ID", con);
                cmd.Parameters.AddWithValue("@ID", ID);

                con.Open();
                cmd.ExecuteNonQuery();  
            }
        }
    }
}
