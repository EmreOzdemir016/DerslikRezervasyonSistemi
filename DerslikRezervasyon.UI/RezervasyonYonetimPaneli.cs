using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DerslikRezervasyon.Entities;
using DerslikRezervasyonu.BLL;

namespace DerslikRezervasyon.UI
{
    public class RezervasyonYonetimPaneli : Panel
    {
        private readonly RezervasyonYonetici _rezervasyonYonetici;
        private readonly DerslikYonetici _derslikYonetici;
        private readonly Action? _verilerDegisti;

        private DateTimePicker _dtpTarih = null!;
        private DateTimePicker _dtpBaslangic = null!;
        private DateTimePicker _dtpBitis = null!;
        private NumericUpDown _nudKatilimci = null!;
        private CheckBox _chkBilgisayarGerekli = null!;
        private Button _btnUygunBul = null!;
        private ComboBox _cmbDerslik = null!;
        private Label _lblDerslikBilgi = null!;
        private TextBox _txtTalepEden = null!;
        private TextBox _txtEtkinlikAdi = null!;

        private Button _btnOlustur = null!;
        private Button _btnGuncelle = null!;
        private Button _btnIptalEt = null!;
        private Button _btnTamamla = null!;
        private Button _btnTemizle = null!;

        private TextBox _txtArama = null!;
        private ComboBox _cmbFiltreDerslik = null!;
        private ComboBox _cmbFiltreDurum = null!;
        private CheckBox _chkTarihFiltre = null!;
        private DateTimePicker _dtpFiltreTarih = null!;
        private DataGridView _dgvRezervasyonlar = null!;

        private int? _seciliRezervasyonId;
        private bool _filtreYenileniyor;

        public RezervasyonYonetimPaneli(
            RezervasyonYonetici rezervasyonYonetici,
            DerslikYonetici derslikYonetici,
            Action? verilerDegisti = null)
        {
            _rezervasyonYonetici = rezervasyonYonetici ?? throw new ArgumentNullException(nameof(rezervasyonYonetici));
            _derslikYonetici = derslikYonetici ?? throw new ArgumentNullException(nameof(derslikYonetici));
            _verilerDegisti = verilerDegisti;

            Dock = DockStyle.Fill;
            ArayuzuKur();
            DerslikSecenekleriniYenile();
            FormuTemizle();
            ListeyiYenile();
        }

        private void ArayuzuKur()
        {
            Panel solPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 365,
                Padding = new Padding(0, 0, 12, 0)
            };

