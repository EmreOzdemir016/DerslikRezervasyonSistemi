namespace DerslikRezervasyon.Entities
{
    public class StandartDerslik : Derslik
    {
        public bool ProjeksiyonVarMi { get; private set; }

        public override string DerslikTuru => "Standart Derslik";
        public override bool BilgisayarVarMi => false;

        public StandartDerslik(int id, string kod, string ad, int kapasite, bool projeksiyonVarMi = true, bool aktifMi = true)
            : base(id, kod, ad, kapasite, aktifMi)
        {
            ProjeksiyonVarMi = projeksiyonVarMi;
        }

        public void ProjeksiyonDurumunuGuncelle(bool projeksiyonVarMi)
        {
            ProjeksiyonVarMi = projeksiyonVarMi;
        }

        public override string BilgiOzeti()
        {
            string projeksiyonMetni = ProjeksiyonVarMi ? "Projeksiyon: Var" : "Projeksiyon: Yok";
            return $"{base.BilgiOzeti()} - {projeksiyonMetni}";
        }
    }
}