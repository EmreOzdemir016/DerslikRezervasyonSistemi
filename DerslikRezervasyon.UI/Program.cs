using System;
using System.Windows.Forms;
using DerslikRezervasyon.Entities;
using DerslikRezervasyonu.BLL;
using DerslikRezervasyonu.DAL;

namespace DerslikRezervasyon.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IDerslikDeposu derslikDeposu = new BellekDerslikDeposu();
            IRezervasyonDeposu rezervasyonDeposu = new BellekRezervasyonDeposu(derslikDeposu);

            DerslikYonetici derslikYonetici = new DerslikYonetici(derslikDeposu, rezervasyonDeposu);
            RezervasyonYonetici rezervasyonYonetici = new RezervasyonYonetici(rezervasyonDeposu, derslikDeposu);

            Application.Run(new Form1(derslikYonetici, rezervasyonYonetici));
        }
    }
}