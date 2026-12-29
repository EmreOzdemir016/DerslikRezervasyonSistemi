using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace DerslikRezervasyonu.DAL
{
    public class MySqlVeritabani
    {
        private readonly string _baglantiCumlesi;

        public MySqlVeritabani(string? ayarDosyasiYolu = null)
        {
            string dosyaYolu = ayarDosyasiYolu ?? Path.Combine(AppContext.BaseDirectory, "dbconfig.json");

            if (!File.Exists(dosyaYolu))
            {
                throw new FileNotFoundException(
                    "Veritabanı ayar dosyası (dbconfig.json) bulunamadı. " +
                    "DerslikRezervasyon.UI içindeki dbconfig.example.json dosyasını kopyalayıp kendi bilgilerinizle 'dbconfig.json' olarak kaydedin.",
                    dosyaYolu);
            }

            string json = File.ReadAllText(dosyaYolu);
            BaglantiAyarlari? ayar = JsonSerializer.Deserialize<BaglantiAyarlari>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (ayar == null
                || string.IsNullOrWhiteSpace(ayar.Server)
                || string.IsNullOrWhiteSpace(ayar.Database)
                || string.IsNullOrWhiteSpace(ayar.UserId))
            {
                throw new InvalidOperationException("dbconfig.json içindeki veritabanı bağlantı bilgileri eksik veya geçersiz.");
            }

            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder
            {
                Server = ayar.Server.Trim(),
                Port = ayar.Port > 0 ? ayar.Port : 30306u,
                Database = ayar.Database.Trim(),
                UserID = ayar.UserId.Trim(),
                Password = ayar.Password ?? string.Empty,
                SslMode = MySqlSslMode.Preferred,
                ConnectionTimeout = 10
            };

            builder["Charset"] = "utf8mb4";
            _baglantiCumlesi = builder.ConnectionString;
        }

        public MySqlConnection BaglantiAc()
        {
            MySqlConnection baglanti = new MySqlConnection(_baglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }

        public void VeritabaniniHazirla()
        {
            using MySqlConnection baglanti = BaglantiAc();

            const string dersliklerTabloSql = @"
                CREATE TABLE IF NOT EXISTS derslikler (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    kod VARCHAR(30) NOT NULL UNIQUE,
                    ad VARCHAR(120) NOT NULL,
                    tur VARCHAR(30) NOT NULL,
                    kapasite INT NOT NULL,
                    projeksiyon_var_mi TINYINT(1) NULL,
                    bilgisayar_sayisi INT NULL,
                    aktif_mi TINYINT(1) NOT NULL DEFAULT 1
                ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";

            using (MySqlCommand cmdDerslik = new MySqlCommand(dersliklerTabloSql, baglanti))
            {
                cmdDerslik.ExecuteNonQuery();
            }

            const string rezervasyonlarTabloSql = @"
                CREATE TABLE IF NOT EXISTS rezervasyonlar (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    derslik_id INT NOT NULL,
                    talep_eden VARCHAR(120) NOT NULL,
                    etkinlik_adi VARCHAR(150) NOT NULL,
                    tarih DATE NOT NULL,
                    baslangic_saati TIME NOT NULL,
                    bitis_saati TIME NOT NULL,
                    katilimci_sayisi INT NOT NULL,
                    bilgisayar_gerekli_mi TINYINT(1) NOT NULL DEFAULT 0,
                    durum INT NOT NULL DEFAULT 1,
                    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    CONSTRAINT fk_rezervasyon_derslik
                        FOREIGN KEY (derslik_id) REFERENCES derslikler(id)
                        ON DELETE RESTRICT
                        ON UPDATE CASCADE
                ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";

            using (MySqlCommand cmdRezervasyon = new MySqlCommand(rezervasyonlarTabloSql, baglanti))
            {
                cmdRezervasyon.ExecuteNonQuery();
            }

            OrnekDerslikleriEkleEgerBossa(baglanti);
        }

        private static void OrnekDerslikleriEkleEgerBossa(MySqlConnection baglanti)
        {
            using MySqlCommand sayimKomutu = new MySqlCommand("SELECT COUNT(*) FROM derslikler;", baglanti);
            int mevcutSayi = Convert.ToInt32(sayimKomutu.ExecuteScalar());
            if (mevcutSayi > 0)
                return;

            const string ornekSql = @"
                INSERT INTO derslikler (kod, ad, tur, kapasite, projeksiyon_var_mi, bilgisayar_sayisi, aktif_mi)
                VALUES
                    ('D-101', 'Zemin Kat Amfi 1', 'Standart', 60, 1, NULL, 1),
                    ('D-204', 'YBS Derslik 204', 'Standart', 40, 1, NULL, 1),
                    ('D-205', 'Seminer Salonu', 'Standart', 25, 0, NULL, 1),
                    ('LAB-1', 'YBS Bilgisayar Lab 1', 'Laboratuvar', 35, NULL, 35, 1),
                    ('LAB-2', 'Yazılım Geliştirme Lab 2', 'Laboratuvar', 28, NULL, 28, 1);";

            using MySqlCommand ekleKomutu = new MySqlCommand(ornekSql, baglanti);
            ekleKomutu.ExecuteNonQuery();
        }

        private sealed class BaglantiAyarlari
        {
            public string Server { get; set; } = string.Empty;
            public uint Port { get; set; } = 30306;
            public string Database { get; set; } = string.Empty;
            public string UserId { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }
    }
}