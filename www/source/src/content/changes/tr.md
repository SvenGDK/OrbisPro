<!-- source: 407a2b54 -->
# Güncelleme v0.5.0

- OrbisPro C# ile yeniden yazıldı. Artık [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) gerekir.
- .NET Framework 3.5 ve DirectX End-User Runtime artık gerekmez.
- 0.4.1 sürümünün ayarları, kitaplığı, klasörleri, oyunları ve emülatörleri çalışmaya devam eder.
- Güncelleyici, .NET Desktop Runtime programını kendisi yükler. Güncelleme adımları: [Yükleme](docs/installation.md#update-from-version-041-or-older)

# Yeni
- KytyPS5 ve SharpEmu ile PlayStation 5 oyunları. Paketleri yükler, oyun klasörlerini ve .zar ile .exfat görüntülerini başlatır
- 14 emülatörü resmî kaynaklarından indirip yükler ve istediğinizde günceller. Oyun kayıtları ve BIOS dosyaları korunur
- Her konsol için tercih edilen emülatör, isterseniz tek bir oyun için başka bir emülatör
- PS4 ve PS5 oyunlarının her emülatörde ne kadar iyi çalıştığını gösterir
- Bir emülatör hata nedeniyle kapandığında bir mesaj gösterir ve başka bir emülatöre nasıl geçileceğini belirtir
- 18 dil: Arapça, Çince (Basitleştirilmiş, Geleneksel), Felemenkçe, İngilizce, Fransızca, Almanca, İbranice, İtalyanca, Japonca, Korece, Lehçe, Portekizce (Brezilya, Portekiz), Rusça, İspanyolca (İspanya, Latin Amerika) ve Türkçe (#14)
- Arapça ve İbranicede sağdan sola ilerleyen sayfalar
- PlayStation 4 ve 5, Nintendo Switch ve Steam oyun kumandaları doğrudan çalışır, Bluetooth üzerinden de. DS4Windows artık gerekmez
- DsHidMini sürücüsüyle PlayStation 3 oyun kumandaları, bazı modeller bu sürücü olmadan da çalışır
- Aynı anda en fazla sekiz oyun kumandası
- Sol çubuk, sağ çubuk ve bir düğme basılı tutulduğunda otomatik tekrar
- Düğme simgeleri kullanılan cihaza uyar
- Tüm işlevler için fare desteği, klavyede Enter, Esc, Boşluk ve F2
- Her sayfa her çözünürlüğe, en boy oranına ve Windows ölçeklendirmesine uyar
- xemu ile Xbox oyunları, Xenia ile Xbox 360 oyunları (#14) ve Flycast ile Dreamcast oyunları
- GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox ve Xbox 360 disklerini tanır (#13). Bilgisayar sürücüsünden hangilerinin başladığını [Diskler](docs/discs.md) sayfası gösterir
- Bir emülatörün sürücüden okuyamadığı diskleri kopyalar
- PS Vita sistem yazılımını arka planda yükler ve ilerlemeyi gösterir
- Yedekler: “Games” klasöründeki ve kendi klasörlerinizdeki konsol oyunlarını listeler
- Ana ekran menüsü: bildirimler, indirmeler, ayarlar ve güç menüsü (uyku modu, yeniden başlatma, kapatma)
- Web tarayıcısı dahil tüm metin alanları için tüm dillerin harflerini içeren ekran klavyesi
- Web tarayıcısı: sol çubukla yönetilen imleç, başlangıç sayfası, büyütme ve küçültme, indirmeler listesinde görünen indirmeler
- Medya oynatıcı: ses düzeyi, ses parçaları, altyazılar, hız, en boy oranı, müzik
- Resim görüntüleyici: büyütme ve küçültme, sonraki ve önceki resim
- Resim ve video klasörleri için galeri
- Güncellemeler OrbisPro içinde yüklenir. Her dosya kontrol edilir ve bir hatadan veya elektrik kesintisinden sonra eski sürüm geri gelir
- Yeni güncelleyici (OrbisProUpdate.exe): .NET gerektirmeyen tek dosya. Yarıda kalan indirmeleri sürdürür, eski sürümlerin kullanılmayan dosyalarını kaldırır ve OrbisPro’yu onarır
- “System\Logs” klasöründe günlük dosyaları

# Tamamlananlar
- Ana ekran: seçenekler menüsünde “Bilgi” ve “Bilgisayardan kaldır”
- Ayarlar: güncelleme, video, bildirimlerin ses düzeyi (artık sistem ses düzeyi), internet testi, bağlantı durumu, indirme klasörü, dört oyun kumandasının yoklama aralığı
- RPCS3, Mednafen ve Fusion için emülatör ayarları. Tüm emülatörlerin ayarları artık gerçek dosyalarından okunur ve bu dosyalara yazılır
- Dosya Yöneticisi: taşıma, yeni klasör, klasörleri içeriğiyle kopyalama, ilerleme ve iptal
- İndirmeler: ilerleme, iptal, bağlantı kesildikten sonra devam etme

# Düzeltmeler
- Wi-Fi olmayan bilgisayarlarda kurulumdan sonra ve her başlatmada çökme (#10, #12)
- Kurulum son sayfada tamamlanamıyordu (#11)
- Uygulamalar eklenemiyordu ve kaldırılan uygulamalar geri geliyordu (#15)
- “AutoScaling” seçildikten sonra her başlatmada çökme
- Oyuna ara verme ve devam etme hiç çalışmıyordu
- Disk görüntülerinin hangi konsola ait olduğu hiç tanınmıyordu
- OrbisPro bazı işlemlerden sonra, örneğin bir oyun başlatılamadığında tepki vermez oluyordu
- Bilgisayardan kaldırılmış oyunlar nedeniyle çökme
- İnternet bağlantısı yokken, Bluetooth bağdaştırıcısı yokken ve bir klasör açılamadığında çökme
- Oyun araması bazı bilgisayarlarda hiç bitmiyor ve tüm belleği kullanıyordu
- Pil göstergesi her zaman “kritik” durumunu gösteriyordu
- Hiç kaydedilmeyen ayarlar: yoklama aralığı, düğme düzeni, bildirimler
- PCSX2, PPSSPP ve Vita3K ayarlarına yanlış anahtarlar yazılıyordu
- Kopyalamalar hatalardan sonra “tamamlandı” olarak gösteriliyordu ve iptal edilemiyordu
- Tek bir pencereyi kapatmak tüm programı ve bütün pencerelerini kapatıyordu
- Güncellemeler, uygulama listesinin yerine ilk hâlini koyuyordu
- PKG yüklemesi hatalardan sonra başarı bildiriyor ve öğeleri iki kez oluşturuyordu
- Wi-Fi parolaları düz metin olarak saklanıyordu. Parolaları artık Windows saklar
- Bir Wi-Fi ağının bağlantısını kesmek, kayıtlı parolasını da siliyordu
- Bluetooth oyun kumandaları ve kulaklıklar bağlanamıyordu
- PS1 emülatörü, daha önce hiç açılmadığı bilgisayarlarda hemen kapanıyordu
- Kega Fusion, güncel Windows sürümlerinde tam ekranda yalnızca siyah bir görüntü gösteriyordu
- Kega Fusion her oyun kaydını kaybediyordu, çünkü ayarlarında başka bir bilgisayarın klasörü vardı
- Bazı emülatörler, adında özel karakterler olan oyunları açamıyordu
- Emülatör açıkken yapılan ayar değişiklikleri kayboluyordu

# İç değişiklikler
- Emülatör ayarlarının metinleri kendi kaynak dosyalarındadır
- VB.NET yerine C#, .NET 9 yerine .NET 11 ile yeniden yazıldı
- 25 pencerenin yerini, sayfaları olan tek bir pencere aldı
- Tüm metinler kaynak dosyalarında, tüm emülatör ayarları JSON dosyalarındadır
- Proje, depoda eksik olan dosyalara gerek kalmadan derlenir
- Değiştirilen paketler:
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> Windows’un Bluetooth işlevleri
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools ve orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> projenin kendi kodu
- Güncellenen paketler:
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
