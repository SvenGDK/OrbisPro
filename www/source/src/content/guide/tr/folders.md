<!-- source: f5982af7 -->
# Klasörler ve dosyalar

OrbisPro her şeyi kendi klasöründe saklar.

| Klasör veya dosya | İçerik |
|---|---|
| `OrbisPro.exe` ve diğer dosyalar | Program |
| `Apps\AppsList.json` | Uygulamalarınız |
| `Games\GamesList.json` | Oyunlarınız |
| `Games\PS1`, `Games\PS2` ve diğerleri | Disk görüntüleriniz ve ROM’larınız için yer |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Oyunların resimleri. İnternetten indirilen kapaklar `Assets\GameIcons\Covers` klasöründedir |
| `System\Settings.ini` | OrbisPro ayarları |
| `System\Folders.json` | Ana ekrandaki klasörleriniz |
| `System\Emulators` | Emülatörler; ayarları, BIOS dosyaları ve oyun kayıtlarıyla birlikte |
| `System\Backgrounds` | Hareketli arka planlar |
| `System\Downloads` | İndirmeler, başka bir klasör seçmediyseniz |
| `System\Emulators\Versions.json` | OrbisPro’nun yüklediği emülatörlerin sürümleri |
| `System\Cache` | Oyun adlarının listeleri, oyunların resimleri, adı özel karakter içeren oyunların bağlantıları ve yarım kalan güncellemeler. Bu klasörü OrbisPro kapalıyken silebilirsiniz |
| `System\WebView2` | Web tarayıcısının çerezleri ve diğer verileri |
| `System\Logs` | Günlük dosyaları |

## Yedekleme

Kurulumunuzu yedeklemek için OrbisPro kapalıyken şu dosyaları kopyalayın:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Oyun kayıtları ve BIOS dosyaları için `System\Emulators` klasörünü de kopyalayın.

## OrbisPro’yu taşıma

OrbisPro’yu kapatın ve klasörün tamamını taşıyın. Kitaplıktaki öğeler, oyunun tam yolunu içerir. Oyunlarınız taşınan klasörün içindeyse onları kitaplığa yeniden ekleyin.

## Bozuk dosyalar

OrbisPro listelerinden birini okuyamazsa boş bir listeyle başlar ve eski dosyayı `.damaged` uzantısıyla saklar. Bu dosyayı bir metin düzenleyiciyle onarabilir ve eski adını geri verebilirsiniz.
