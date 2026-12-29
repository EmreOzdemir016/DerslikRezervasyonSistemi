using System;
using System.Windows.Forms;
using DerslikRezervasyon.Entities;
using DerslikRezervasyonu.BLL;
using DerslikRezervasyonu.DAL;
using MySqlConnector;

namespace DerslikRezervasyon.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                MySqlVeritabani veritabani = new MySqlVeritabani();
                veritabani.VeritabaniniHazirla();

                IDerslikDeposu derslikDeposu = new MySqlDerslikDeposu(veritabani);
                IRezervasyonDeposu rezervasyonDeposu = new MySqlRezervasyonDeposu(veritabani);

                DerslikYonetici derslikYonetici = new DerslikYonetici(derslikDeposu, rezervasyonDeposu);
                RezervasyonYonetici rezervasyonYonetici = new RezervasyonYonetici(rezervasyonDeposu, derslikDeposu);

                Application.Run(new Form1(derslikYonetici, rezervasyonYonetici));
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"MySQL baðlantý hatasý ({ex.Number}): {ex.Message}\n\n" +
                    "Fakülte dýþýndaysanýz Check Point VPN (vpn.uludag.edu.tr) baðlantýnýzýn açýk olduðundan ve dbconfig.json bilgilerinin doðru olduðundan emin olun.",
                    "Veritabaný Baðlantý Hatasý",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Uygulama baþlatýlýrken bir hata oluþtu:\n\n{ex.Message}",
                    "Baþlatma Hatasý",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}