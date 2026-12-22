using System;
using System.Collections.Generic;
using System.Linq;
using DerslikRezervasyon.Entities;

namespace DerslikRezervasyonu.DAL
{
    public class BellekRezervasyonDeposu : IRezervasyonDeposu
    {
        private readonly IDerslikDeposu _derslikDeposu;
        private readonly List<Rezervasyon> _rezervasyonlar;
        private int _sonrakiId;

        public BellekRezervasyonDeposu(IDerslikDeposu derslikDeposu)
        {
            _derslikDeposu = derslikDeposu ?? throw new ArgumentNullException(nameof(derslikDeposu));

            DateTime yarin = DateTime.Today.AddDays(1);
            DateTime oburGun = DateTime.Today.AddDays(2);

            _rezervasyonlar = new List<Rezervasyon>
            {
                new Rezervasyon(
                    id: 1,
                    derslikId: 4,
                    talepEden: "Dr. İsmail Burak Yavru",
                    etkinlikAdi: "NYP Uygulama Dersi",
                    tarih: yarin,
                    baslangicSaati: new TimeSpan(10, 0, 0),
                    bitisSaati: new TimeSpan(12, 0, 0),
                    katilimciSayisi: 30,
                    bilgisayarGerekliMi: true,
                    durum: RezervasyonDurumu.Aktif),

                new Rezervasyon(
                    id: 2,
                    derslikId: 1,
                    talepEden: "YBS Öğrenci Topluluğu",
                    etkinlikAdi: "Kariyer ve Staj Semineri",
                    tarih: yarin,
                    baslangicSaati: new TimeSpan(14, 0, 0),
                    bitisSaati: new TimeSpan(16, 0, 0),
                    katilimciSayisi: 50,
                    bilgisayarGerekliMi: false,
                    durum: RezervasyonDurumu.Aktif),

                new Rezervasyon(
                    id: 3,
                    derslikId: 2,
                    talepEden: "Bölüm Sekreterliği",
                    etkinlikAdi: "İstatistik Telafi Dersi",
                    tarih: oburGun,
                    baslangicSaati: new TimeSpan(9, 0, 0),
                    bitisSaati: new TimeSpan(11, 0, 0),
                    katilimciSayisi: 35,
                    bilgisayarGerekliMi: false,
                    durum: RezervasyonDurumu.Aktif),

                new Rezervasyon(
                    id: 4,
                    derslikId: 5,
                    talepEden: "Proje Çalışma Grubu",
                    etkinlikAdi: "SQL Veri Tabanı Atölyesi",
                    tarih: oburGun,
                    baslangicSaati: new TimeSpan(13, 0, 0),
                    bitisSaati: new TimeSpan(15, 0, 0),
                    katilimciSayisi: 20,
                    bilgisayarGerekliMi: true,
                    durum: RezervasyonDurumu.IptalEdildi)
            };

            foreach (Rezervasyon rezervasyon in _rezervasyonlar)
                DerslikBilgisiniBagla(rezervasyon);

            _sonrakiId = _rezervasyonlar.Max(r => r.Id) + 1;
        }

        public List<Rezervasyon> TumunuGetir()
        {
            foreach (Rezervasyon rezervasyon in _rezervasyonlar)
                DerslikBilgisiniBagla(rezervasyon);

            return _rezervasyonlar
                .OrderBy(r => r.Tarih)
                .ThenBy(r => r.BaslangicSaati)
                .ToList();
        }

        public Rezervasyon? IdIleGetir(int id)
        {
            Rezervasyon? rezervasyon = _rezervasyonlar.FirstOrDefault(r => r.Id == id);
            if (rezervasyon != null)
                DerslikBilgisiniBagla(rezervasyon);

            return rezervasyon;
        }

        public List<Rezervasyon> DersligeGoreGetir(int derslikId, DateTime tarih)
        {
            List<Rezervasyon> sonuc = _rezervasyonlar
                .Where(r => r.DerslikId == derslikId && r.Tarih.Date == tarih.Date)
                .OrderBy(r => r.BaslangicSaati)
                .ToList();

            foreach (Rezervasyon rezervasyon in sonuc)
                DerslikBilgisiniBagla(rezervasyon);

            return sonuc;
        }

        public List<Rezervasyon> Filtrele(
            int? derslikId = null,
            DateTime? tarih = null,
            RezervasyonDurumu? durum = null,
            string? aramaMetni = null)
        {
            IEnumerable<Rezervasyon> sorgu = TumunuGetir();

            if (derslikId.HasValue)
                sorgu = sorgu.Where(r => r.DerslikId == derslikId.Value);

            if (tarih.HasValue)
                sorgu = sorgu.Where(r => r.Tarih.Date == tarih.Value.Date);

            if (durum.HasValue)
                sorgu = sorgu.Where(r => r.Durum == durum.Value);

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                string aranan = aramaMetni.Trim();
                sorgu = sorgu.Where(r =>
                    r.TalepEden.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    r.EtkinlikAdi.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    (r.Derslik != null && (
                        r.Derslik.Kod.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                        r.Derslik.Ad.Contains(aranan, StringComparison.OrdinalIgnoreCase))));
            }

            return sorgu
                .OrderBy(r => r.Tarih)
                .ThenBy(r => r.BaslangicSaati)
                .ToList();
        }

        public int Ekle(Rezervasyon rezervasyon)
        {
            if (rezervasyon == null)
                throw new ArgumentNullException(nameof(rezervasyon));

            rezervasyon.Id = _sonrakiId++;
            DerslikBilgisiniBagla(rezervasyon);
            _rezervasyonlar.Add(rezervasyon);
            return rezervasyon.Id;
        }

        public void Guncelle(Rezervasyon rezervasyon)
        {
            if (rezervasyon == null)
                throw new ArgumentNullException(nameof(rezervasyon));

            int indeks = _rezervasyonlar.FindIndex(r => r.Id == rezervasyon.Id);
            if (indeks < 0)
                throw new InvalidOperationException("Güncellenecek rezervasyon bulunamadı.");

            DerslikBilgisiniBagla(rezervasyon);
            _rezervasyonlar[indeks] = rezervasyon;
        }

        public void DurumuGuncelle(int id, RezervasyonDurumu yeniDurum)
        {
            Rezervasyon? rezervasyon = _rezervasyonlar.FirstOrDefault(r => r.Id == id);
            if (rezervasyon == null)
                throw new InvalidOperationException("Durumu güncellenecek rezervasyon bulunamadı.");

            if (rezervasyon.Durum == yeniDurum)
                return;

            if (yeniDurum == RezervasyonDurumu.IptalEdildi)
                rezervasyon.IptalEt();
            else if (yeniDurum == RezervasyonDurumu.Tamamlandi)
                rezervasyon.Tamamla();
            else
                throw new InvalidOperationException("Geçersiz durum geçişi.");
        }

        private void DerslikBilgisiniBagla(Rezervasyon rezervasyon)
        {
            Derslik? derslik = _derslikDeposu.IdIleGetir(rezervasyon.DerslikId);
            if (derslik != null)
                rezervasyon.DerslikBagla(derslik);
        }
    }
}