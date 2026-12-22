using System.Collections.Generic;

namespace DerslikRezervasyon.Entities
{
    public interface IDerslikDeposu
    {
        List<Derslik> TumunuGetir(bool sadeceAktifler = false);
        Derslik? IdIleGetir(int id);
        Derslik? KodIleGetir(string kod);
        int Ekle(Derslik derslik);
        void Guncelle(Derslik derslik);
        void PasifeAl(int id);
    }
}