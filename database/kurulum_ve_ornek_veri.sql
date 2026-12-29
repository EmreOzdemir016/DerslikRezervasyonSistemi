-- =====================================================================
-- Derslik Rezervasyon Sistemi - Veritabani Kurulum ve Ornek Veri Betigi
-- Hedef DBMS: MySQL 8.0+ (utf8mb4)
-- Kullanim: Hedef veritabaninizi secip bu betigi calistirin.
-- Ornek: USE veritabani_adiniz;
-- =====================================================================

SET NAMES utf8mb4;

-- ---------------------------------------------------------------------
-- 1. Tablo Kurulumlari
-- ---------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS derslikler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kod VARCHAR(30) NOT NULL UNIQUE,
    ad VARCHAR(120) NOT NULL,
    tur VARCHAR(30) NOT NULL,
    kapasite INT NOT NULL,
    projeksiyon_var_mi TINYINT(1) NULL,
    bilgisayar_sayisi INT NULL,
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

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
) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- 2. Ornek Derslik Verileri
-- (kod alani UNIQUE oldugu icin INSERT IGNORE ile tekrar calistirilabilir)
-- ---------------------------------------------------------------------

INSERT IGNORE INTO derslikler (kod, ad, tur, kapasite, projeksiyon_var_mi, bilgisayar_sayisi, aktif_mi)
VALUES
    ('D-101', 'Zemin Kat Amfi 1', 'Standart', 60, 1, NULL, 1),
    ('D-204', 'YBS Derslik 204', 'Standart', 40, 1, NULL, 1),
    ('D-205', 'Seminer Salonu', 'Standart', 25, 0, NULL, 1),
    ('LAB-1', 'YBS Bilgisayar Lab 1', 'Laboratuvar', 35, NULL, 35, 1),
    ('LAB-2', 'Yazılım Geliştirme Lab 2', 'Laboratuvar', 28, NULL, 28, 1);

-- ---------------------------------------------------------------------
-- 3. Ornek Rezervasyon Verileri (Kurgusal)
-- Not: Cift kayit olusmamasi icin rezervasyon tablosu bosken bir kez
-- calistirilmasi onerilir. durum = 1 (varsayilan aktif/bekleyen durum).
-- ---------------------------------------------------------------------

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
VALUES
    (
        (SELECT id FROM derslikler WHERE kod = 'LAB-1' LIMIT 1),
        'Öğr. Gör. Örnek Eğitmen 1',
        'Algoritma ve Programlama Uygulaması',
        DATE_ADD(CURDATE(), INTERVAL 1 DAY),
        '09:00:00',
        '11:00:00',
        25,
        1,
        1
    ),
    (
        (SELECT id FROM derslikler WHERE kod = 'D-101' LIMIT 1),
        'YBS Etkinlik Koordinatörü',
        'Veri Modelleme ve Tasarım Semineri',
        DATE_ADD(CURDATE(), INTERVAL 1 DAY),
        '13:00:00',
        '15:00:00',
        48,
        0,
        1
    ),
    (
        (SELECT id FROM derslikler WHERE kod = 'D-204' LIMIT 1),
        'Örnek Araştırma Ekibi',
        'İş Zekası Çalıştayı',
        DATE_ADD(CURDATE(), INTERVAL 2 DAY),
        '10:00:00',
        '12:00:00',
        32,
        0,
        1
    ),
    (
        (SELECT id FROM derslikler WHERE kod = 'LAB-2' LIMIT 1),
        'Örnek Öğrenci Topluluğu',
        'İleri Çözümleme Atölyesi',
        DATE_ADD(CURDATE(), INTERVAL 3 DAY),
        '14:00:00',
        '16:00:00',
        20,
        1,
        1
    );