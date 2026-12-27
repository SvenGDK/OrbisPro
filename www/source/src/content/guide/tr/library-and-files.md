<!-- source: 7019ce54 -->
# Kitaplık ve dosyalar

## Kitaplık

Ana ekrandaki **Kitaplık** iki bölümden oluşur:

| Bölüm | İçerik |
|---|---|
| Kitaplık | Eklediğiniz her şey: PC oyunları, uygulamalar ve konsol oyunları |
| Yedekler | OrbisPro’nun yedek klasörlerinizde bulduğu konsol oyunları |

### PC oyunları ve uygulamalar ekleme

1. Kitaplığı açın ve Options düğmesine basın.
2. **Bilgisayarda oyun ara** veya **Bilgisayarda uygulama ara** seçeneğini seçin.
3. İstediklerinizi seçin ve onaylayın.

OrbisPro; Steam, Epic Games, GOG, Ubisoft Connect ve Xbox oyunlarını bulur. Seçtiğiniz sürücülerde `Games`, `Program Files` ve `Program Files (x86)` klasörlerini de tarar.

Eksik bir oyun varsa Dosya Yöneticisi’ni açın, oyunun `.exe` dosyasını seçin, Options düğmesine basın ve **Kitaplığa ekle** seçeneğini seçin.

### Konsol oyunları ekleme

1. Disk görüntülerinizi, ROM’larınızı veya ayıklanmış oyunlarınızı OrbisPro’nun `Games` klasörüne kopyalayın. Bu klasörde her konsol için bir klasör vardır.
2. **Kitaplık > Yedekler** bölümünü açın. OrbisPro dosyaları okur, oyunların adını ve konsolunu gösterir.
3. Bir oyunu kitaplığa ve ana ekrana eklemek için üçgen (Xbox kumandalarında Y, klavyede A) düğmesine basın.

Oyunlarınız başka yerlerde kalabilir. Yedekler listesinde Options düğmesine basın ve **Yedek klasörü ekle** seçeneğini seçin.

Bir yedeği kitaplığa eklemeden de doğrudan başlatabilirsiniz. Seçeneklerindeki **Şununla başlat**, yalnızca bu başlatma için başka bir emülatör kullanır.

Bir oyunu çalıştırabilen birden fazla emülatör yüklediyseniz oyunun seçeneklerini kitaplıkta açın ve **Emülatör seç** seçeneğini seçin. Ayrıntılar: [Bir konsol için birden fazla emülatör](emulators.md#several-emulators-for-one-console).

OrbisPro, konsolu bulmak için dosyanın içeriğini okur. Bu nedenle bir PS2 oyunu da bir GameCube oyunu da `.iso` uzantılı olabilir. İçerik belirsizse OrbisPro size sorar. Birden fazla dosyası olan oyunlarda `.cue`, `.gdi` veya `.m3u` dosyasını kullanın.

### Kapaklar ve arka planlar

- PC oyunları: OrbisPro birçok oyunun resimlerini içerir. Diğer oyunlarda programın simgesi görünür.
- PS1 ve PS2 oyunları: OrbisPro kapağı internetten indirir.
- Klasör hâlindeki PS3, PS4, PS5, PSP ve PS Vita oyunları: Resimler oyunun kendisinden gelir.

Kendi resimlerinizi ekleyebilirsiniz. Resimlere programın veya oyunun adını verin:

| Resim | Klasör | `MyGame.exe` için dosya adı |
|---|---|---|
| Simge | `Assets\GameIcons` | `MyGame_icon.jpg` veya `MyGame_icon.png` |
| Arka plan | `Assets\GameBackgrounds` | `MyGame_BG.jpg` veya `MyGame_BG.png` |

Yeni resimleri yüklemek için ana ekranda F1 tuşuna (L1 ve R1 birlikte) basın.

## Dosya Yöneticisi

![Dosya Yöneticisi](images/file-browser.jpg)

Sürücüler ve OrbisPro klasörü soldadır. Başka birini seçmek için sol düğmesine basın.

Bir dosyayı seçtiğinizde OrbisPro onu uygun bölümüyle açar:

| Dosya | Ne olur |
|---|---|
| Program (`.exe`) | Başlar |
| Disk görüntüsü, ROM veya oyun klasörü | Uygun emülatörde başlar |
| PS4 veya PS5 paketi (`.pkg`) | [Paket yükleyici](emulators.md#ps4-and-ps5-packages) açılır |
| Video veya müzik | [Medya oynatıcı](media-and-web.md#media-player) açılır |
| Resim | [Resim görüntüleyici](media-and-web.md#picture-viewer) açılır |

Seçenekler menüsü daha fazlasını sunar:

- **Şununla başlat**: Emülatörü yalnızca bu başlatma için seçin.
- **Kitaplığa ekle**, **Uygulamalara ekle** ve **Bu klasördeki tüm oyunları ekle**.
- **Kopyala** ve **Taşı**: Bir veya daha fazla öğe seçin, hedef klasörü açın ve **Yapıştır** seçeneğini seçin. Aynı ad zaten varsa OrbisPro iki dosyanın da saklanmasını mı yoksa eskisinin üzerine yazılmasını mı istediğinizi sorar.
- **Sil**: Onayınızdan sonra öğeyi Geri Dönüşüm Kutusu’na taşır.
- **Yeni klasör** ve **Bilgi**.
- **Windows’ta aç**: Windows’un bu dosyaya atadığı programı kullanır.

Farklı klasörlerden gelen aynı adlı öğelere numara eklenir, böylece hiçbir şey kaybolmaz. Sayfadan ayrıldığınızda kopyalama arka planda sürer. Kopyalama işlemlerini ana ekranda **İndirmeler** altında bulabilirsiniz.
