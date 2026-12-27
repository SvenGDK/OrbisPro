<!-- source: b08b7c34 -->
# Sorun giderme

## Günlük dosyaları

OrbisPro sorunları `System\Logs` klasörüne yazar. Her gün için bir dosya, güncelleyici için de `Update.log` dosyası vardır. [Sorun bildirirken](https://github.com/SvenGDK/OrbisPro/issues) ilgili dosyayı ekleyin. Dosyada bilgisayarınızdaki oyunların ve klasörlerin adları bulunur. Bu nedenle dosyayı yayımlamadan önce kontrol edin.

## Başlatma

| Sorun | Çözüm |
|---|---|
| Windows, .NET programının eksik olduğunu bildiriyor | [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) programını yükleyin |
| Hiçbir şey olmuyor | OrbisPro iki kez açılamaz. Programı görev çubuğunda arayın. Tepki vermiyorsa Görev Yöneticisi’nde `OrbisPro.exe` işlemini sonlandırın |
| OrbisPro bir güncellemeden sonra başlamıyor veya dosyalar eksik | OrbisPro klasöründeki `OrbisProUpdate.exe` dosyasını başlatın ve **Yeniden yükle** seçeneğini seçin. Ayrıntılar: [OrbisPro’yu onarma](installation.md#repair-orbispro) |
| Windows her başlatmada izin istiyor | OrbisPro’nun tüm klasörlerde arama yapması ve her programı başlatması için yönetici hakları gerekir |
| Arka plan karanlık kalıyor | Windows’un “N” sürümlerinde Medya Özellik Paketi gerekir. Bu paket yoksa arka plan olarak bir resim seçin |

## Oyun kumandası

| Sorun | Çözüm |
|---|---|
| Her düğme iki kez algılanıyor | DS4Windows ve benzeri programları kapatın. OrbisPro için bunlar gerekmez |
| Oyun kumandası tepki vermiyor | **Ayarlar > Oyun kumandası ayarları > Oyun kumandasını test et** sayfasını açın. Orada görünmüyorsa kabloyla bağlayın |
| PS3 oyun kumandası tepki vermiyor | DsHidMini sürücüsü gerekir. Ayrıntılar: [Kontroller](controls.md#special-controllers) |
| Yeni bir Bluetooth oyun kumandası eşleştirilemiyor | Işık hızla yanıp sönene kadar Share (Oluştur) ve PS düğmelerini basılı tutun. Oyun kumandasını bilgisayara yakın tutun. OrbisPro, Windows’un meşgul olduğunu bildirirse Bluetooth’u kapatıp yeniden açın veya bilgisayarı yeniden başlatın |
| Eşleştirilmiş bir Bluetooth oyun kumandası bağlanmıyor | PS veya Xbox düğmesine basın. Bağlantıyı oyun kumandasının kendisi başlatmalıdır |
| Simgeler oyun kumandasına uymuyor | **Ayarlar > Oyun kumandası ayarları > Düğme simgeleri** altında başka bir düzen seçin |
| Oyun kumandası OrbisPro’da çalışıyor ama bir oyunda çalışmıyor | Oyun kumandasını emülatörde ayarlayın: **Ayarlar > Emülatörler** sayfasını açın, önce emülatörü, ardından ilk satırı seçin, örneğin **RPCS3 emülatörünü aç** |

## Oyunlar

| Sorun | Çözüm |
|---|---|
| “Başladıktan hemen sonra kapandı” mesajı görünüyor | Emülatör bir sorunla karşılaştı. Emülatörün mesajını görmek için emülatörün kendisini açın ve oyunu oradan başlatın |
| “... bir hata nedeniyle kapandı” mesajı görünüyor | Emülatör, oyunun ihtiyaç duyduğu bir şeyi henüz desteklemiyor veya bir sorunla karşılaştı. Emülatör için güncelleme arayın ya da oyunun seçeneklerinden başka bir emülatör seçin |
| OrbisPro bir dosyayı yeniden adlandırmanızı istiyor | Bazı eski emülatörler yalnızca Windows dilinizin karakterlerini tanır. `.cue` dosyasını yeniden adlandırın, örneğin `Game.cue` olarak. Yanındaki dosyaların adlarını değiştirmeyin |
| Bir PS5 oyunu başlamıyor veya hatalar gösteriyor | **Ayarlar > Emülatörler > Emülatör kurulumu** altında diğer emülatörü veya güncellemesini yükleyin. Ardından oyunun seçeneklerinden bu emülatörü seçin |
| Bir BIOS dosyası eksik | Dosyayı mesajda gösterilen klasöre kopyalayın. Ayrıntılar: [Emülatörler](emulators.md#bios-files) |
| Bir PS3 görüntüsü başlamıyor | Şifreli görüntüler için bir anahtar gerekir. Ayrıntılar: [Emülatörler](emulators.md#ps3-disc-images) |
| RPCS3 geçici bir konumdan çalıştırılmaması gerektiğini bildiriyor | OrbisPro klasörünü geçici klasörlerin ve OneDrive klasörlerinin dışına taşıyın |
| Bir PC oyunu bulunamıyor | Oyunun `.exe` dosyasını Dosya Yöneticisi’nde ekleyin: Options düğmesine basın ve **Kitaplığa ekle** seçeneğini seçin |
| Bir yedek listede yok | **Kitaplık > Yedekler** bölümünü açın, Options düğmesine basın ve yedeğin klasörünü ekleyin. `.zip` ve `.7z` gibi arşivler önce ayıklanmalıdır |
| PS veya Xbox düğmesi oyundan ana ekrana döndürmüyor | Kendi koruması olan birkaç oyun diğer tüm programları engeller. Oyunu kendi menüsünden kapatın |
| Bir oyunun çevrimiçi bağlantısı aradan sonra kopuyor | Siz ana ekrandayken oyun tamamen durur. Oyunu yeniden başlatın |

## Ağ

| Sorun | Çözüm |
|---|---|
| Wi-Fi ağlarının listesi boş | Windows 11, ağları yalnızca konuma erişebilen programlara gösterir. Windows ayarlarında **Gizlilik ve güvenlik > Konum** sayfasını açın, **Konum hizmetleri** ve **Masaüstü uygulamalarının konumunuza erişmesine izin verin** seçeneklerini etkinleştirin |
| Bir Wi-Fi ağı kullanılamıyor | Kullanıcı adı veya sertifika isteyen ağlara önce bir kez Windows ayarlarından bağlanın. Bundan sonra OrbisPro da bağlanabilir |
| Bir emülatör indirilemiyor | GitHub saatte yalnızca 60 isteği yanıtlar. Daha sonra yeniden deneyin veya emülatörü web sitesinden indirip klasörüne kopyalayın |
| Dosya Yöneticisi’nde ağ sürücüleri görünmüyor | Windows, bağlı ağ sürücülerini yönetici haklarıyla çalışan programlardan gizler. Dosyaları yerel bir sürücüye kopyalayın |

## Yeni ayarlarla başlama

OrbisPro’yu kapatın ve `System\Settings.ini` dosyasını yeniden adlandırın. OrbisPro bundan sonra kurulumla başlar. Kitaplığınız korunur.
