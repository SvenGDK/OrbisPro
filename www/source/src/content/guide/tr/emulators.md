<!-- source: 8244e37b -->
# Emülatörler

OrbisPro, konsol oyunlarını başka programlarla, yani emülatörlerle başlatır. Emülatörleri yükleyebilir, güncelleyebilir ve ayarlarını değiştirebilir.

## Emülatörleri yükleme ve güncelleme

![Emülatör kurulumu](images/emulators.jpg)

1. **Ayarlar > Emülatörler > Emülatör kurulumu** sayfasını açın. Sayfa tüm emülatörleri listeler ve nelerin eksik olduğunu gösterir.
2. Bir emülatörü ve ardından **Yükle** seçeneğini seçin. OrbisPro en son sürümü resmî kaynaktan indirir, kontrol eder ve klasörüne koyar.
3. Güncellemeleri kontrol etmek için kare (Xbox kumandalarında X, klavyede S) düğmesine basın. Yeni sürümü olan bir emülatörü seçerek yükleyin veya seçenekler menüsünden **Tüm güncellemeleri yükle** seçeneğini seçin.

Güncelleme sırasında ayarlarınız, oyun kayıtlarınız ve BIOS dosyalarınız korunur. Yalnızca PCSX2 1.6, Mednafen 0.9 ve Xenia’nın özgün sürümü güncellemeden sonra yeni ayarlarla başlar. OrbisPro bunu önceden bildirir. Bir sorun çıkarsa eski sürüm geri gelir. OrbisPro güncellemeleri yalnızca siz istediğinizde yükler.

Başlattığınız oyunun emülatörü eksikse OrbisPro onu yüklemeyi önerir.

Bir emülatörü klasörüne kendiniz de kopyalayabilirsiniz.

## Desteklenen konsollar

| Konsol | Emülatör | `System\Emulators` içindeki klasör | Dosya türleri |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. **Şununla başlat** seçeneğiyle ayrıca pbp ve cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf ve 1.7 sürümünden itibaren chd |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, oyun klasörleri |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (oyunu yükler), oyun klasörleri |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Oyun klasörleri, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (PS5 oyunlarını yükler), oyun klasörleri, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, oyun klasörleri |
| PS Vita | Vita3K | `vita3k` | vpk, oyun klasörleri |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 veya sonrası | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (diskin tamamının görüntüleri ve XISO görüntüleri) |
| Xbox 360 | Xenia Canary veya Xenia | `Xenia` | iso, xex, zar ve dosya uzantısı olmayan indirilmiş oyunlar |

Xenia ilk açılışında bir bilgi mesajı gösterebilir. Bu mesajı bir kez fare veya klavyeyle yanıtlayın.

## Bir konsol için birden fazla emülatör

PS5 oyunları KytyPS5 ve SharpEmu ile, PS4 oyunları shadPS4 ve SharpEmu ile çalışır. Seçim yapmazsanız OrbisPro, PS5 oyunları için SharpEmu’yu, PS4 oyunları için shadPS4’ü kullanır. İkisini de yüklediyseniz birini seçebilirsiniz:

- **Bir konsolun tüm oyunları için:** **Ayarlar > Emülatörler > Tercih edilen emülatörler** sayfasını açın ve birini seçin.
- **Tek bir oyun için:** Oyunun seçeneklerini açın ve **Emülatör seç** seçeneğini seçin.

Bir oyunun seçeneklerindeki **Bilgi** sayfası, oyunun her emülatörde ne kadar iyi çalıştığını gösterir. Bunun için emülatörü geliştirenlerin o oyunun sonuçlarını yayımlamış olması gerekir.

## PlayStation 5

PS5 emülatörleri yenidir. Bazı oyunlar oynanabilir, bazıları yalnızca menüye ulaşır veya henüz başlamaz. Bir oyunda sorun varsa diğer emülatörü deneyin ve zaman zaman yeni sürümleri yükleyin.

Her iki emülatör için de Vulkan 1.3 destekli bir ekran kartı ve güncel bir ekran kartı sürücüsü gerekir. BIOS dosyası ve sistem yazılımı gerekmez.

- Ayıklanmış oyunları `Games\PS5` klasörüne kopyalayın veya kendi klasörlerini **Kitaplık > Yedekler** altında ekleyin. Oyun klasöründe `eboot.bin` dosyası bulunur.
- `.zar` dosyasındaki oyunlar iki emülatörde de başlar, `.exfat` görüntüleri SharpEmu ile başlar.
- SharpEmu menüsünü açmak için L1, R1 ve R3 düğmelerini basılı tutun.
- KytyPS5 ile oynarken kare hızını göstermek için F2, tam ekran modundan çıkmak için F11 tuşuna basın.
- KytyPS5, her oyun için 13 GB boş bellek gerektirir.

