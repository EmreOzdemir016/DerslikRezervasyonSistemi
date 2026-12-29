using System;
using System.Collections.Generic;
using DerslikRezervasyon.Entities;
using MySqlConnector;

namespace DerslikRezervasyonu.DAL
{
    public class MySqlDerslikDeposu : IDerslikDeposu
    {
        private readonly MySqlVeritabani _veritabani;

        public MySqlDerslikDeposu(MySqlVeritabani veritabani)
        {
            _veritabani = veritabani ?? throw new ArgumentNullException(nameof(veritabani));
        }

        public List<Derslik> TumunuGetir(bool sadeceAktifler = false)
        {
            List<Derslik> liste = new List<Derslik>();

            string sql = @"
                SELECT id, kod, ad, tur, kapasite, projeksiyon_var_mi, bilgisayar_sayisi, aktif_mi
                FROM derslikler";

            if (sadeceAktifler)
                sql += " WHERE aktif_mi = 1";

            sql += " ORDER BY kod ASC;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            using MySqlDataReader okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
                liste.Add(SatirdanDerslikOlustur(okuyucu));

            return liste;
        }

        public Derslik? IdIleGetir(int id)
        {
            const string sql = @"
                SELECT id, kod, ad, tur, kapasite, projeksiyon_var_mi, bilgisayar_sayisi, aktif_mi
                FROM derslikler
                WHERE id = @id
                LIMIT 1;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@id", id);

            using MySqlDataReader okuyucu = komut.ExecuteReader();
            return okuyucu.Read() ? SatirdanDerslikOlustur(okuyucu) : null;
        }

        public Derslik? KodIleGetir(string kod)
        {
            if (string.IsNullOrWhiteSpace(kod))
                return null;

            const string sql = @"
                SELECT id, kod, ad, tur, kapasite, projeksiyon_var_mi, bilgisayar_sayisi, aktif_mi
                FROM derslikler
                WHERE LOWER(kod) = LOWER(@kod)
                LIMIT 1;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@kod", kod.Trim());

            using MySqlDataReader okuyucu = komut.ExecuteReader();
            return okuyucu.Read() ? SatirdanDerslikOlustur(okuyucu) : null;
        }

        public int Ekle(Derslik derslik)
        {
            if (derslik == null)
                throw new ArgumentNullException(nameof(derslik));

            (string tur, object projeksiyon, object bilgisayarSayisi) = TurBilgileriniAyir(derslik);

            const string sql = @"
                INSERT INTO derslikler (kod, ad, tur, kapasite, projeksiyon_var_mi, bilgisayar_sayisi, aktif_mi)
                VALUES (@kod, @ad, @tur, @kapasite, @projeksiyon, @bilgisayarSayisi, @aktifMi);";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@kod", derslik.Kod);
            komut.Parameters.AddWithValue("@ad", derslik.Ad);
            komut.Parameters.AddWithValue("@tur", tur);
            komut.Parameters.AddWithValue("@kapasite", derslik.Kapasite);
            komut.Parameters.AddWithValue("@projeksiyon", projeksiyon);
            komut.Parameters.AddWithValue("@bilgisayarSayisi", bilgisayarSayisi);
            komut.Parameters.AddWithValue("@aktifMi", derslik.AktifMi ? 1 : 0);

            komut.ExecuteNonQuery();
            return Convert.ToInt32(komut.LastInsertedId);
        }

        public void Guncelle(Derslik derslik)
        {
            if (derslik == null)
                throw new ArgumentNullException(nameof(derslik));

            (string tur, object projeksiyon, object bilgisayarSayisi) = TurBilgileriniAyir(derslik);

            const string sql = @"
                UPDATE derslikler
                SET kod = @kod,
                    ad = @ad,
                    tur = @tur,
                    kapasite = @kapasite,
                    projeksiyon_var_mi = @projeksiyon,
                    bilgisayar_sayisi = @bilgisayarSayisi,
                    aktif_mi = @aktifMi
                WHERE id = @id;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@id", derslik.Id);
            komut.Parameters.AddWithValue("@kod", derslik.Kod);
            komut.Parameters.AddWithValue("@ad", derslik.Ad);
            komut.Parameters.AddWithValue("@tur", tur);
            komut.Parameters.AddWithValue("@kapasite", derslik.Kapasite);
            komut.Parameters.AddWithValue("@projeksiyon", projeksiyon);
            komut.Parameters.AddWithValue("@bilgisayarSayisi", bilgisayarSayisi);
            komut.Parameters.AddWithValue("@aktifMi", derslik.AktifMi ? 1 : 0);

            komut.ExecuteNonQuery();
        }

        public void PasifeAl(int id)
        {
            const string sql = "UPDATE derslikler SET aktif_mi = 0 WHERE id = @id;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@id", id);

            komut.ExecuteNonQuery();
        }

        private static (string Tur, object Projeksiyon, object BilgisayarSayisi) TurBilgileriniAyir(Derslik derslik)
        {
            if (derslik is BilgisayarLaboratuvari lab)
                return ("Laboratuvar", DBNull.Value, lab.BilgisayarSayisi);

            if (derslik is StandartDerslik standart)
                return ("Standart", standart.ProjeksiyonVarMi ? 1 : 0, DBNull.Value);

            throw new NotSupportedException($"Desteklenmeyen derslik türü: {derslik.GetType().Name}");
        }

        private static Derslik SatirdanDerslikOlustur(MySqlDataReader okuyucu)
        {
            int id = okuyucu.GetInt32("id");
            string kod = okuyucu.GetString("kod");
            string ad = okuyucu.GetString("ad");
            string tur = okuyucu.GetString("tur");
            int kapasite = okuyucu.GetInt32("kapasite");
            bool aktifMi = okuyucu.GetBoolean("aktif_mi");

            Derslik derslik;
            if (string.Equals(tur, "Laboratuvar", StringComparison.OrdinalIgnoreCase))
            {
                int pcIndeks = okuyucu.GetOrdinal("bilgisayar_sayisi");
                int bilgisayarSayisi = okuyucu.IsDBNull(pcIndeks) ? 1 : okuyucu.GetInt32(pcIndeks);
                derslik = new BilgisayarLaboratuvari(id, kod, ad, kapasite, bilgisayarSayisi);
            }
            else
            {
                int projIndeks = okuyucu.GetOrdinal("projeksiyon_var_mi");
                bool projeksiyonVarMi = !okuyucu.IsDBNull(projIndeks) && okuyucu.GetBoolean(projIndeks);
                derslik = new StandartDerslik(id, kod, ad, kapasite, projeksiyonVarMi);
            }

            if (!aktifMi)
                derslik.PasifeAl();

            return derslik;
        }
    }
}