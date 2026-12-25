# Oto Galeri Otomasyonu V2

Windows Programlama · Mehmet Halil Kılıç ve Murat Batikan

Galerideki araçları, müşterileri ve satışları takip etmek için C# ve Windows Forms kullandık. Kayıtları SQLite’ta tutuyoruz.

- **Araçlar** bölümünde araç ekleyip fiyatını güncelliyoruz.
- **Müşteriler** bölümünde ad, soyad ve telefon bilgilerini kaydediyoruz.
- **Satışlar** bölümünde aracı ve müşteriyi seçip satış tutarını giriyoruz. Satılan araç stoktan düşüyor.

[Kısa sunum](Ders/V2/Sunum-V2.pptx) · [Kod örnekli sunum](Ders/V2/Sunum-V2-Kodlu.pptx) · [Video](Ders/V2/Tanitim-V2.mp4)

![Araç listesi](Ders/V2/Envanter.png)

## Visual Studio ile açma

Visual Studio 2022’de **.NET masaüstü geliştirme** iş yükünü ve .NET Framework 4.8 hedefleme paketini kurun. `GaleriV2.sln` dosyasını açın, NuGet paketlerinin geri yüklenmesini bekleyin ve **F5** tuşuna basın.

- **Demo** düğmesi örnek kayıtları ayrı bir pencerede açar. Buradaki değişiklikler pencere kapatılınca silinir.
- **Tanıtım** düğmesi 66 saniyelik sunumu C# Windows Forms içinde açar. 10 görsel derleme sırasında uygulamaya gömülür. Görsele tıklayarak oynatın veya duraklatın. Zaman çubuğuyla ileri geri sarın. F11 tam ekranı açıp kapatır. Esc önce tam ekrandan çıkar, pencere modunda sunumu kapatır.

## PowerShell ile çalıştırma

64 bit Windows, .NET Framework 4.8 ve PowerShell gerekiyor. İlk çalıştırmada SQLite paketi internetten indiriliyor.

| PowerShell komutu | İşlevi |
| --- | --- |
| `.\Baslat.ps1` | Programı açar. |
| `.\Baslat.ps1 -Demo` | Geçici örnek verilerle açar. |
| `.\Baslat.ps1 -Test` | Testleri çalıştırır. |
| `.\Baslat.ps1 -BuildOnly` | Programı derler. |

Veritabanı `%LOCALAPPDATA%\OtoGaleriV2\galeri.db` dosyasında tutulur. Dosya şifreli değildir.
