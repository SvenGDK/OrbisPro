<!-- source: d223ef57 -->
# インストール

## 必要なもの

| | 最小 | 推奨 |
|---|---|---|
| OS | Windows 10バージョン1809またはWindows 11（64ビット） | Windows 11（64ビット） |
| CPU | 4コア、AVX対応 | 6コア以上、AVX2対応 |
| GPU | OpenGL 4.3 | Vulkan 1.3 |
| メモリー | 8 GB | 16 GB |
| ディスプレイ | 1280x720 | 1920x1080以上 |

CPUとGPUの性能は、エミュレーターの動作に影響します。PS5のゲームには、Vulkan 1.3に対応した高速なPCが必要です。OrbisPro自体は、より性能の低いPCでも動作します。

最初に、次のプログラムをインストールしてください。

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

次のものは、必要な場合にのみインストールします。

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)：Webブラウザーに必要です。Windows 11と、ほとんどのWindows 10のPCには、すでにインストールされています。
- Media Feature Pack：Windowsの「N」エディションで動く背景を表示するために必要です。Windowsの設定の「オプション機能」からインストールできます。
- [SSTフォント](https://font.download/font/sst)：PS4と同じフォントで表示したい場合に必要です。Windowsにインストールすると、OrbisProがこのフォントを使用します。

## OrbisProをインストールする

1. [最新リリース](https://github.com/SvenGDK/OrbisPro/releases/latest)のページを開き、名前が`OrbisPro`で始まるファイルをすべてダウンロードします。
2. ファイルを同じフォルダーに保存し、`.exe`ファイルを開きます。OrbisProが展開されます。
3. 展開されたフォルダーを、空き容量が十分にあるドライブに移動します（例：`D:\OrbisPro`）。OneDriveのフォルダーと一時フォルダーは避けてください。これらの場所では、RPCS3が起動しません。
4. `OrbisPro.exe`を開きます。

OrbisProを起動するたびに、Windowsが許可を求めます。すべてのフォルダーでゲームを検索し、すべてのプログラムを起動するには、管理者権限が必要です。

続いて、[初回起動](first-start.md)に進んでください。ゲーム機のエミュレーターは、あとで[OrbisProがインストールします](emulators.md#install-and-update-emulators)。

## バージョン0.4.1以前からアップデートする

ホーム画面で**OrbisPro Update**（以前のバージョンは英語表示のみ）を開きます。OrbisProがアップデーターをダウンロードして起動し、OrbisPro自体は終了します。その後の処理は、自動的に進みます。

1. 新しいバージョンをダウンロードし、ファイルを確認します。
2. PCに.NET Desktop Runtime 11がない場合は、Microsoftからダウンロードしてインストールします。
3. プログラムファイルを置き換え、OrbisProをもう一度起動します。

OrbisProでのアップデートの確認がうまくいかない場合は、[OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe)をダウンロードし、`OrbisPro.exe`があるフォルダーにコピーして、そこから起動してください。

設定、ライブラリー、ゲーム、エミュレーター、セーブデータはそのまま残ります。アップデーターは、OrbisProで不要になったプログラムファイルを削除します。問題が発生した場合は、以前のバージョンに戻します。停電のあとでも復元できます。

## 次回以降のアップデート

ホーム画面で**OrbisProアップデート**を開くか、**設定 > システム > アップデートを確認**を選択します。OrbisProが新しいバージョンをダウンロードして確認し、プログラムファイルを置き換えて再起動します。ダウンロードは、いつでもキャンセルできます。

## OrbisProを修復する

ファイルの不足や破損が原因でOrbisProが起動しない場合は、OrbisProのフォルダーにある`OrbisProUpdate.exe`を起動し、**再インストール**を選択します。このファイルがない場合は、[ダウンロード](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe)して、OrbisProのフォルダーにコピーしてください。設定とゲームはそのまま残ります。

PCの電源が切れるなどして、アップデートが中断した場合は、OrbisProまたは`OrbisProUpdate.exe`を起動してください。どちらを起動しても、アップデート前のバージョンに戻ります。

## OrbisProを削除する

OrbisProのフォルダーを削除します。エミュレーターとそのセーブデータを含め、OrbisProが保存したデータは、すべてこのフォルダーに入っています。

3つのエミュレーターは、別の場所にもデータを保存します。

| エミュレーター | 保存先 |
|---|---|
| ePSXe | レジストリキー`HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7以降 | `Documents\PCSX2`（PCSX2がポータブルモードの場合を除く） |
| Vita3K | `%APPDATA%\Vita3K`（Vita3Kがポータブルモードの場合を除く） |
