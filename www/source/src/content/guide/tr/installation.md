<!-- source: d223ef57 -->
# Yükleme

## Gerekenler

| | En düşük | Önerilen |
|---|---|---|
| Sistem | Windows 10 sürüm 1809 veya Windows 11, 64 bit | Windows 11, 64 bit |
| İşlemci | AVX destekli 4 çekirdek | AVX2 destekli 6 veya daha fazla çekirdek |
| Ekran kartı | OpenGL 4.3 | Vulkan 1.3 |
| Bellek | 8 GB | 16 GB |
| Ekran | 1280x720 | 1920x1080 veya üstü |

İşlemci ve ekran kartı emülatörler için önemlidir. PS5 oyunları için Vulkan 1.3 destekli hızlı bir bilgisayar gerekir. OrbisPro’nun kendisi daha yavaş bilgisayarlarda da çalışır.

Önce bu programı yükleyin:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Bunlar yalnızca bazı durumlarda gerekir:

- Web tarayıcısı için [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/). Windows 11’de ve çoğu Windows 10 bilgisayarında zaten vardır.
- Windows’un “N” sürümlerinde hareketli arka planlar için Medya Özellik Paketi. Paketi Windows ayarlarındaki isteğe bağlı özelliklerde bulabilirsiniz.
- PS4 yazı tipini istiyorsanız [SST yazı tipi](https://font.download/font/sst). Bu yazı tipi Windows’a yüklenir yüklenmez OrbisPro onu kullanır.

## OrbisPro’yu yükleme

1. [En son sürümün sayfasını](https://github.com/SvenGDK/OrbisPro/releases/latest) açın ve adı `OrbisPro` ile başlayan tüm dosyaları indirin.
2. Dosyaları aynı klasöre koyun ve `.exe` dosyasını açın. Bu dosya OrbisPro’yu ayıklar.
3. Ayıklanan klasörü yeterli alanı olan bir sürücüye taşıyın, örneğin `D:\OrbisPro` konumuna. OneDrive klasörlerini ve geçici klasörleri kullanmayın, çünkü RPCS3 orada başlamaz.
4. `OrbisPro.exe` dosyasını açın.

Windows her başlatmada izin ister. OrbisPro’nun tüm klasörlerde oyun araması ve her programı başlatması için yönetici hakları gerekir.

[İlk başlatma](first-start.md) ile devam edin. Emülatörlere daha sonra sıra gelir: OrbisPro [onları sizin için yükler](emulators.md#install-and-update-emulators).

## 0.4.1 veya daha eski bir sürümden güncelleme

Ana ekranda **OrbisPro Update** uygulamasını açın. OrbisPro güncelleyiciyi indirip başlatır ve kendisi kapanır. Güncelleyici bundan sonra soru sormadan çalışır:

1. Yeni sürümü indirir ve kontrol eder.
2. Bilgisayarınızda yoksa Microsoft .NET Desktop Runtime 11 programını yükler.
3. Program dosyalarını değiştirir ve OrbisPro’yu yeniden başlatır.

Güncelleme araması çalışmazsa [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) dosyasını indirin, `OrbisPro.exe` dosyasının bulunduğu klasöre kopyalayın ve oradan başlatın.

Ayarlarınız, kitaplığınız, oyunlarınız, emülatörleriniz ve oyun kayıtlarınız olduğu gibi kalır. Güncelleyici, OrbisPro için artık gerekmeyen program dosyalarını kaldırır. Bir sorun çıkarsa eski sürümü geri yükler, elektrik kesintisinden sonra bile.

## Sonraki güncellemeler

Ana ekranda **OrbisPro Güncelleme** uygulamasını veya **Ayarlar > Sistem > Güncellemeleri kontrol et** sayfasını açın. OrbisPro yeni sürümü indirir, kontrol eder, kendi dosyalarını değiştirir ve yeniden başlar. İndirmeyi istediğiniz zaman iptal edebilirsiniz.

## OrbisPro’yu onarma

Dosyalar eksik veya bozuk olduğu için OrbisPro başlamıyor mu? OrbisPro klasöründeki `OrbisProUpdate.exe` dosyasını başlatın ve **Yeniden yükle** seçeneğini seçin. Dosya orada yoksa [indirin](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) ve klasöre kopyalayın. Ayarlarınız ve oyunlarınız korunur.

Bir güncelleme, örneğin bilgisayar kapatıldığı için yarıda kaldıysa OrbisPro’yu veya `OrbisProUpdate.exe` dosyasını başlatın. İkisi de güncellemeden önceki sürümü geri yükler.

## OrbisPro’yu kaldırma

OrbisPro klasörünü silin. Emülatörler ve oyun kayıtları dahil, OrbisPro’nun sakladığı her şey bu klasördedir.

Üç emülatör başka yerlerde de veri saklar:

| Emülatör | Yer |
|---|---|
| ePSXe | Kayıt defteri anahtarı `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 ve sonrası | `Documents\PCSX2`, PCSX2 taşınabilir modda çalışmıyorsa |
| Vita3K | `%APPDATA%\Vita3K`, Vita3K taşınabilir modda çalışmıyorsa |
