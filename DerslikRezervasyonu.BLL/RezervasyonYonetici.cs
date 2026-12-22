using System;
using System.Collections.Generic;
using System.Linq;
using DerslikRezervasyon.Entities;

namespace DerslikRezervasyonu.BLL
{
    public class RezervasyonYonetici
    {
        private readonly IRezervasyonDeposu _rezervasyonDeposu;
        private readonly IDerslikDeposu _derslikDeposu;

        public RezervasyonYonetici(IRezervasyonDeposu rezervasyonDeposu, IDerslikDeposu derslikDeposu)
        {
            _rezervasyonDeposu = rezervasyonDeposu ?? throw new ArgumentNullException(nameof(rezervasyonDeposu));
            _derslikDeposu = derslikDeposu ?? throw new ArgumentNullException(nameof(derslikDeposu));
        }

        public List<Rezervasyon> TumRezervasyonlariGetir()
        {
            return _rezervasyonDeposu.TumunuGetir();
        }

        public Rezervasyon? IdIleGetir(int id)
        {
            return _rezervasyonDeposu.IdIleGetir(id);
        }

        public List<Rezervasyon> RezervasyonlariFiltrele(
            int? derslikId = null,
            DateTime? tarih = null,
            RezervasyonDurumu? durum = null,
            string? aramaMetni = null)
        {
            return _rezervasyonDeposu.Filtrele(derslikId, tarih, durum, aramaMetni);
        }

        public int RezervasyonOlustur(
            int derslikId,
            string talepEden,
            string etkinlikAdi,
            DateTime tarih,
            TimeSpan baslangicSaati,
            TimeSpan bitisSaati,
            int katilimciSayisi,
            bool bilgisayarGerekliMi)
        {
            Derslik derslik = KurallariKontrolEt(
                derslikId,
                tarih,
                baslangicSaati,
                bitisSaati,
                katilimciSayisi,
                bilgisayarGerekliMi);

            Rezervasyon yeniRezervasyon = new Rezervasyon(
                id: 0,
                derslikId: derslikId,
                talepEden: talepEden,
                etkinlikAdi: etkinlikAdi,
                tarih: tarih,
                baslangicSaati: baslangicSaati,
                bitisSaati: bitisSaati,
                katilimciSayisi: katilimciSayisi,
                bilgisayarGerekliMi: bilgisayarGerekliMi,
                durum: RezervasyonDurumu.Aktif,
                derslik: derslik);

            return _rezervasyonDeposu.Ekle(yeniRezervasyon);
        }

        public void RezervasyonGuncelle(
            int id,
            int derslikId,
            string talepEden,
            string etkinlikAdi,
            DateTime tarih,
            TimeSpan baslangicSaati,
            TimeSpan bitisSaati,
            int katilimciSayisi,
            bool bilgisayarGerekliMi)
        {
            Rezervasyon? mevcut = _rezervasyonDeposu.IdIleGetir(id);
            if (mevcut == null)
                throw new InvalidOperationException("Güncellenecek rezervasyon bulunamadı.");

            if (mevcut.Durum != RezervasyonDurumu.Aktif)
                throw new InvalidOperationException("Yalnızca aktif durumdaki rezervasyonlar güncellenebilir.");

            Derslik derslik = KurallariKontrolEt(
                derslikId,
                tarih,
                baslangicSaati,
                bitisSaati,
                katilimciSayisi,
                bilgisayarGerekliMi,
                haricRezervasyonId: id);

            mevcut.BilgileriGuncelle(
                derslikId,
                talepEden,
                etkinlikAdi,
                tarih,
                baslangicSaati,
                bitisSaati,
                katilimciSayisi,
                bilgisayarGerekliMi);

            mevcut.DerslikBagla(derslik);
            _rezervasyonDeposu.Guncelle(mevcut);
        }

        public void RezervasyonIptalEt(int id)
        {
            Rezervasyon? mevcut = _rezervasyonDeposu.IdIleGetir(id);
            if (mevcut == null)
                throw new InvalidOperationException("İptal edilecek rezervasyon bulunamadı.");

            mevcut.IptalEt();
            _rezervasyonDeposu.DurumuGuncelle(id, RezervasyonDurumu.IptalEdildi);
        }

        public void RezervasyonTamamla(int id)
        {
            Rezervasyon? mevcut = _rezervasyonDeposu.IdIleGetir(id);
            if (mevcut == null)
                throw new InvalidOperationException("Tamamlanacak rezervasyon bulunamadı.");

            mevcut.Tamamla();
            _rezervasyonDeposu.DurumuGuncelle(id, RezervasyonDurumu.Tamamlandi);
        }

