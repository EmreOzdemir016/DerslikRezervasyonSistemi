using System;
using System.Drawing;
using System.Windows.Forms;
using DerslikRezervasyonu.BLL;

namespace DerslikRezervasyon.UI
{
    public partial class Form1 : Form
    {
        private readonly DerslikYonetici _derslikYonetici;
        private readonly RezervasyonYonetici _rezervasyonYonetici;
        private TabControl _anaSekmeler = null!;
        private TabPage _rezervasyonSekmesi = null!;
        private TabPage _derslikSekmesi = null!;
        private RezervasyonYonetimPaneli _rezervasyonPaneli = null!;
        private DerslikYonetimPaneli _derslikPaneli = null!;
        private ToolStripStatusLabel _durumEtiketi = null!;

        public Form1(DerslikYonetici derslikYonetici, RezervasyonYonetici rezervasyonYonetici)
        {
            _derslikYonetici = derslikYonetici ?? throw new ArgumentNullException(nameof(derslikYonetici));
            _rezervasyonYonetici = rezervasyonYonetici ?? throw new ArgumentNullException(nameof(rezervasyonYonetici));

            InitializeComponent();
            AnaIskeletiKur();
            DurumCubugunuGuncelle();
        }

        private void AnaIskeletiKur()
        {
            Text = "Derslik Rezervasyon Sistemi";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 680);
            Size = new Size(1220, 740);
            Font = new Font("Segoe UI", 9.5f);

            _anaSekmeler = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(14, 6)
            };

            _rezervasyonSekmesi = new TabPage("Rezervasyon Ýþlemleri")
            {
                Padding = new Padding(8)
            };

            _derslikSekmesi = new TabPage("Derslik Yönetimi")
            {
                Padding = new Padding(8)
            };

            _rezervasyonPaneli = new RezervasyonYonetimPaneli(
                _rezervasyonYonetici,
                _derslikYonetici,
                DurumCubugunuGuncelle);
            _rezervasyonSekmesi.Controls.Add(_rezervasyonPaneli);

            _derslikPaneli = new DerslikYonetimPaneli(
                _derslikYonetici,
                DersliklerDegisti);
            _derslikSekmesi.Controls.Add(_derslikPaneli);

            _anaSekmeler.TabPages.Add(_rezervasyonSekmesi);
            _anaSekmeler.TabPages.Add(_derslikSekmesi);
            _anaSekmeler.SelectedIndexChanged += (s, e) =>
            {
                if (_anaSekmeler.SelectedTab == _derslikSekmesi)
                    _derslikPaneli.ListeyiYenile();
                else if (_anaSekmeler.SelectedTab == _rezervasyonSekmesi)
                    _rezervasyonPaneli.ListeyiYenile();
            };

            StatusStrip durumCubugu = new StatusStrip();
            _durumEtiketi = new ToolStripStatusLabel();
            durumCubugu.Items.Add(_durumEtiketi);

            Controls.Clear();
            Controls.Add(_anaSekmeler);
            Controls.Add(durumCubugu);
        }

        private void DersliklerDegisti()
        {
            _rezervasyonPaneli.DerslikSecenekleriniYenile();
            _rezervasyonPaneli.ListeyiYenile();
            DurumCubugunuGuncelle();
        }

        private void DurumCubugunuGuncelle()
        {
            int aktifDerslikSayisi = _derslikYonetici.TumDerslikleriGetir(sadeceAktifler: true).Count;
            int toplamRezervasyonSayisi = _rezervasyonYonetici.TumRezervasyonlariGetir().Count;
            _durumEtiketi.Text = $"Aktif Derslik: {aktifDerslikSayisi}   |   Toplam Rezervasyon: {toplamRezervasyonSayisi}";
        }
    }
}