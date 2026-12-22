using System;

namespace DerslikRezervasyon.Entities
{
    public class BilgisayarLaboratuvari : Derslik
    {
        public int BilgisayarSayisi { get; private set; }

        public override string DerslikTuru => "Bilgisayar Laboratuvarı";
        public override bool BilgisayarVarMi => true;

        public BilgisayarLaboratuvari(int id, string kod, string ad, int kapasite, int bilgisayarSayisi, bool aktifMi = true)
            : base(id, kod, ad, kapasite, aktifMi)
        {
            if (bilgisayarSayisi <= 0)
                throw new ArgumentException("Bilgisayar sayısı 0'dan büyük olmalıdır.");

            BilgisayarSayisi = bilgisayarSayisi;
        }

        public void BilgisayarSayisiniGuncelle(int bilgisayarSayisi)
        {
            if (bilgisayarSayisi <= 0)
                throw new ArgumentException("Bilgisayar sayısı 0'dan büyük olmalıdır.");

            BilgisayarSayisi = bilgisayarSayisi;
        }

        public override string BilgiOzeti()
        {
            return $"{base.BilgiOzeti()} - Bilgisayar: {BilgisayarSayisi}";
        }
    }
}