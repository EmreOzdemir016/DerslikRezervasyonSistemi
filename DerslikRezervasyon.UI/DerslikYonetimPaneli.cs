using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DerslikRezervasyon.Entities;
using DerslikRezervasyonu.BLL;

namespace DerslikRezervasyon.UI
{
    public class DerslikYonetimPaneli : Panel
    {
        private readonly DerslikYonetici _derslikYonetici;
        private readonly Action? _verilerDegisti;

        private ComboBox _cmbTur = null!;
        private TextBox _txtKod = null!;
        private TextBox _txtAd = null!;
        private NumericUpDown _nudKapasite = null!;
        private CheckBox _chkProjeksiyon = null!;
        private Label _lblBilgisayarSayisi = null!;
        private NumericUpDown _nudBilgisayarSayisi = null!;

        private Button _btnEkle = null!;
        private Button _btnGuncelle = null!;
        private Button _btnDurumDegistir = null!;
        private Button _btnTemizle = null!;

        private TextBox _txtArama = null!;
        private CheckBox _chkSadeceAktifler = null!;
        private DataGridView _dgvDerslikler = null!;

        private int? _seciliDerslikId;
        private bool _seciliDerslikAktifMi;

        public DerslikYonetimPaneli(DerslikYonetici derslikYonetici, Action? verilerDegisti = null)
        {
            _derslikYonetici = derslikYonetici ?? throw new ArgumentNullException(nameof(derslikYonetici));
            _verilerDegisti = verilerDegisti;

            Dock = DockStyle.Fill;
            ArayuzuKur();
            ListeyiYenile();
            FormuTemizle();
        }

        private void ArayuzuKur()
        {
            Panel solPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 330,
                Padding = new Padding(0, 0, 12, 0)
            };

            GroupBox grpForm = new GroupBox
            {
                Text = "Derslik Bilgileri",
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            Label lblTur = new Label { Text = "Derslik Türü:", Location = new Point(15, 28), AutoSize = true };
            _cmbTur = new ComboBox
            {
                Location = new Point(15, 50),
                Size = new Size(275, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbTur.Items.AddRange(new object[] { "Standart Derslik", "Bilgisayar Laboratuvarı" });
            _cmbTur.SelectedIndex = 0;
            _cmbTur.SelectedIndexChanged += (s, e) => TurAlanlariniGuncelle();

            Label lblKod = new Label { Text = "Derslik Kodu (Örn: D-105):", Location = new Point(15, 86), AutoSize = true };
            _txtKod = new TextBox { Location = new Point(15, 108), Size = new Size(275, 26) };

            Label lblAd = new Label { Text = "Derslik Adı:", Location = new Point(15, 144), AutoSize = true };
            _txtAd = new TextBox { Location = new Point(15, 166), Size = new Size(275, 26) };

            Label lblKapasite = new Label { Text = "Kapasite:", Location = new Point(15, 202), AutoSize = true };
            _nudKapasite = new NumericUpDown
            {
                Location = new Point(15, 224),
                Size = new Size(275, 26),
                Minimum = 1,
                Maximum = 500,
                Value = 30
            };

            _chkProjeksiyon = new CheckBox
            {
                Text = "Projeksiyon Var",
                Location = new Point(15, 266),
                AutoSize = true,
                Checked = true
            };

            _lblBilgisayarSayisi = new Label
            {
                Text = "Bilgisayar Sayısı:",
                Location = new Point(15, 260),
                AutoSize = true,
                Visible = false
            };

            _nudBilgisayarSayisi = new NumericUpDown
            {
                Location = new Point(15, 282),
                Size = new Size(275, 26),
                Minimum = 1,
                Maximum = 500,
                Value = 20,
                Visible = false
            };

            _btnEkle = new Button
            {
                Text = "Yeni Ekle",
                Location = new Point(15, 330),
                Size = new Size(132, 34)
            };
            _btnEkle.Click += BtnEkle_Click;

            _btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(158, 330),
                Size = new Size(132, 34),
                Enabled = false
            };
            _btnGuncelle.Click += BtnGuncelle_Click;

            _btnDurumDegistir = new Button
            {
                Text = "Pasife Al",
                Location = new Point(15, 374),
                Size = new Size(132, 34),
                Enabled = false
            };
            _btnDurumDegistir.Click += BtnDurumDegistir_Click;

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(158, 374),
                Size = new Size(132, 34)
            };
            _btnTemizle.Click += (s, e) => FormuTemizle();

            Label lblBilgi = new Label
            {
                Text = "Güncellemek veya durumunu değiştirmek için sağdaki listeden bir dersliğe tıklayın.",
                Location = new Point(15, 424),
                Size = new Size(275, 48),
                ForeColor = Color.DimGray
            };

            grpForm.Controls.AddRange(new Control[]
            {
                lblTur, _cmbTur,
                lblKod, _txtKod,
                lblAd, _txtAd,
                lblKapasite, _nudKapasite,
                _chkProjeksiyon,
                _lblBilgisayarSayisi, _nudBilgisayarSayisi,
                _btnEkle, _btnGuncelle, _btnDurumDegistir, _btnTemizle,
                lblBilgi
            });
            solPanel.Controls.Add(grpForm);

            Panel sagPanel = new Panel { Dock = DockStyle.Fill };

            Panel ustFiltrePaneli = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44
            };

