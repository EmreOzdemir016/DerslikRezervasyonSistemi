using System;
using System.Collections.Generic;
using System.Linq;
using DerslikRezervasyon.Entities;

namespace DerslikRezervasyonu.BLL
{
    public class DerslikYonetici
    {
        private readonly IDerslikDeposu _derslikDeposu;
        private readonly IRezervasyonDeposu _rezervasyonDeposu;

        public DerslikYonetici(IDerslikDeposu derslikDeposu, IRezervasyonDeposu rezervasyonDeposu)
        {
            _derslikDeposu = derslikDeposu ?? throw new ArgumentNullException(nameof(derslikDeposu));
            _rezervasyonDeposu = rezervasyonDeposu ?? throw new ArgumentNullException(nameof(rezervasyonDeposu));
        }

        public List<Derslik> TumDerslikleriGetir(bool sadeceAktifler = false)
        {
            return _derslikDeposu.TumunuGetir(sadeceAktifler);
        }

        public Derslik? IdIleGetir(int id)
        {
            return _derslikDeposu.IdIleGetir(id);
        }

        public int StandartDerslikEkle(string kod, string ad, int kapasite, bool projeksiyonVarMi)
        {
            KodBenzersizMiKontrolEt(kod);

            StandartDerslik yeniDerslik = new StandartDerslik(0, kod, ad, kapasite, projeksiyonVarMi);
            return _derslikDeposu.Ekle(yeniDerslik);
        }

        public int BilgisayarLaboratuvariEkle(string kod, string ad, int kapasite, int bilgisayarSayisi)
        {
            KodBenzersizMiKontrolEt(kod);

            if (bilgisayarSayisi > kapasite)
                throw new ArgumentException("Bilgisayar sayısı derslik kapasitesinden fazla olamaz.");

            BilgisayarLaboratuvari yeniLab = new BilgisayarLaboratuvari(0, kod, ad, kapasite, bilgisayarSayisi);
            return _derslikDeposu.Ekle(yeniLab);
        }

        public void DerslikGuncelle(
            int id,
            string kod,
            string ad,
            int kapasite,
            bool? projeksiyonVarMi = null,
            int? bilgisayarSayisi = null)
        {
            Derslik? mevcut = _derslikDeposu.IdIleGetir(id);
            if (mevcut == null)
                throw new InvalidOperationException("Güncellenecek derslik bulunamadı.");

            KodBenzersizMiKontrolEt(kod, haricId: id);

            if (mevcut is BilgisayarLaboratuvari && bilgisayarSayisi.HasValue)
            {
                if (bilgisayarSayisi.Value <= 0)
                    throw new ArgumentException("Bilgisayar sayısı 0'dan büyük olmalıdır.");

                if (bilgisayarSayisi.Value > kapasite)
                    throw new ArgumentException("Bilgisayar sayısı derslik kapasitesinden fazla olamaz.");
            }

            mevcut.BilgileriGuncelle(kod, ad, kapasite);

            if (mevcut is StandartDerslik standart && projeksiyonVarMi.HasValue)
                standart.ProjeksiyonDurumunuGuncelle(projeksiyonVarMi.Value);
            else if (mevcut is BilgisayarLaboratuvari lab && bilgisayarSayisi.HasValue)
                lab.BilgisayarSayisiniGuncelle(bilgisayarSayisi.Value);

            _derslikDeposu.Guncelle(mevcut);
        }

        public void DersligiPasifeAl(int id)
        {
            Derslik? mevcut = _derslikDeposu.IdIleGetir(id);
            if (mevcut == null)
                throw new InvalidOperationException("Pasife alınacak derslik bulunamadı.");

            if (!mevcut.AktifMi)
                throw new InvalidOperationException("Bu derslik zaten pasif durumda.");

            bool aktifRezervasyonVar = _rezervasyonDeposu
                .Filtrele(derslikId: id, durum: RezervasyonDurumu.Aktif)
                .Any(r => r.Tarih.Date >= DateTime.Today);

            if (aktifRezervasyonVar)
                throw new InvalidOperationException("Bu dersliğe ait güncel veya ileri tarihli aktif rezervasyon bulunduğu için pasife alınamaz. Önce ilgili rezervasyonları iptal edin.");

            _derslikDeposu.PasifeAl(id);
        }

        public void DersligiAktifEt(int id)
        {
            Derslik? mevcut = _derslikDeposu.IdIleGetir(id);
            if (mevcut == null)
                throw new InvalidOperationException("Aktif edilecek derslik bulunamadı.");

            if (mevcut.AktifMi)
                throw new InvalidOperationException("Bu derslik zaten aktif durumda.");

            mevcut.AktifEt();
            _derslikDeposu.Guncelle(mevcut);
        }

        private void KodBenzersizMiKontrolEt(string kod, int? haricId = null)
        {
            if (string.IsNullOrWhiteSpace(kod))
                throw new ArgumentException("Derslik kodu boş bırakılamaz.");

            Derslik? ayniKodlu = _derslikDeposu.KodIleGetir(kod);
            if (ayniKodlu != null && (!haricId.HasValue || ayniKodlu.Id != haricId.Value))
                throw new InvalidOperationException($"'{kod.Trim()}' kodlu başka bir derslik zaten kayıtlı.");
        }
    }
}