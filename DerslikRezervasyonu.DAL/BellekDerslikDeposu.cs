using System;
using System.Collections.Generic;
using System.Linq;
using DerslikRezervasyon.Entities;

namespace DerslikRezervasyonu.DAL
{
    public class BellekDerslikDeposu : IDerslikDeposu
    {
        private readonly List<Derslik> _derslikler;
        private int _sonrakiId;

        public BellekDerslikDeposu()
        {
            _derslikler = new List<Derslik>
            {
                new StandartDerslik(1, "D-101", "Zemin Kat Amfi 1", 60, projeksiyonVarMi: true),
                new StandartDerslik(2, "D-204", "YBS Derslik 204", 40, projeksiyonVarMi: true),
                new StandartDerslik(3, "D-205", "Seminer Salonu", 25, projeksiyonVarMi: false),
                new BilgisayarLaboratuvari(4, "LAB-1", "YBS Bilgisayar Lab 1", 35, bilgisayarSayisi: 35),
                new BilgisayarLaboratuvari(5, "LAB-2", "Yazılım Geliştirme Lab 2", 28, bilgisayarSayisi: 28)
            };

            _sonrakiId = _derslikler.Max(d => d.Id) + 1;
        }

        public List<Derslik> TumunuGetir(bool sadeceAktifler = false)
        {
            if (sadeceAktifler)
                return _derslikler.Where(d => d.AktifMi).ToList();

            return _derslikler.ToList();
        }

        public Derslik? IdIleGetir(int id)
        {
            return _derslikler.FirstOrDefault(d => d.Id == id);
        }

        public Derslik? KodIleGetir(string kod)
        {
            if (string.IsNullOrWhiteSpace(kod))
                return null;

            string arananKod = kod.Trim();
            return _derslikler.FirstOrDefault(d =>
                string.Equals(d.Kod, arananKod, StringComparison.OrdinalIgnoreCase));
        }

        public int Ekle(Derslik derslik)
        {
            if (derslik == null)
                throw new ArgumentNullException(nameof(derslik));

            derslik.Id = _sonrakiId++;
            _derslikler.Add(derslik);
            return derslik.Id;
        }

        public void Guncelle(Derslik derslik)
        {
            if (derslik == null)
                throw new ArgumentNullException(nameof(derslik));

            int indeks = _derslikler.FindIndex(d => d.Id == derslik.Id);
            if (indeks < 0)
                throw new InvalidOperationException("Güncellenecek derslik bulunamadı.");

            _derslikler[indeks] = derslik;
        }

        public void PasifeAl(int id)
        {
            Derslik? derslik = IdIleGetir(id);
            if (derslik == null)
                throw new InvalidOperationException("Pasife alınacak derslik bulunamadı.");

            derslik.PasifeAl();
        }
    }
}