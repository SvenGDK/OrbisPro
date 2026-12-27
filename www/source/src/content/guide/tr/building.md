<!-- source: 5fdb34b8 -->
# Kaynak koddan derleme

## Araçlar

- Windows 10 sürüm 1809 veya sonrası, 64 bit
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- İsteğe bağlı: **.NET masaüstü geliştirme** iş yüküyle Visual Studio 2026
- Yalnızca güncelleyicinin son hâli için: **C++ ile masaüstü geliştirme** iş yükü

## Derleme

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

Program `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64` klasöründedir.

Depoda arka planlar, oyunların resimleri ve emülatörler bulunmaz. Derlediğiniz programı mevcut bir yüklemenin dosyalarıyla test etmek için `ORBISPRO_DATA` ortam değişkenine o yüklemenin klasörünü atayın:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Projeler

| Proje | İçerik |
|---|---|
| `OrbisPro` | Uygulama (C#, WPF) |
| `OrbisProUpdate` | 0.4.1 ve önceki sürümler ile onarımlar için güncelleyici (C#, .NET olmadan çalışan tek dosya) |
| `LibOrbisPkg` | PS4 paketleri için [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg) kitaplığı, LGPL-3.0. Tarihler ve adlar artık Windows’un diline bağlı değildir |

## Güncelleyici

Bu komut, `OrbisProUpdate.exe` dosyasının son hâlini oluşturur:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro ve güncelleyici, `OrbisPro\Updates` klasöründeki kodu paylaşır. İkisi de kendi sürümünü deponun ana klasöründeki `LatestBuild.txt` ile karşılaştırır ve yanındaki `Update.zip` dosyasını yükler.

## Uygulamanın yapısı

| Klasör | İçerik |
|---|---|
| `Shell` | Pencere, sayfaları, iletişim kutuları, metin girişi ve mesajlar |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | Sayfalar |
| `Controls`, `Themes` | Ortak denetimler ve stiller |
| `Input` | Oyun kumandaları ve düğme simgeleri |
| `Emulators` | Her emülatör için bir sınıf: klasörler, dosya türleri, komut satırı, BIOS kontrolleri ve en son sürümünün yeri |
| `Updates` | Yeni sürümleri indirir, kontrol eder ve yükler. Güncelleyicinin de bir parçasıdır |
| `Services` | Arayüzü olmayan her şey: kitaplık, disk görüntüleri, oyun arama, oturumlar, ağ, ses |
| `Tasks` | Arka planda indirmeler, kopyalamalar ve yüklemeler |
| `Config` | INI, TOML, YAML, JSON ve diğer ayar dosyaları için düzenleyiciler |
| `Localization` | Tüm dillerdeki metinler, yazı tipleri ve yazı yönü |
| `Typing` | Ekran klavyesinin tuşları ve Korece, Japonca ve Çince için kurallar |

Kodu sade tutan birkaç kural:

- Tek bir pencere vardır. Her sayfa `OrbisPage` sınıfından türer ve düğmelerini `OnButton` üzerinden alır. Klavye, fare ve oyun kumandalarının hepsi `PadButton` olarak gelir.
- Yavaş işler arka planda çalışır. Birkaç saniyeden uzun süren işler `BackgroundTask` sınıfından türer.
- Metinlerin yeri kod değil, `Localization` klasörüdür.
- Uyarılar hata sayılır.

## Dil ekleme

`xx` dil kodunun yerini tutar, örneğin `fr` veya `pt-BR`.

1. `OrbisPro\Localization\Strings.resx` dosyasını `Strings.xx.resx` adıyla kopyalayın ve değerleri çevirin. `{0}` gibi yer tutucuları koruyun.
2. `OrbisPro\Localization\Options.resx` dosyasını `Options.xx.resx` adıyla kopyalayın. Bu dosya emülatör ayarlarının metinlerini içerir. Anahtar, İngilizce metindir. `|` işaretinden sonraki sözcük yalnızca anahtarı açıklar. Bu sözcüğü çeviriye yazmayın.
3. `OrbisProUpdate\Texts\en.txt` dosyasını `xx.txt` adıyla kopyalayın ve güncelleyicinin metinlerini çevirin.
4. Dil kodunu `LanguageCodes.cs` dosyasına, dilin adını `Loc.cs` içindeki `Languages` listesine ve dil kodunu `OrbisPro.csproj` içindeki `SatelliteResourceLanguages` değerine ekleyin.
5. Ekran klavyesinin tuşlarını `Typing\KeyboardLayout.cs` dosyasına, konsolların bu dil için kullandığı numarayı `Emulators\ConsoleLanguage.cs` dosyasına ekleyin.

Bir metin eksikse yerine İngilizcesi kullanılır. Sağdan sola yazılan diller için başka bir şey gerekmez: Pencere, sayfalarını kendisi aynalar.

## Emülatör ayarlarını değiştirme

Emülatör ayarlarının sayfaları `Settings\Definitions` klasöründeki JSON dosyalarından gelir. Her girdi, emülatörün ayar dosyasındaki bölümü ve anahtarı belirtir:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

Metinler İngilizcedir. Çevirileri `Localization` klasöründeki `Options` dosyalarındadır.

| Tür | Anlamı |
|---|---|
| `bool` | Açık veya kapalı |
| `choice` | `choices` altındaki değerlerin listesi |
| `number` | `min`, `max` ve `step` değerleri olan bir sayı |
| `text` | Serbest metin |
| `files` | `folder` içinde `pattern` ile eşleşen dosyalardan biri |
| `folder` | Kullanıcının seçtiği bir klasör |

## Emülatör ekleme

1. `Emulators` klasöründe `Emulator` sınıfından bir sınıf türetin. Bu sınıf klasörü, programı, konsolları, dosya türlerini ve indirme kaynağını belirtir ve komut satırını oluşturur.
2. Sınıfı `EmulatorCatalog` içine ekleyin.
3. Ayarları için `Settings\Definitions` klasörüne bir dosya ve `EmulatorSettings.cs` içine bir girdi ekleyin.