        public List<Derslik> UygunDerslikleriBul(
            DateTime tarih,
            TimeSpan baslangicSaati,
            TimeSpan bitisSaati,
            int katilimciSayisi,
            bool bilgisayarGerekliMi,
            int? haricRezervasyonId = null)
        {
            if (bitisSaati <= baslangicSaati)
                throw new ArgumentException("Bitiş saati başlangıç saatinden sonra olmalıdır.");

            if (katilimciSayisi <= 0)
                throw new ArgumentException("Katılımcı sayısı 0'dan büyük olmalıdır.");

            List<Derslik> aktifDerslikler = _derslikDeposu.TumunuGetir(sadeceAktifler: true);
            List<Derslik> uygunDerslikler = new List<Derslik>();

            foreach (Derslik derslik in aktifDerslikler)
            {
                if (katilimciSayisi > derslik.Kapasite)
                    continue;

                if (bilgisayarGerekliMi)
                {
                    if (!derslik.BilgisayarVarMi)
                        continue;

                    if (derslik is BilgisayarLaboratuvari lab && katilimciSayisi > lab.BilgisayarSayisi)
                        continue;
                }

                List<Rezervasyon> gunlukKayitlar = _rezervasyonDeposu.DersligeGoreGetir(derslik.Id, tarih);
                bool cakismaVar = gunlukKayitlar.Any(r =>
                    (!haricRezervasyonId.HasValue || r.Id != haricRezervasyonId.Value) &&
                    r.SaatAraligiCakisiyorMu(tarih, baslangicSaati, bitisSaati));

                if (!cakismaVar)
                    uygunDerslikler.Add(derslik);
            }

            return uygunDerslikler;
        }

        private Derslik KurallariKontrolEt(
            int derslikId,
            DateTime tarih,
            TimeSpan baslangicSaati,
            TimeSpan bitisSaati,
            int katilimciSayisi,
            bool bilgisayarGerekliMi,
            int? haricRezervasyonId = null)
        {
            if (bitisSaati <= baslangicSaati)
                throw new ArgumentException("Bitiş saati başlangıç saatinden sonra olmalıdır.");

            if (katilimciSayisi <= 0)
                throw new ArgumentException("Katılımcı sayısı 0'dan büyük olmalıdır.");

            DateTime simdi = DateTime.Now;
            if (tarih.Date < simdi.Date || (tarih.Date == simdi.Date && baslangicSaati < simdi.TimeOfDay))
                throw new InvalidOperationException("Geçmiş tarih veya saat için rezervasyon yapılamaz.");

            Derslik? derslik = _derslikDeposu.IdIleGetir(derslikId);
            if (derslik == null)
                throw new InvalidOperationException("Seçilen derslik bulunamadı.");

            if (!derslik.AktifMi)
                throw new InvalidOperationException($"'{derslik.Kod}' kodlu derslik pasif durumda olduğu için rezervasyon yapılamaz.");

            if (katilimciSayisi > derslik.Kapasite)
                throw new InvalidOperationException($"Katılımcı sayısı ({katilimciSayisi}), derslik kapasitesini ({derslik.Kapasite}) aşıyor.");

            if (bilgisayarGerekliMi)
            {
                if (!derslik.BilgisayarVarMi)
                    throw new InvalidOperationException("Bilgisayar gerektiren etkinlikler için yalnızca bilgisayar laboratuvarı seçilebilir.");

                if (derslik is BilgisayarLaboratuvari lab && katilimciSayisi > lab.BilgisayarSayisi)
                    throw new InvalidOperationException($"Katılımcı sayısı ({katilimciSayisi}), laboratuvardaki bilgisayar sayısından ({lab.BilgisayarSayisi}) fazla olamaz.");
            }

            List<Rezervasyon> gunlukRezervasyonlar = _rezervasyonDeposu.DersligeGoreGetir(derslikId, tarih);
            Rezervasyon? cakisan = gunlukRezervasyonlar.FirstOrDefault(r =>
                (!haricRezervasyonId.HasValue || r.Id != haricRezervasyonId.Value) &&
                r.SaatAraligiCakisiyorMu(tarih, baslangicSaati, bitisSaati));

            if (cakisan != null)
            {
                throw new InvalidOperationException(
                    $"Seçilen derslik {cakisan.BaslangicSaati:hh\\:mm} - {cakisan.BitisSaati:hh\\:mm} saatleri arasında '{cakisan.EtkinlikAdi}' etkinliği için zaten rezerve edilmiş.");
            }

            return derslik;
        }
    }
}