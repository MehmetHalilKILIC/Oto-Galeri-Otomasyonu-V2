# Oto Galeri Otomasyonu V2

**Windows Programlama**  
Mehmet Halil Kılıç ve Murat Batikan

Galerideki araçları ve müşterileri takip eden Windows Forms uygulaması. Bir satış kaydı, müşteriyi araçla eşleştirir. Liste fiyatı ile gerçek satış tutarı ayrı saklanır.

![V2 araç envanteri](Ders/V2/Envanter.png)

## Sunum dosyaları

Videoyu bilgisayara indirmek için [MP4 dosyasını açın](Ders/V2/Tanitim-V2.mp4) ve GitHub dosya ekranında **Download raw file** düğmesini kullanın. İndirdiğiniz dosyayı oynatıcıda açın.

**Çevrimdışı yedek** olarak [Tanitim-V2.html](Ders/V2/Tanitim-V2.html) dosyasını da aynı şekilde indirin. Edge veya Chrome ile açıp **Oynat** düğmesine basın. Bu dosya aynı 10 ekranı 66 saniyede gösterir ve video kod çözücüsü gerektirmez.

Sınıfta kullanmak için [8 slaytlık PowerPoint sunumunu](Ders/V2/Sunum-V2.pptx) ve [66 saniyelik tanıtım videosunu](Ders/V2/Tanitim-V2.mp4) birlikte USB belleğe kopyalayın. Video sessizdir. Yedinci slaytta ayrı dosya olarak açın. Slaytlarda konuşmacı notları bulunur.

[İlk sürümün sunumu ve videosu](Ders/Ilk-Surum/) önceki arayüzü gösterir.

## Çalıştırma

64 bit Windows, .NET Framework 4.8 ve PowerShell gerekir. İlk derlemede betik SQLite kitaplığını NuGet üzerinden indirir ve SHA-256 değerini doğrular. Depo klasöründe PowerShell açın.

| Komut | İşlev |
| --- | --- |
| `.\Baslat.ps1 -Demo` | Örnek araç ve müşterilerle açar. Kapatıldığında demo verileri silinir. |
| `.\Baslat.ps1` | Normal kullanım için yerel veritabanını açar. |
| `.\Baslat.ps1 -Test` | Ayrı geçici veritabanında 17 kontrol yapar. |
| `.\Baslat.ps1 -BuildOnly` | Uygulamayı build klasöründe derler. |

Visual Studio ile geliştirmek için .NET masaüstü geliştirme iş yükü ve .NET Framework 4.8 hedefleme paketiyle GaleriV2.sln dosyasını açın. NuGet paketlerini geri yükleyin.

## Örnek satış

1. Demo modunda Araçlar sekmesinde Civic arayın. Satıra çift tıklayın, fiyatı 1.120.000,00 TL olarak güncelleyin.
2. Müşteriler sekmesinde bir deneme kaydı ekleyin.
3. Satışlar sekmesinde aracı ve müşteriyi seçin. Satış fiyatına 1.100.000 girin ve onaylayın.
4. Araçlar sekmesinde Civic satıldı olarak görünür. Stokta iki araç kalır.

![V2 satış kaydı](Ders/V2/Satis.png)

## Veri yönetimi

- SQLite veritabanı ilk çalıştırmada %LOCALAPPDATA%\OtoGaleriV2\galeri.db konumunda oluşur. SQL Server kurulumu gerekmez. Önceki sürümden otomatik veri aktarımı yapılmaz.
- Arama sonuçlarına göre stok sayısı ve satış toplamı değişir. Tüm kayıtları görmek için arama alanını temizleyin.
- Tutarlar tam sayı kuruş olarak tutulur. Ondalık ayırıcı virgüldür.
- Satışa bağlanmış kayıtlar silinemez. Aynı araç iki kez satılamaz. Satış iptali yoktur.
- Uygulama tek kullanıcıya yönelik bir ders projesidir. Veritabanı şifrelenmez. Örnek verilerle çalışın ve veritabanı dosyalarını paylaşmayın.

