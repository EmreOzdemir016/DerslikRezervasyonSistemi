using System;
using System.Collections.Generic;
using DerslikRezervasyon.Entities;
using MySqlConnector;

namespace DerslikRezervasyonu.DAL
{
    public class MySqlRezervasyonDeposu : IRezervasyonDeposu
    {
        private const string TemelSelectSql = @"
            SELECT
                r.id,
                r.derslik_id,
                r.talep_eden,
                r.etkinlik_adi,
                r.tarih,
                r.baslangic_saati,
                r.bitis_saati,
                r.katilimci_sayisi,
                r.bilgisayar_gerekli_mi,
                r.durum,
                d.kod AS derslik_kod,
                d.ad AS derslik_ad,
                d.tur AS derslik_tur,
                d.kapasite AS derslik_kapasite,
                d.projeksiyon_var_mi AS derslik_projeksiyon,
                d.bilgisayar_sayisi AS derslik_bilgisayar_sayisi,
                d.aktif_mi AS derslik_aktif_mi
            FROM rezervasyonlar r
            INNER JOIN derslikler d ON r.derslik_id = d.id";

        private readonly MySqlVeritabani _veritabani;

        public MySqlRezervasyonDeposu(MySqlVeritabani veritabani)
        {
            _veritabani = veritabani ?? throw new ArgumentNullException(nameof(veritabani));
        }

        public List<Rezervasyon> TumunuGetir()
        {
            List<Rezervasyon> liste = new List<Rezervasyon>();
            string sql = TemelSelectSql + " ORDER BY r.tarih ASC, r.baslangic_saati ASC;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            using MySqlDataReader okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
                liste.Add(SatirdanRezervasyonOlustur(okuyucu));

            return liste;
        }

        public Rezervasyon? IdIleGetir(int id)
        {
            string sql = TemelSelectSql + " WHERE r.id = @id LIMIT 1;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@id", id);

            using MySqlDataReader okuyucu = komut.ExecuteReader();
            return okuyucu.Read() ? SatirdanRezervasyonOlustur(okuyucu) : null;
        }

        public List<Rezervasyon> DersligeGoreGetir(int derslikId, DateTime tarih)
        {
            List<Rezervasyon> liste = new List<Rezervasyon>();
            string sql = TemelSelectSql + @"
                WHERE r.derslik_id = @derslikId AND r.tarih = @tarih
                ORDER BY r.baslangic_saati ASC;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@derslikId", derslikId);
            komut.Parameters.AddWithValue("@tarih", tarih.Date);

            using MySqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
                liste.Add(SatirdanRezervasyonOlustur(okuyucu));

            return liste;
        }

        public List<Rezervasyon> Filtrele(
            int? derslikId = null,
            DateTime? tarih = null,
            RezervasyonDurumu? durum = null,
            string? aramaMetni = null)
        {
            List<Rezervasyon> liste = new List<Rezervasyon>();
            List<string> kosullar = new List<string>();

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand { Connection = baglanti };

            if (derslikId.HasValue)
            {
                kosullar.Add("r.derslik_id = @derslikId");
                komut.Parameters.AddWithValue("@derslikId", derslikId.Value);
            }

            if (tarih.HasValue)
            {
                kosullar.Add("r.tarih = @tarih");
                komut.Parameters.AddWithValue("@tarih", tarih.Value.Date);
            }

            if (durum.HasValue)
            {
                kosullar.Add("r.durum = @durum");
                komut.Parameters.AddWithValue("@durum", (int)durum.Value);
            }

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                kosullar.Add("(LOWER(r.etkinlik_adi) LIKE LOWER(@arama) OR LOWER(r.talep_eden) LIKE LOWER(@arama) OR LOWER(d.kod) LIKE LOWER(@arama) OR LOWER(d.ad) LIKE LOWER(@arama))");
                komut.Parameters.AddWithValue("@arama", $"%{aramaMetni.Trim()}%");
            }

            string sql = TemelSelectSql;
            if (kosullar.Count > 0)
                sql += " WHERE " + string.Join(" AND ", kosullar);

            sql += " ORDER BY r.tarih ASC, r.baslangic_saati ASC;";
            komut.CommandText = sql;

            using MySqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
                liste.Add(SatirdanRezervasyonOlustur(okuyucu));

