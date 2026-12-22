using System;

namespace DerslikRezervasyon.Entities
{
    public class Rezervasyon
    {
        public int Id { get; set; }
        public int DerslikId { get; private set; }
        public Derslik? Derslik { get; private set; }
        public string TalepEden { get; private set; }
        public string EtkinlikAdi { get; private set; }
        public DateTime Tarih { get; private set; }
        public TimeSpan BaslangicSaati { get; private set; }
        public TimeSpan BitisSaati { get; private set; }
        public int KatilimciSayisi { get; private set; }
        public bool BilgisayarGerekliMi { get; private set; }
        public RezervasyonDurumu Durum { get; private set; }
        public DateTime OlusturmaTarihi { get; private set; }

        public Rezervasyon(
            int id,
            int derslikId,
            string talepEden,
            string etkinlikAdi,
            DateTime tarih,
            TimeSpan baslangicSaati,
            TimeSpan bitisSaati,
            int katilimciSayisi,
            bool bilgisayarGerekliMi,
            RezervasyonDurumu durum = RezervasyonDurumu.Aktif,
            DateTime? olusturmaTarihi = null,
            Derslik? derslik = null)
        {
            AlanlariDogrula(derslikId, talepEden, etkinlikAdi, baslangicSaati, bitisSaati, katilimciSayisi);

            Id = id;
            DerslikId = derslikId;
            Derslik = derslik;
            TalepEden = talepEden.Trim();
            EtkinlikAdi = etkinlikAdi.Trim();
            Tarih = tarih.Date;
            BaslangicSaati = baslangicSaati;
            BitisSaati = bitisSaati;
            KatilimciSayisi = katilimciSayisi;
            BilgisayarGerekliMi = bilgisayarGerekliMi;
            Durum = durum;
            OlusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
        }

        public void DerslikBagla(Derslik derslik)
        {
            if (derslik == null)
                throw new ArgumentNullException(nameof(derslik));

            Derslik = derslik;
            DerslikId = derslik.Id;
        }

        public void BilgileriGuncelle(
            int derslikId,
            string talepEden,
            string etkinlikAdi,
            DateTime tarih,
            TimeSpan baslangicSaati,
            TimeSpan bitisSaati,
            int katilimciSayisi,
            bool bilgisayarGerekliMi)
        {
            if (Durum != RezervasyonDurumu.Aktif)
                throw new InvalidOperationException("Yalnızca aktif durumdaki rezervasyonlar güncellenebilir.");

            AlanlariDogrula(derslikId, talepEden, etkinlikAdi, baslangicSaati, bitisSaati, katilimciSayisi);

            if (DerslikId != derslikId)
                Derslik = null;

            DerslikId = derslikId;
            TalepEden = talepEden.Trim();
            EtkinlikAdi = etkinlikAdi.Trim();
            Tarih = tarih.Date;
            BaslangicSaati = baslangicSaati;
            BitisSaati = bitisSaati;
            KatilimciSayisi = katilimciSayisi;
            BilgisayarGerekliMi = bilgisayarGerekliMi;
        }

        public void IptalEt()
        {
            if (Durum != RezervasyonDurumu.Aktif)
                throw new InvalidOperationException("Yalnızca aktif durumdaki bir rezervasyon iptal edilebilir.");

            Durum = RezervasyonDurumu.IptalEdildi;
        }

        public void Tamamla()
        {
            if (Durum != RezervasyonDurumu.Aktif)
                throw new InvalidOperationException("Yalnızca aktif durumdaki bir rezervasyon tamamlanabilir.");

            Durum = RezervasyonDurumu.Tamamlandi;
        }

        public bool SaatAraligiCakisiyorMu(DateTime tarih, TimeSpan baslangicSaati, TimeSpan bitisSaati)
        {
            if (Durum != RezervasyonDurumu.Aktif)
                return false;

            return Tarih.Date == tarih.Date
                && BaslangicSaati < bitisSaati
                && BitisSaati > baslangicSaati;
        }

        private static void AlanlariDogrula(
            int derslikId,
            string talepEden,
            string etkinlikAdi,
            TimeSpan baslangicSaati,
            TimeSpan bitisSaati,
            int katilimciSayisi)
        {
            if (derslikId <= 0)
                throw new ArgumentException("Geçerli bir derslik seçilmelidir.");

            if (string.IsNullOrWhiteSpace(talepEden))
                throw new ArgumentException("Talep eden kişi veya birim boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(etkinlikAdi))
                throw new ArgumentException("Ders veya etkinlik adı boş bırakılamaz.");

            if (bitisSaati <= baslangicSaati)
                throw new ArgumentException("Bitiş saati başlangıç saatinden sonra olmalıdır.");

            if (katilimciSayisi <= 0)
                throw new ArgumentException("Katılımcı sayısı 0'dan büyük olmalıdır.");
        }
    }
}