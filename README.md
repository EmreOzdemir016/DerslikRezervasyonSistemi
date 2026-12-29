# Derslik Rezervasyon Sistemi

C# (.NET 8.0) Windows Forms ve MySQL 8.0 kullanılarak geliştirilmiş, 4 katmanlı mimariye sahip masaüstü derslik ve laboratuvar rezervasyon uygulaması.

## Mimari Yapı

Proje sorumlulukların ayrılması (Separation of Concerns) ilkesiyle 4 ayrı katmanda yapılandırılmıştır:

| Katman | Proje Adı | Sorumluluk |
| :--- | :--- | :--- |
| **Varlık (Entities)** | `DerslikRezervasyon.Entities` | Temel alan modelleri (`Derslik`, `StandartDerslik`, `BilgisayarLaboratuvari`, `Rezervasyon`, `RezervasyonDurumu`) ve depo arayüzleri (`IDerslikDeposu`, `IRezervasyonDeposu`). |
| **Veri Erişim (DAL)** | `DerslikRezervasyonu.DAL` | `MySqlConnector` ile MySQL 8.0 bağlantısı, otomatik tablo kurulumu (`MySqlVeritabani`), parametreli SQL depoları (`MySqlDerslikDeposu`, `MySqlRezervasyonDeposu`) ve bellek içi test depoları (`BellekDerslikDeposu`, `BellekRezervasyonDeposu`). |
| **İş Mantığı (BLL)** | `DerslikRezervasyonu.BLL` | Tüm iş kuralları ve doğrulamalar (`DerslikYonetici`, `RezervasyonYonetici`). |
| **Kullanıcı Arayüzü (UI)** | `DerslikRezervasyon.UI` | İki sekmeli WinForms arayüzü (`Form1`, `RezervasyonYonetimPaneli`, `DerslikYonetimPaneli`) ve bağımlılıkların birleştirildiği giriş noktası (`Program.cs`). |

## Temel Özellikler ve İş Kuralları

* **Derslik Yönetimi:** Standart derslik (projeksiyon bilgisiyle) ve bilgisayar laboratuvarı (bilgisayar sayısıyla) ekleme, güncelleme, arama ve aktif/pasif durum yönetimi. Aktif rezervasyonu bulunan dersliklerin pasife alınması engellenir.
* **Rezervasyon İşlemleri:** Rezervasyon oluşturma, güncelleme, iptal etme ve tamamlama.
* **Çakışma ve Uygunluk Kontrolleri:** Geçmiş tarihe kayıt engeli, aynı derslikte saat çakışması kontrolü, katılımcı kapasitesi kontrolü ve bilgisayar gereksinimi olan etkinliklerin yalnızca laboratuvarlara atanması.
* **Uygun Derslik Bulma:** Tarih, saat aralığı, katılımcı sayısı ve bilgisayar gereksinimine göre müsait derslikleri anlık listeleme.
* **Çoklu Filtreleme:** Derslik, tarih, durum ve serbest metin (etkinlik, talep eden, derslik kodu/adı) kriterlerine göre arama.

## Kullanılan Nesne Yönelimli Programlama (OOP) İlkeleri

* **Soyutlama ve Kalıtım:** `Derslik` soyut taban sınıfından türeyen `StandartDerslik` ve `BilgisayarLaboratuvari` alt sınıfları.
* **Çok Biçimlilik (Polimorfizm):** Derslik türüne özgü özet bilgi ve uygunluk davranışlarının alt sınıflarda özelleştirilmesi.
* **Arayüzler ve Bağımlılıkların Tersine Çevrilmesi (DIP):** `BLL` katmanı somut depo sınıflarına değil `IDerslikDeposu` ve `IRezervasyonDeposu` arayüzlerine bağımlıdır. `Program.cs` üzerinden tek noktadan bellek içi veya MySQL deposu enjekte edilir.

## Veritabanı ve Kurulum

### Gereksinimler
* .NET 8.0 SDK ve Visual Studio 2022
* MySQL 8.0 sunucu erişimi (gerekliyse kurum içi ağ/VPN bağlantısı)

### Çalıştırma Adımları
1. Depoyu klonlayın ve `DerslikRezervasyonSistemi.sln` dosyasını Visual Studio ile açın.
2. *(İsteğe bağlı manuel kurulum)* Tablo yapısını ve örnek verileri veritabanınıza doğrudan yüklemek için `database/kurulum_ve_ornek_veri.sql` betiğini MySQL sunucunuzda çalıştırabilirsiniz. Uygulama ilk açılışta eksik tabloları otomatik olarak da oluşturur.
3. `DerslikRezervasyon.UI/dbconfig.example.json` dosyasını kopyalayarak aynı klasörde `dbconfig.json` adıyla oluşturun ve kendi MySQL bağlantı bilgilerinizi girin:
   ```json
   {
     "Server": "SUNUCU_ADRESI",
     "Port": 3306,
     "Database": "VERITABANI_ADI",
     "UserId": "KULLANICI_ADI",
     "Password": "PAROLA"
   }
   ```
   *(Not: `dbconfig.json` güvenlik amacıyla `.gitignore` kapsamındadır ve depoya gönderilmez.)*
4. Visual Studio'da `dbconfig.json` dosyasının **Özellikler (F4)** menüsünden **Çıktı Dizinine Kopyala** ayarını **Daha yeniyse kopyala** yapın.
5. Çözümü derleyip (`Ctrl + Shift + B`) çalıştırın (`F5`).

### Kullanım Adımları
1. **Derslik Yönetimi** sekmesinden mevcut derslik ve laboratuvarları görüntüleyebilir, yeni kayıt ekleyebilir, güncelleyebilir veya aktif rezervasyonu olmayan derslikleri pasife alabilirsiniz.
2. **Rezervasyon İşlemleri** sekmesinde tarih, saat aralığı, katılımcı sayısı ve bilgisayar gereksinimini seçip **Uygun Derslik Bul** ile müsait derslikleri listeleyebilir, yeni rezervasyon oluşturabilir, mevcut kayıtları filtreleyip durumlarını güncelleyebilirsiniz.