## BIOS dosyaları

Bazı emülatörler için konsolun BIOS’u gerekir. OrbisPro bu dosyaları sağlamaz. Dosyaları kendi konsolunuzdan emülatörün klasörüne kopyalayın.

| Konsol | `System\Emulators` içindeki klasör | Dosya |
|---|---|---|
| PlayStation | `ePSXe\bios` | Örneğin `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | 4 MB veya daha büyük dosya, örneğin `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japonya), `mpr-17933.bin` (diğer bölgeler) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` ve `xbox_hdd.qcow2` |
| Mega CD | Herhangi bir klasör | Kega Fusion programını açın ve dosyaları **Options > Set Config > Sega CD** altında seçin |
| PlayStation 4 | `shadps4\user\sys_modules` | Bazı oyunlar için gereken sistem modülleri |

OrbisPro; PlayStation, PlayStation 2 ve Xbox BIOS dosyalarını kendisi bulur. Bir dosya eksikse doğru klasörü belirten bir mesaj gösterir. `xbox_hdd.qcow2` dosyası, Xbox için boş bir sabit disktir. Bu dosyayı [xemu web sitesinden](https://xemu.app/docs/required-files/) indirebilirsiniz.

## PS3 ve PS Vita için sistem yazılımı

1. **Ayarlar > Emülatörler > Emülatör kurulumu** sayfasını açın ve RPCS3 veya Vita3K emülatörünü seçin.
2. **Sistem yazılımını indir** seçeneğini seçin. Dosya resmî PlayStation sunucusundan gelir.
3. **Sistem yazılımını yükle** seçeneğini seçin. RPCS3 kendi penceresinde açılır: Sorusunu fare veya klavyeyle onaylayın ve işlem bitince pencereyi kapatın. Vita3K dosyayı arka planda yükler ve OrbisPro ilerlemeyi gösterir.
4. PS Vita için iki adımı yazı tipi paketiyle tekrarlayın.

## PS Vita oyunları

İlk başlatmada oyun Vita3K içine kopyalanır, bu nedenle ilk başlatma daha uzun sürer. Oyun klasöründe `sce_sys\package` altında `work.bin` dosyası bulunmalıdır. Bu dosya oyunun lisansını içerir.

## PS3 disk görüntüleri

PS3 disklerinin görüntüleri çoğu zaman şifrelidir. Bu durumda RPCS3 için diskin anahtarı gerekir. Anahtar, görüntüyle aynı adı taşıyan ve `.dkey` veya `.key` uzantılı küçük bir dosyadır.

Anahtar şu yerlerden birindeyse OrbisPro onu bulur:

- görüntünün yanında
- görüntünün veya görüntü klasörünün yanındaki bir klasörde, örneğin `PS3\Images\Game.iso` için `PS3\Keys` klasöründe
- `System\Emulators\rpcs3\data\redump` klasöründe

Şifresi çözülmüş görüntüler ve ayıklanmış oyunlar için anahtar gerekmez.

## PS4 ve PS5 paketleri

1. Dosya Yöneticisi’nde bir `.pkg` dosyası seçin. OrbisPro paketin içeriğini ve oyunun emülatörlerde ne kadar iyi çalıştığını gösterir.
2. **Yükle** seçeneğini seçin. Yükleme bitince oyun kitaplıkta görünür.

Önce oyunu, ardından güncellemelerini ve ek içeriklerini yükleyin.

PS5 paketlerini SharpEmu yükler. Bundan sonra oyunlar KytyPS5 ile de çalışır.

PlayStation Store paketleri tek bir konsol için şifrelenmiştir ve hiçbir bilgisayar bunları açamaz. OrbisPro bunu yüklemeden önce bildirir.

## Emülatör ayarları

**Ayarlar > Emülatörler** sayfası her emülatörün ayarlarını listeler, böylece bunları oyun kumandasıyla değiştirebilirsiniz. OrbisPro ayarları emülatörün orijinal dosyalarına yazar ve yalnızca ilgili ayarın satırını değiştirir. Ayarlarını değiştirmeden önce emülatörü kapatın, çünkü emülatör kapanırken kendi değerlerini kaydeder.

Konsol, OrbisPro’nun dilini destekliyorsa yeni ayarlar bu dille başlar. Henüz ayarları olmayan bir emülatörü bir kez açtığınızda emülatör ayarlarını oluşturur. Oyun kumandaları ve diğer özel pencereler için listenin ilk satırını seçin, örneğin **RPCS3 emülatörünü aç**. Böylece emülatörün kendisi açılır.

Mednafen’in ayar penceresi yoktur. Çalışan bir oyunda Alt+Shift+1 tuşlarına bastığınızda Mednafen, oyun kumandasının düğmelerini sorar.