            Label lblAra = new Label { Text = "Ara:", Location = new Point(0, 12), AutoSize = true };
            _txtArama = new TextBox
            {
                Location = new Point(36, 8),
                Size = new Size(220, 26),
                PlaceholderText = "Kod veya derslik adı..."
            };
            _txtArama.TextChanged += (s, e) => ListeyiYenile();

            _chkSadeceAktifler = new CheckBox
            {
                Text = "Sadece aktif derslikler",
                Location = new Point(272, 11),
                AutoSize = true
            };
            _chkSadeceAktifler.CheckedChanged += (s, e) => ListeyiYenile();

            Button btnYenile = new Button
            {
                Text = "Yenile",
                Location = new Point(455, 7),
                Size = new Size(80, 28)
            };
            btnYenile.Click += (s, e) => ListeyiYenile();

            ustFiltrePaneli.Controls.AddRange(new Control[] { lblAra, _txtArama, _chkSadeceAktifler, btnYenile });

            _dgvDerslikler = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = SystemColors.Window
            };
            _dgvDerslikler.CellClick += DgvDerslikler_CellClick;

            sagPanel.Controls.Add(_dgvDerslikler);
            sagPanel.Controls.Add(ustFiltrePaneli);

            Controls.Add(sagPanel);
            Controls.Add(solPanel);
        }

        private void TurAlanlariniGuncelle()
        {
            bool labSecili = _cmbTur.SelectedIndex == 1;
            _chkProjeksiyon.Visible = !labSecili;
            _lblBilgisayarSayisi.Visible = labSecili;
            _nudBilgisayarSayisi.Visible = labSecili;
        }

        public void ListeyiYenile()
        {
            List<Derslik> derslikler = _derslikYonetici.TumDerslikleriGetir(_chkSadeceAktifler.Checked);

            string aranan = _txtArama.Text.Trim();
            if (!string.IsNullOrWhiteSpace(aranan))
            {
                derslikler = derslikler
                    .Where(d =>
                        d.Kod.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                        d.Ad.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                        d.DerslikTuru.Contains(aranan, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            List<DerslikSatir> satirlar = derslikler.Select(d => new DerslikSatir
            {
                Id = d.Id,
                Kod = d.Kod,
                Ad = d.Ad,
                Tur = d.DerslikTuru,
                Kapasite = d.Kapasite,
                Donanim = d is BilgisayarLaboratuvari lab
                    ? $"Bilgisayar: {lab.BilgisayarSayisi}"
                    : (d is StandartDerslik st ? (st.ProjeksiyonVarMi ? "Projeksiyon: Var" : "Projeksiyon: Yok") : "-"),
                Durum = d.AktifMi ? "Aktif" : "Pasif"
            }).ToList();

            _dgvDerslikler.DataSource = null;
            _dgvDerslikler.DataSource = satirlar;

            if (_dgvDerslikler.Columns["Id"] is DataGridViewColumn colId)
                colId.Visible = false;
            if (_dgvDerslikler.Columns["Kod"] is DataGridViewColumn colKod)
            {
                colKod.HeaderText = "Kod";
                colKod.FillWeight = 65;
            }
            if (_dgvDerslikler.Columns["Ad"] is DataGridViewColumn colAd)
            {
                colAd.HeaderText = "Derslik Adı";
                colAd.FillWeight = 140;
            }
            if (_dgvDerslikler.Columns["Tur"] is DataGridViewColumn colTur)
            {
                colTur.HeaderText = "Tür";
                colTur.FillWeight = 115;
            }
            if (_dgvDerslikler.Columns["Kapasite"] is DataGridViewColumn colKap)
            {
                colKap.HeaderText = "Kapasite";
                colKap.FillWeight = 65;
            }
            if (_dgvDerslikler.Columns["Donanim"] is DataGridViewColumn colDon)
            {
                colDon.HeaderText = "Donanım";
                colDon.FillWeight = 105;
            }
            if (_dgvDerslikler.Columns["Durum"] is DataGridViewColumn colDurum)
            {
                colDurum.HeaderText = "Durum";
                colDurum.FillWeight = 60;
            }

            _dgvDerslikler.ClearSelection();
        }

        private void DgvDerslikler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = _dgvDerslikler.Rows[e.RowIndex];
            if (satir.Cells["Id"].Value is not int id)
                return;

            Derslik? derslik = _derslikYonetici.IdIleGetir(id);
            if (derslik == null)
                return;

            _seciliDerslikId = derslik.Id;
            _seciliDerslikAktifMi = derslik.AktifMi;

            _txtKod.Text = derslik.Kod;
            _txtAd.Text = derslik.Ad;
            _nudKapasite.Value = Math.Clamp(derslik.Kapasite, (int)_nudKapasite.Minimum, (int)_nudKapasite.Maximum);

            if (derslik is BilgisayarLaboratuvari lab)
            {
                _cmbTur.SelectedIndex = 1;
                _nudBilgisayarSayisi.Value = Math.Clamp(lab.BilgisayarSayisi, (int)_nudBilgisayarSayisi.Minimum, (int)_nudBilgisayarSayisi.Maximum);
            }
            else if (derslik is StandartDerslik standart)
            {
                _cmbTur.SelectedIndex = 0;
                _chkProjeksiyon.Checked = standart.ProjeksiyonVarMi;
            }

            _cmbTur.Enabled = false;
            _btnGuncelle.Enabled = true;
            _btnDurumDegistir.Enabled = true;
            _btnDurumDegistir.Text = derslik.AktifMi ? "Pasife Al" : "Aktif Et";
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_cmbTur.SelectedIndex == 0)
                {
                    _derslikYonetici.StandartDerslikEkle(
                        _txtKod.Text,
                        _txtAd.Text,
                        (int)_nudKapasite.Value,
                        _chkProjeksiyon.Checked);
                }
                else
                {
                    _derslikYonetici.BilgisayarLaboratuvariEkle(
                        _txtKod.Text,
                        _txtAd.Text,
                        (int)_nudKapasite.Value,
                        (int)_nudBilgisayarSayisi.Value);
                }

                ListeyiYenile();
                FormuTemizle();
                _verilerDegisti?.Invoke();
                MessageBox.Show("Derslik başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (!_seciliDerslikId.HasValue)
                return;

            try
            {
                bool labMi = _cmbTur.SelectedIndex == 1;
                _derslikYonetici.DerslikGuncelle(
                    _seciliDerslikId.Value,
                    _txtKod.Text,
                    _txtAd.Text,
                    (int)_nudKapasite.Value,
                    projeksiyonVarMi: labMi ? null : _chkProjeksiyon.Checked,
                    bilgisayarSayisi: labMi ? (int)_nudBilgisayarSayisi.Value : null);

                ListeyiYenile();
                FormuTemizle();
                _verilerDegisti?.Invoke();
                MessageBox.Show("Derslik bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDurumDegistir_Click(object? sender, EventArgs e)
        {
            if (!_seciliDerslikId.HasValue)
                return;

            try
            {
                if (_seciliDerslikAktifMi)
                {
                    _derslikYonetici.DersligiPasifeAl(_seciliDerslikId.Value);
                    MessageBox.Show("Derslik pasife alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _derslikYonetici.DersligiAktifEt(_seciliDerslikId.Value);
                    MessageBox.Show("Derslik tekrar aktif edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ListeyiYenile();
                FormuTemizle();
                _verilerDegisti?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormuTemizle()
        {
            _seciliDerslikId = null;
            _seciliDerslikAktifMi = false;

            _cmbTur.Enabled = true;
            _cmbTur.SelectedIndex = 0;
            _txtKod.Clear();
            _txtAd.Clear();
            _nudKapasite.Value = 30;
            _chkProjeksiyon.Checked = true;
            _nudBilgisayarSayisi.Value = 20;

            _btnGuncelle.Enabled = false;
            _btnDurumDegistir.Enabled = false;
            _btnDurumDegistir.Text = "Pasife Al";
            _dgvDerslikler.ClearSelection();
            TurAlanlariniGuncelle();
        }

        private sealed class DerslikSatir
        {
            public int Id { get; set; }
            public string Kod { get; set; } = string.Empty;
            public string Ad { get; set; } = string.Empty;
            public string Tur { get; set; } = string.Empty;
            public int Kapasite { get; set; }
            public string Donanim { get; set; } = string.Empty;
            public string Durum { get; set; } = string.Empty;
        }
    }
}