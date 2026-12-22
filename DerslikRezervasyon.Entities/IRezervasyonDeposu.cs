using System;
using System.Collections.Generic;

namespace DerslikRezervasyon.Entities
{
    public interface IRezervasyonDeposu
    {
        List<Rezervasyon> TumunuGetir();
        Rezervasyon? IdIleGetir(int id);
        List<Rezervasyon> DersligeGoreGetir(int derslikId, DateTime tarih);
        List<Rezervasyon> Filtrele(
            int? derslikId = null,
            DateTime? tarih = null,
            RezervasyonDurumu? durum = null,
            string? aramaMetni = null);
        int Ekle(Rezervasyon rezervasyon);
        void Guncelle(Rezervasyon rezervasyon);
        void DurumuGuncelle(int id, RezervasyonDurumu yeniDurum);
    }
}