            GroupBox grpForm = new GroupBox
            {
                Text = "Rezervasyon Bilgileri",
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            Label lblTarih = new Label { Text = "Tarih:", Location = new Point(15, 26), AutoSize = true };
            _dtpTarih = new DateTimePicker
            {
                Location = new Point(15, 46),
                Size = new Size(150, 26),
                Format = DateTimePickerFormat.Short
            };

            Label lblKatilimci = new Label { Text = "Katılımcı Sayısı:", Location = new Point(180, 26), AutoSize = true };
            _nudKatilimci = new NumericUpDown
            {
                Location = new Point(180, 46),
                Size = new Size(150, 26),
                Minimum = 1,
                Maximum = 500,
                Value = 25
            };

            Label lblBaslangic = new Label { Text = "Başlangıç Saati:", Location = new Point(15, 80), AutoSize = true };
            _dtpBaslangic = new DateTimePicker
            {
                Location = new Point(15, 100),
                Size = new Size(150, 26),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "HH:mm",
                ShowUpDown = true
            };

            Label lblBitis = new Label { Text = "Bitiş Saati:", Location = new Point(180, 80), AutoSize = true };
            _dtpBitis = new DateTimePicker
            {
                Location = new Point(180, 100),
                Size = new Size(150, 26),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "HH:mm",
                ShowUpDown = true
            };

            _chkBilgisayarGerekli = new CheckBox
            {
                Text = "Bilgisayar gerekli",
                Location = new Point(15, 138),
                AutoSize = true
            };

            _btnUygunBul = new Button
            {
                Text = "Uygun Derslik Bul",
                Location = new Point(180, 134),
                Size = new Size(150, 28)
            };
            _btnUygunBul.Click += BtnUygunBul_Click;

            Label lblDerslik = new Label { Text = "Derslik:", Location = new Point(15, 170), AutoSize = true };
            _cmbDerslik = new ComboBox
            {
                Location = new Point(15, 190),
                Size = new Size(315, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            _lblDerslikBilgi = new Label
            {
                Text = "Tüm aktif derslikler listeleniyor.",
                Location = new Point(15, 220),
                Size = new Size(315, 20),
                ForeColor = Color.DimGray
            };

            Label lblTalepEden = new Label { Text = "Talep Eden (Kişi / Birim):", Location = new Point(15, 246), AutoSize = true };
            _txtTalepEden = new TextBox
            {
                Location = new Point(15, 266),
                Size = new Size(315, 26)
            };

            Label lblEtkinlik = new Label { Text = "Ders / Etkinlik Adı:", Location = new Point(15, 300), AutoSize = true };
            _txtEtkinlikAdi = new TextBox
            {
                Location = new Point(15, 320),
                Size = new Size(315, 26)
            };

            _btnOlustur = new Button
            {
                Text = "Rezervasyon Oluştur",
                Location = new Point(15, 360),
                Size = new Size(152, 34)
            };
            _btnOlustur.Click += BtnOlustur_Click;

            _btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(178, 360),
                Size = new Size(152, 34),
                Enabled = false
            };
            _btnGuncelle.Click += BtnGuncelle_Click;

            _btnIptalEt = new Button
            {
                Text = "İptal Et",
                Location = new Point(15, 402),
                Size = new Size(152, 34),
                Enabled = false
            };
            _btnIptalEt.Click += BtnIptalEt_Click;

            _btnTamamla = new Button
            {
                Text = "Tamamla",
                Location = new Point(178, 402),
                Size = new Size(152, 34),
                Enabled = false
            };
            _btnTamamla.Click += BtnTamamla_Click;

            _btnTemizle = new Button
            {
                Text = "Formu Temizle",
                Location = new Point(15, 444),
                Size = new Size(315, 32)
            };
            _btnTemizle.Click += (s, e) => FormuTemizle();

            Label lblBilgi = new Label
            {
                Text = "Güncellemek, iptal etmek veya tamamlamak için sağdaki listeden aktif bir rezervasyona tıklayın.",
                Location = new Point(15, 484),
                Size = new Size(315, 42),
                ForeColor = Color.DimGray
            };

            grpForm.Controls.AddRange(new Control[]
            {
                lblTarih, _dtpTarih,
                lblKatilimci, _nudKatilimci,
                lblBaslangic, _dtpBaslangic,
                lblBitis, _dtpBitis,
                _chkBilgisayarGerekli, _btnUygunBul,
                lblDerslik, _cmbDerslik, _lblDerslikBilgi,
                lblTalepEden, _txtTalepEden,
                lblEtkinlik, _txtEtkinlikAdi,
                _btnOlustur, _btnGuncelle, _btnIptalEt, _btnTamamla, _btnTemizle,
                lblBilgi
            });
            solPanel.Controls.Add(grpForm);

            Panel sagPanel = new Panel { Dock = DockStyle.Fill };

            Panel ustFiltrePaneli = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76
            };

            Label lblAra = new Label { Text = "Ara:", Location = new Point(0, 10), AutoSize = true };
            _txtArama = new TextBox
            {
                Location = new Point(36, 6),
                Size = new Size(175, 26),
                PlaceholderText = "Etkinlik, talep eden, derslik..."
            };
            _txtArama.TextChanged += (s, e) => ListeyiYenile();

            Label lblFiltreDerslik = new Label { Text = "Derslik:", Location = new Point(222, 10), AutoSize = true };
            _cmbFiltreDerslik = new ComboBox
            {
                Location = new Point(276, 6),
                Size = new Size(175, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbFiltreDerslik.SelectedIndexChanged += (s, e) =>
            {
                if (!_filtreYenileniyor)
                    ListeyiYenile();
            };

            Label lblFiltreDurum = new Label { Text = "Durum:", Location = new Point(462, 10), AutoSize = true };
            _cmbFiltreDurum = new ComboBox
            {
                Location = new Point(514, 6),
                Size = new Size(125, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbFiltreDurum.Items.AddRange(new object[]
            {
                new DurumSecenek(null, "Tüm Durumlar"),
                new DurumSecenek(RezervasyonDurumu.Aktif, "Aktif"),
                new DurumSecenek(RezervasyonDurumu.IptalEdildi, "İptal Edildi"),
                new DurumSecenek(RezervasyonDurumu.Tamamlandi, "Tamamlandı")
            });
            _cmbFiltreDurum.SelectedIndex = 0;
            _cmbFiltreDurum.SelectedIndexChanged += (s, e) =>
            {
                if (!_filtreYenileniyor)
                    ListeyiYenile();
            };

            _chkTarihFiltre = new CheckBox
            {
                Text = "Tarihe göre filtrele:",
                Location = new Point(0, 44),
                AutoSize = true
            };
            _chkTarihFiltre.CheckedChanged += (s, e) =>
            {
                _dtpFiltreTarih.Enabled = _chkTarihFiltre.Checked;
                ListeyiYenile();
            };

            _dtpFiltreTarih = new DateTimePicker
            {
                Location = new Point(150, 40),
                Size = new Size(120, 26),
                Format = DateTimePickerFormat.Short,
                Enabled = false
            };
            _dtpFiltreTarih.ValueChanged += (s, e) =>
            {
                if (_chkTarihFiltre.Checked)
                    ListeyiYenile();
            };

            Button btnFiltreTemizle = new Button
            {
                Text = "Filtreleri Temizle",
                Location = new Point(282, 39),
                Size = new Size(125, 28)
            };
            btnFiltreTemizle.Click += (s, e) => FiltreleriTemizle();

            Button btnYenile = new Button
            {
                Text = "Yenile",
                Location = new Point(415, 39),
                Size = new Size(80, 28)
            };
            btnYenile.Click += (s, e) =>
            {
                DerslikSecenekleriniYenile();
                ListeyiYenile();
            };

            ustFiltrePaneli.Controls.AddRange(new Control[]
            {
                lblAra, _txtArama,
                lblFiltreDerslik, _cmbFiltreDerslik,
                lblFiltreDurum, _cmbFiltreDurum,
                _chkTarihFiltre, _dtpFiltreTarih,
                btnFiltreTemizle, btnYenile
            });

            _dgvRezervasyonlar = new DataGridView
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
            _dgvRezervasyonlar.CellClick += DgvRezervasyonlar_CellClick;

            sagPanel.Controls.Add(_dgvRezervasyonlar);
            sagPanel.Controls.Add(ustFiltrePaneli);

            Controls.Add(sagPanel);
            Controls.Add(solPanel);
        }

        public void DerslikSecenekleriniYenile(List<Derslik>? ozelListe = null, int? secilecekDerslikId = null)
        {
            int? mevcutSecim = secilecekDerslikId ?? (_cmbDerslik.SelectedItem is DerslikSecenek s ? s.Id : null);
            List<Derslik> formDerslikleri = ozelListe ?? _derslikYonetici.TumDerslikleriGetir(sadeceAktifler: true);

            _cmbDerslik.Items.Clear();
            foreach (Derslik derslik in formDerslikleri)
                _cmbDerslik.Items.Add(new DerslikSecenek(derslik.Id, derslik.BilgiOzeti()));

            if (mevcutSecim.HasValue)
            {
                for (int i = 0; i < _cmbDerslik.Items.Count; i++)
                {
                    if (_cmbDerslik.Items[i] is DerslikSecenek secenek && secenek.Id == mevcutSecim.Value)
                    {
                        _cmbDerslik.SelectedIndex = i;
                        break;
                    }
                }
            }

            if (_cmbDerslik.SelectedIndex < 0 && _cmbDerslik.Items.Count > 0)
                _cmbDerslik.SelectedIndex = 0;

            if (ozelListe == null)
            {
                _lblDerslikBilgi.Text = $"Tüm aktif derslikler listeleniyor ({formDerslikleri.Count} adet).";
                _lblDerslikBilgi.ForeColor = Color.DimGray;
            }

            _filtreYenileniyor = true;
            try
            {
                int? mevcutFiltreId = _cmbFiltreDerslik.SelectedItem is DerslikSecenek fs ? fs.Id : null;
                _cmbFiltreDerslik.Items.Clear();
                _cmbFiltreDerslik.Items.Add(new DerslikSecenek(null, "Tüm Derslikler"));

                foreach (Derslik derslik in _derslikYonetici.TumDerslikleriGetir(sadeceAktifler: false))
                    _cmbFiltreDerslik.Items.Add(new DerslikSecenek(derslik.Id, $"{derslik.Kod} - {derslik.Ad}"));

                int seciliIndeks = 0;
                if (mevcutFiltreId.HasValue)
                {
                    for (int i = 0; i < _cmbFiltreDerslik.Items.Count; i++)
                    {
                        if (_cmbFiltreDerslik.Items[i] is DerslikSecenek sec && sec.Id == mevcutFiltreId.Value)
                        {
                            seciliIndeks = i;
                            break;
                        }
                    }
                }

                _cmbFiltreDerslik.SelectedIndex = seciliIndeks;
            }
            finally
            {
                _filtreYenileniyor = false;
            }
        }

        public void ListeyiYenile()
        {
            int? derslikId = _cmbFiltreDerslik.SelectedItem is DerslikSecenek ds ? ds.Id : null;
            DateTime? tarih = _chkTarihFiltre.Checked ? _dtpFiltreTarih.Value.Date : null;
            RezervasyonDurumu? durum = _cmbFiltreDurum.SelectedItem is DurumSecenek dr ? dr.Deger : null;
            string? arama = string.IsNullOrWhiteSpace(_txtArama.Text) ? null : _txtArama.Text;

            List<Rezervasyon> kayitlar = _rezervasyonYonetici.RezervasyonlariFiltrele(derslikId, tarih, durum, arama);

            List<RezervasyonSatir> satirlar = kayitlar.Select(r => new RezervasyonSatir
            {
                Id = r.Id,
                Tarih = r.Tarih.ToString("dd.MM.yyyy"),
                Saat = $"{r.BaslangicSaati:hh\\:mm} - {r.BitisSaati:hh\\:mm}",
                Derslik = r.Derslik != null ? $"{r.Derslik.Kod} - {r.Derslik.Ad}" : $"#{r.DerslikId}",
                EtkinlikAdi = r.EtkinlikAdi,
                TalepEden = r.TalepEden,
                Katilimci = r.KatilimciSayisi,
                Bilgisayar = r.BilgisayarGerekliMi ? "Gerekli" : "Hayır",
                Durum = DurumMetni(r.Durum)
            }).ToList();

            _dgvRezervasyonlar.DataSource = null;
            _dgvRezervasyonlar.DataSource = satirlar;

            if (_dgvRezervasyonlar.Columns["Id"] is DataGridViewColumn colId)
                colId.Visible = false;
            if (_dgvRezervasyonlar.Columns["Tarih"] is DataGridViewColumn colTarih)
            {
                colTarih.HeaderText = "Tarih";
                colTarih.FillWeight = 78;
            }
            if (_dgvRezervasyonlar.Columns["Saat"] is DataGridViewColumn colSaat)
            {
                colSaat.HeaderText = "Saat";
                colSaat.FillWeight = 85;
            }
            if (_dgvRezervasyonlar.Columns["Derslik"] is DataGridViewColumn colDerslik)
            {
                colDerslik.HeaderText = "Derslik";
                colDerslik.FillWeight = 135;
            }
            if (_dgvRezervasyonlar.Columns["EtkinlikAdi"] is DataGridViewColumn colEtkinlik)
            {
                colEtkinlik.HeaderText = "Ders / Etkinlik";
                colEtkinlik.FillWeight = 135;
            }
            if (_dgvRezervasyonlar.Columns["TalepEden"] is DataGridViewColumn colTalep)
            {
                colTalep.HeaderText = "Talep Eden";
                colTalep.FillWeight = 120;
            }
            if (_dgvRezervasyonlar.Columns["Katilimci"] is DataGridViewColumn colKat)
            {
                colKat.HeaderText = "Kişi";
                colKat.FillWeight = 45;
            }
            if (_dgvRezervasyonlar.Columns["Bilgisayar"] is DataGridViewColumn colBilg)
            {
                colBilg.HeaderText = "PC";
                colBilg.FillWeight = 55;
            }
            if (_dgvRezervasyonlar.Columns["Durum"] is DataGridViewColumn colDurum)
            {
                colDurum.HeaderText = "Durum";
                colDurum.FillWeight = 72;
            }

            _dgvRezervasyonlar.ClearSelection();
        }

        private void BtnUygunBul_Click(object? sender, EventArgs e)
        {
            try
            {
                List<Derslik> uygunlar = _rezervasyonYonetici.UygunDerslikleriBul(
                    _dtpTarih.Value.Date,
                    SaatDegeri(_dtpBaslangic),
                    SaatDegeri(_dtpBitis),
                    (int)_nudKatilimci.Value,
                    _chkBilgisayarGerekli.Checked,
                    haricRezervasyonId: _seciliRezervasyonId);

                DerslikSecenekleriniYenile(uygunlar);

                if (uygunlar.Count == 0)
                {
                    _lblDerslikBilgi.Text = "Seçilen kriterlere uygun boş derslik bulunamadı.";
                    _lblDerslikBilgi.ForeColor = Color.Firebrick;
                    MessageBox.Show("Seçilen tarih, saat, kapasite ve donanım kriterlerine uygun boş derslik bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _lblDerslikBilgi.Text = $"{uygunlar.Count} uygun derslik bulundu ve listelendi.";
                    _lblDerslikBilgi.ForeColor = Color.ForestGreen;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnOlustur_Click(object? sender, EventArgs e)
        {
            if (_cmbDerslik.SelectedItem is not DerslikSecenek seciliDerslik || !seciliDerslik.Id.HasValue)
            {
                MessageBox.Show("Lütfen geçerli bir derslik seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _rezervasyonYonetici.RezervasyonOlustur(
                    seciliDerslik.Id.Value,
                    _txtTalepEden.Text,
                    _txtEtkinlikAdi.Text,
                    _dtpTarih.Value.Date,
                    SaatDegeri(_dtpBaslangic),
                    SaatDegeri(_dtpBitis),
                    (int)_nudKatilimci.Value,
                    _chkBilgisayarGerekli.Checked);

                ListeyiYenile();
                FormuTemizle();
                _verilerDegisti?.Invoke();
                MessageBox.Show("Rezervasyon başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (!_seciliRezervasyonId.HasValue)
                return;

            if (_cmbDerslik.SelectedItem is not DerslikSecenek seciliDerslik || !seciliDerslik.Id.HasValue)
            {
                MessageBox.Show("Lütfen geçerli bir derslik seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _rezervasyonYonetici.RezervasyonGuncelle(
                    _seciliRezervasyonId.Value,
                    seciliDerslik.Id.Value,
                    _txtTalepEden.Text,
                    _txtEtkinlikAdi.Text,
                    _dtpTarih.Value.Date,
                    SaatDegeri(_dtpBaslangic),
                    SaatDegeri(_dtpBitis),
                    (int)_nudKatilimci.Value,
                    _chkBilgisayarGerekli.Checked);

                ListeyiYenile();
                FormuTemizle();
                _verilerDegisti?.Invoke();
                MessageBox.Show("Rezervasyon güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnIptalEt_Click(object? sender, EventArgs e)
        {
            if (!_seciliRezervasyonId.HasValue)
                return;

            DialogResult onay = MessageBox.Show(
                "Seçili rezervasyonu iptal etmek istediğinize emin misiniz?",
                "İptal Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                _rezervasyonYonetici.RezervasyonIptalEt(_seciliRezervasyonId.Value);
                ListeyiYenile();
                FormuTemizle();
                _verilerDegisti?.Invoke();
                MessageBox.Show("Rezervasyon iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTamamla_Click(object? sender, EventArgs e)
        {
            if (!_seciliRezervasyonId.HasValue)
                return;

            try
            {
                _rezervasyonYonetici.RezervasyonTamamla(_seciliRezervasyonId.Value);
                ListeyiYenile();
                FormuTemizle();
                _verilerDegisti?.Invoke();
                MessageBox.Show("Rezervasyon tamamlandı olarak işaretlendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvRezervasyonlar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = _dgvRezervasyonlar.Rows[e.RowIndex];
            if (satir.Cells["Id"].Value is not int id)
                return;

            Rezervasyon? rezervasyon = _rezervasyonYonetici.IdIleGetir(id);
            if (rezervasyon == null)
                return;

            _seciliRezervasyonId = rezervasyon.Id;

            List<Derslik> derslikler = _derslikYonetici.TumDerslikleriGetir(sadeceAktifler: true);
            if (rezervasyon.Derslik != null && !derslikler.Any(d => d.Id == rezervasyon.DerslikId))
                derslikler.Add(rezervasyon.Derslik);

            DerslikSecenekleriniYenile(derslikler, rezervasyon.DerslikId);

            _dtpTarih.Value = rezervasyon.Tarih.Date;
            _dtpBaslangic.Value = DateTime.Today.Add(rezervasyon.BaslangicSaati);
            _dtpBitis.Value = DateTime.Today.Add(rezervasyon.BitisSaati);
            _nudKatilimci.Value = Math.Clamp(rezervasyon.KatilimciSayisi, (int)_nudKatilimci.Minimum, (int)_nudKatilimci.Maximum);
            _chkBilgisayarGerekli.Checked = rezervasyon.BilgisayarGerekliMi;
            _txtTalepEden.Text = rezervasyon.TalepEden;
            _txtEtkinlikAdi.Text = rezervasyon.EtkinlikAdi;

            bool aktifMi = rezervasyon.Durum == RezervasyonDurumu.Aktif;
            _btnGuncelle.Enabled = aktifMi;
            _btnIptalEt.Enabled = aktifMi;
            _btnTamamla.Enabled = aktifMi;
        }

        private void FormuTemizle()
        {
            _seciliRezervasyonId = null;

            _dtpTarih.Value = DateTime.Today.AddDays(1);
            _dtpBaslangic.Value = DateTime.Today.AddHours(9);
            _dtpBitis.Value = DateTime.Today.AddHours(11);
            _nudKatilimci.Value = 25;
            _chkBilgisayarGerekli.Checked = false;
            _txtTalepEden.Clear();
            _txtEtkinlikAdi.Clear();

            DerslikSecenekleriniYenile();

            _btnGuncelle.Enabled = false;
            _btnIptalEt.Enabled = false;
            _btnTamamla.Enabled = false;
            _dgvRezervasyonlar.ClearSelection();
        }

        private void FiltreleriTemizle()
        {
            _filtreYenileniyor = true;
            try
            {
                _txtArama.Clear();
                if (_cmbFiltreDerslik.Items.Count > 0)
                    _cmbFiltreDerslik.SelectedIndex = 0;
                if (_cmbFiltreDurum.Items.Count > 0)
                    _cmbFiltreDurum.SelectedIndex = 0;
                _chkTarihFiltre.Checked = false;
                _dtpFiltreTarih.Enabled = false;
            }
            finally
            {
                _filtreYenileniyor = false;
            }

            ListeyiYenile();
        }

        private static TimeSpan SaatDegeri(DateTimePicker picker)
        {
            return new TimeSpan(picker.Value.Hour, picker.Value.Minute, 0);
        }

        private static string DurumMetni(RezervasyonDurumu durum)
        {
            return durum switch
            {
                RezervasyonDurumu.Aktif => "Aktif",
                RezervasyonDurumu.IptalEdildi => "İptal Edildi",
                RezervasyonDurumu.Tamamlandi => "Tamamlandı",
                _ => durum.ToString()
            };
        }

        private sealed class DerslikSecenek
        {
            public int? Id { get; }
            public string Metin { get; }

            public DerslikSecenek(int? id, string metin)
            {
                Id = id;
                Metin = metin;
            }

            public override string ToString() => Metin;
        }

        private sealed class DurumSecenek
        {
            public RezervasyonDurumu? Deger { get; }
            public string Metin { get; }

            public DurumSecenek(RezervasyonDurumu? deger, string metin)
            {
                Deger = deger;
                Metin = metin;
            }

            public override string ToString() => Metin;
        }

        private sealed class RezervasyonSatir
        {
            public int Id { get; set; }
            public string Tarih { get; set; } = string.Empty;
            public string Saat { get; set; } = string.Empty;
            public string Derslik { get; set; } = string.Empty;
            public string EtkinlikAdi { get; set; } = string.Empty;
            public string TalepEden { get; set; } = string.Empty;
            public int Katilimci { get; set; }
            public string Bilgisayar { get; set; } = string.Empty;
            public string Durum { get; set; } = string.Empty;
        }
    }
}