            return liste;
        }

        public int Ekle(Rezervasyon rezervasyon)
        {
            if (rezervasyon == null)
                throw new ArgumentNullException(nameof(rezervasyon));

            const string sql = @"
                INSERT INTO rezervasyonlar (
                    derslik_id,
                    talep_eden,
                    etkinlik_adi,
                    tarih,
                    baslangic_saati,
                    bitis_saati,
                    katilimci_sayisi,
                    bilgisayar_gerekli_mi,
                    durum
                )
                VALUES (
                    @derslikId,
                    @talepEden,
                    @etkinlikAdi,
                    @tarih,
                    @baslangicSaati,
                    @bitisSaati,
                    @katilimciSayisi,
                    @bilgisayarGerekliMi,
                    @durum
                );";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@derslikId", rezervasyon.DerslikId);
            komut.Parameters.AddWithValue("@talepEden", rezervasyon.TalepEden);
            komut.Parameters.AddWithValue("@etkinlikAdi", rezervasyon.EtkinlikAdi);
            komut.Parameters.AddWithValue("@tarih", rezervasyon.Tarih.Date);
            komut.Parameters.AddWithValue("@baslangicSaati", rezervasyon.BaslangicSaati);
            komut.Parameters.AddWithValue("@bitisSaati", rezervasyon.BitisSaati);
            komut.Parameters.AddWithValue("@katilimciSayisi", rezervasyon.KatilimciSayisi);
            komut.Parameters.AddWithValue("@bilgisayarGerekliMi", rezervasyon.BilgisayarGerekliMi ? 1 : 0);
            komut.Parameters.AddWithValue("@durum", (int)rezervasyon.Durum);

            komut.ExecuteNonQuery();
            return Convert.ToInt32(komut.LastInsertedId);
        }

        public void Guncelle(Rezervasyon rezervasyon)
        {
            if (rezervasyon == null)
                throw new ArgumentNullException(nameof(rezervasyon));

            const string sql = @"
                UPDATE rezervasyonlar
                SET derslik_id = @derslikId,
                    talep_eden = @talepEden,
                    etkinlik_adi = @etkinlikAdi,
                    tarih = @tarih,
                    baslangic_saati = @baslangicSaati,
                    bitis_saati = @bitisSaati,
                    katilimci_sayisi = @katilimciSayisi,
                    bilgisayar_gerekli_mi = @bilgisayarGerekliMi,
                    durum = @durum
                WHERE id = @id;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@id", rezervasyon.Id);
            komut.Parameters.AddWithValue("@derslikId", rezervasyon.DerslikId);
            komut.Parameters.AddWithValue("@talepEden", rezervasyon.TalepEden);
            komut.Parameters.AddWithValue("@etkinlikAdi", rezervasyon.EtkinlikAdi);
            komut.Parameters.AddWithValue("@tarih", rezervasyon.Tarih.Date);
            komut.Parameters.AddWithValue("@baslangicSaati", rezervasyon.BaslangicSaati);
            komut.Parameters.AddWithValue("@bitisSaati", rezervasyon.BitisSaati);
            komut.Parameters.AddWithValue("@katilimciSayisi", rezervasyon.KatilimciSayisi);
            komut.Parameters.AddWithValue("@bilgisayarGerekliMi", rezervasyon.BilgisayarGerekliMi ? 1 : 0);
            komut.Parameters.AddWithValue("@durum", (int)rezervasyon.Durum);

            komut.ExecuteNonQuery();
        }

        public void DurumuGuncelle(int id, RezervasyonDurumu yeniDurum)
        {
            const string sql = "UPDATE rezervasyonlar SET durum = @durum WHERE id = @id;";

            using MySqlConnection baglanti = _veritabani.BaglantiAc();
            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@id", id);
            komut.Parameters.AddWithValue("@durum", (int)yeniDurum);

            komut.ExecuteNonQuery();
        }

        private static Rezervasyon SatirdanRezervasyonOlustur(MySqlDataReader okuyucu)
        {
            int derslikId = okuyucu.GetInt32("derslik_id");
            string derslikKod = okuyucu.GetString("derslik_kod");
            string derslikAd = okuyucu.GetString("derslik_ad");
            string derslikTur = okuyucu.GetString("derslik_tur");
            int derslikKapasite = okuyucu.GetInt32("derslik_kapasite");
            bool derslikAktifMi = okuyucu.GetBoolean("derslik_aktif_mi");

            Derslik derslik;
            if (string.Equals(derslikTur, "Laboratuvar", StringComparison.OrdinalIgnoreCase))
            {
                int pcIndeks = okuyucu.GetOrdinal("derslik_bilgisayar_sayisi");
                int bilgisayarSayisi = okuyucu.IsDBNull(pcIndeks) ? 1 : okuyucu.GetInt32(pcIndeks);
                derslik = new BilgisayarLaboratuvari(derslikId, derslikKod, derslikAd, derslikKapasite, bilgisayarSayisi);
            }
            else
            {
                int projIndeks = okuyucu.GetOrdinal("derslik_projeksiyon");
                bool projeksiyonVarMi = !okuyucu.IsDBNull(projIndeks) && okuyucu.GetBoolean(projIndeks);
                derslik = new StandartDerslik(derslikId, derslikKod, derslikAd, derslikKapasite, projeksiyonVarMi);
            }

            if (!derslikAktifMi)
                derslik.PasifeAl();

            return new Rezervasyon(
                id: okuyucu.GetInt32("id"),
                derslikId: derslikId,
                talepEden: okuyucu.GetString("talep_eden"),
                etkinlikAdi: okuyucu.GetString("etkinlik_adi"),
                tarih: okuyucu.GetDateTime("tarih").Date,
                baslangicSaati: okuyucu.GetTimeSpan("baslangic_saati"),
                bitisSaati: okuyucu.GetTimeSpan("bitis_saati"),
                katilimciSayisi: okuyucu.GetInt32("katilimci_sayisi"),
                bilgisayarGerekliMi: okuyucu.GetBoolean("bilgisayar_gerekli_mi"),
                durum: (RezervasyonDurumu)okuyucu.GetInt32("durum"),
                derslik: derslik);
        }
    }
}