using System;

namespace DerslikRezervasyon.Entities
{
    public abstract class Derslik
    {
        public int Id { get; set; }
        public string Kod { get; private set; }
        public string Ad { get; private set; }
        public int Kapasite { get; private set; }
        public bool AktifMi { get; private set; }

        // Alt sınıfların kendi türünü ve bilgisayar desteğini belirlemesi için soyut özellikler
        public abstract string DerslikTuru { get; }
        public abstract bool BilgisayarVarMi { get; }

        protected Derslik(int id, string kod, string ad, int kapasite, bool aktifMi = true)
        {
            if (string.IsNullOrWhiteSpace(kod))
                throw new ArgumentException("Derslik kodu boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Derslik adı boş bırakılamaz.");

            if (kapasite <= 0)
                throw new ArgumentException("Derslik kapasitesi 0'dan büyük olmalıdır.");

            Id = id;
            Kod = kod.Trim();
            Ad = ad.Trim();
            Kapasite = kapasite;
            AktifMi = aktifMi;
        }

        public void BilgileriGuncelle(string kod, string ad, int kapasite)
        {
            if (string.IsNullOrWhiteSpace(kod))
                throw new ArgumentException("Derslik kodu boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Derslik adı boş bırakılamaz.");

            if (kapasite <= 0)
                throw new ArgumentException("Derslik kapasitesi 0'dan büyük olmalıdır.");

            Kod = kod.Trim();
            Ad = ad.Trim();
            Kapasite = kapasite;
        }

        public void PasifeAl()
        {
            AktifMi = false;
        }

        public void AktifEt()
        {
            AktifMi = true;
        }

        // Çok biçimlilik (Polymorphism): Alt sınıflar kendi özet bilgisini özelleştirebilir
        public virtual string BilgiOzeti()
        {
            return $"{Kod} - {Ad} ({DerslikTuru}, Kapasite: {Kapasite})";
        }

        public override string ToString()
        {
            return BilgiOzeti();
        }
    }
}