<!-- source: 8244e37b -->
# エミュレーター

OrbisProは、エミュレーターと呼ばれる別のプログラムを使って、ゲーム機のゲームを起動します。エミュレーターのインストール、アップデート、設定の変更は、すべてOrbisProから行えます。

## エミュレーターのインストールとアップデート

![エミュレーターのセットアップ](images/emulators.jpg)

1. **設定 > エミュレーター > エミュレーターのセットアップ**を開きます。すべてのエミュレーターと、足りないものが表示されます。
2. エミュレーターを選び、**インストール**を選択します。OrbisProが公式の配布元から最新バージョンをダウンロードし、ファイルを確認してから、エミュレーターのフォルダーに保存します。
3. アップデートを確認するには、□ボタン（XboxコントローラーではXボタン、キーボードではSキー）を押します。新しいバージョンがあるエミュレーターを選択すると、インストールできます。オプションメニューの**すべてのアップデートをインストール**を選択することもできます。

アップデートしても、設定、セーブデータ、BIOSファイルはそのまま残ります。PCSX2 1.6、Mednafen 0.9、オリジナル版のXeniaだけは、アップデートすると設定が初期値に戻ります。その場合は、アップデートの前にメッセージが表示されます。問題が発生した場合は、以前のバージョンに戻ります。OrbisProがアップデートをインストールするのは、指示したときだけです。

ゲームに必要なエミュレーターがない場合は、起動時に、インストールするかどうかを確認するメッセージが表示されます。

エミュレーターを自分でフォルダーにコピーすることもできます。

## 対応ゲーム機

| ゲーム機 | エミュレーター | `System\Emulators`の中のフォルダー | ファイル形式 |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue、bin、iso、img、ccd、mds、mdf、nrg、ecm。**エミュレーターを選んで起動**では、pbpとcdiにも対応 |
| PlayStation 2 | PCSX2 | `PCSX2` | iso、bin、img、mdf、iso.gz、cso、elf。バージョン1.7以降では、chdにも対応 |
| PlayStation 3 | RPCS3 | `rpcs3` | iso、ゲームフォルダー |
| PlayStation 4 | shadPS4 | `shadps4` | pkg（ゲームをインストール）、ゲームフォルダー |
| PlayStation 5 | KytyPS5 | `KytyPS5` | ゲームフォルダー、zar |
| PlayStation 5、PlayStation 4 | SharpEmu | `SharpEmu` | pkg（PS5のゲームをインストール）、ゲームフォルダー、zar、exfat |
| PSP | PPSSPP | `ppsspp` | iso、cso、chd、pbp、ゲームフォルダー |
| PS Vita | Vita3K | `vita3k` | vpk、ゲームフォルダー |
| GameCube、Wii | Dolphin | `Dolphin` | iso、gcm、rvz、wia、gcz、wbfs、ciso、tgc、wad、dol |
| Mega Drive、32X、Mega CD、Master System、Game Gear | Kega Fusion | `Fusion` | md、gen、smd、bin、32x、sms、gg、sg、sc、cue、iso |
| NES、SNES、Game Boy、Game Boy Advance、Virtual Boy、PC Engine、Neo Geo Pocket、Lynx、WonderSwan | Mednafen | `mednafen` | nes、fds、sfc、smc、gb、gbc、gba、vb、pce、sgx、cue、ngp、ngc、lnx、ws、wsc |
| Saturn | Mednafen 1.21以降 | `mednafen` | cue、ccd、toc、m3u |
| Dreamcast | Flycast | `Flycast` | cdi、gdi、chd、cue |
| Xbox | xemu | `xemu` | iso（ディスク全体のイメージとXISOイメージ） |
| Xbox 360 | Xenia CanaryまたはXenia | `Xenia` | iso、xex、zar、拡張子のないダウンロードゲーム |

Xeniaは、最初の起動時にメッセージを表示することがあります。マウスまたはキーボードで、一度だけ応答してください。

## 1つのゲーム機に複数のエミュレーターがある場合

PS5のゲームはKytyPS5とSharpEmuで、PS4のゲームはshadPS4とSharpEmuで動作します。選択していない場合、PS5のゲームにはSharpEmu、PS4のゲームにはshadPS4が使われます。両方をインストールしている場合は、使用するエミュレーターを選択できます。

- **ゲーム機のすべてのゲームに設定する**：**設定 > エミュレーター > 優先するエミュレーター**を開き、エミュレーターを選択します。
- **1つのゲームだけに設定する**：ゲームのオプションを開き、**エミュレーターを選択**を選びます。

ゲームのオプションの**情報**には、各エミュレーターでの動作状況が表示されます。表示されるのは、エミュレーターの開発者が結果を公開しているゲームのみです。

## PlayStation 5

PS5のエミュレーターは、まだ開発の初期段階です。プレイ可能なゲームもありますが、メニュー画面までしか進まないゲームや、まだ起動しないゲームもあります。ゲームに問題がある場合は、もう1つのエミュレーターを試してください。また、定期的に新しいバージョンをインストールしてください。

どちらのエミュレーターにも、Vulkan 1.3に対応したGPUと最新のドライバーが必要です。BIOSファイルとシステムソフトウェアは必要ありません。

- 展開済みのゲームを`Games\PS5`にコピーするか、**ライブラリー > バックアップ**でゲームのフォルダーを追加します。ゲームフォルダーには、`eboot.bin`ファイルが含まれています。
- `.zar`ファイルのゲームは両方のエミュレーターで、`.exfat`イメージはSharpEmuで起動します。
- SharpEmuのメニューを開くには、L1、R1、R3を同時に押し続けます。
- KytyPS5では、F2でフレームレートを表示し、F11でフルスクリーンを解除します。
- KytyPS5は、どのゲームでも13 GBの空きメモリが必要です。

## BIOSファイル

一部のエミュレーターには、ゲーム機のBIOSが必要です。OrbisProは、これらのファイルを提供していません。自分のゲーム機から、エミュレーターのフォルダーにコピーしてください。

| ゲーム機 | `System\Emulators`の中のフォルダー | ファイル |
|---|---|---|
| PlayStation | `ePSXe\bios` | `scph1001.bin`など |
| PlayStation 2 | `PCSX2\bios` | 4 MB以上のファイル（`SCPH-70012.bin`など） |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin`（日本）、`mpr-17933.bin`（その他のリージョン） |
| Xbox | `xemu` | `mcpx_1.0.bin`、`Complex_4627.bin`、`xbox_hdd.qcow2` |
| Mega CD | 任意 | Kega Fusionを開き、**Options > Set Config > Sega CD**でファイルを選択します。 |
| PlayStation 4 | `shadps4\user\sys_modules` | システムモジュール（一部のゲームで必要） |

PlayStation、PlayStation 2、XboxのBIOSファイルは、OrbisProが自動的に見つけます。ファイルがない場合は、正しいフォルダーを示すメッセージが表示されます。`xbox_hdd.qcow2`ファイルは、Xbox用の空のハードディスクです。[xemuのWebサイト](https://xemu.app/docs/required-files/)からダウンロードできます。

## PS3とPS Vitaのシステムソフトウェア

1. **設定 > エミュレーター > エミュレーターのセットアップ**を開き、RPCS3またはVita3Kを選択します。
2. **システムソフトウェアをダウンロード**を選択します。ファイルは、PlayStationの公式サーバーからダウンロードされます。
3. **システムソフトウェアをインストール**を選択します。RPCS3の場合は、RPCS3が開きます。確認メッセージにマウスまたはキーボードで応答し、インストールが終わったらRPCS3を閉じてください。Vita3Kの場合は、バックグラウンドでインストールされ、OrbisProに進行状況が表示されます。
4. PS Vitaの場合は、フォントパッケージでも同じ2つの操作を行います。

## PS Vitaのゲーム

最初の起動時は、ゲームがVita3Kにコピーされるため、時間がかかります。ゲームフォルダーでは、`sce_sys\package`の中に`work.bin`ファイルが必要です。このファイルには、ゲームのライセンスが含まれています。

## PS3のディスクイメージ

PS3のディスクイメージは、暗号化されていることがよくあります。その場合、RPCS3にはディスクの復号キーが必要です。復号キーは、イメージと同じ名前で、拡張子が`.dkey`または`.key`の小さなファイルです。

OrbisProは、次の場所にある復号キーを使用します。

- イメージと同じ場所
- イメージの隣、またはイメージのフォルダーの隣にあるフォルダー（例：`PS3\Images\Game.iso`の場合は`PS3\Keys`）
- `System\Emulators\rpcs3\data\redump`

復号済みのイメージと展開済みのゲームには、復号キーは必要ありません。

## PS4とPS5のパッケージ

1. ファイルブラウザーで`.pkg`ファイルを選択します。パッケージの内容と、各エミュレーターでの動作状況が表示されます。
2. **インストール**を選択します。インストールが終わると、ゲームがライブラリーに表示されます。

最初にゲームをインストールし、次にアップデートと追加コンテンツをインストールしてください。

PS5のパッケージは、SharpEmuでインストールされます。インストールしたゲームは、KytyPS5でも動作します。

PlayStation Storeのパッケージは、1台の本体用に暗号化されているため、PCでは開けません。その場合は、インストールの前にメッセージが表示されます。

## エミュレーターの設定

**設定 > エミュレーター**には、各エミュレーターの設定が表示されます。設定は、コントローラーで変更できます。OrbisProは、エミュレーターの元のファイルに設定を書き込み、該当する行だけを変更します。エミュレーターは、終了するときに自分の設定を保存します。そのため、設定を変更する前に、エミュレーターを終了してください。

新しい設定では、ゲーム機が対応していれば、OrbisProと同じ言語が使用されます。設定がないエミュレーターは、一度開くと設定を作成します。コントローラーの設定など、エミュレーター独自の画面を使用するには、リストの最初の項目（例：**RPCS3を開く**）を選択します。エミュレーターの画面が開きます。

Mednafenには、設定画面がありません。ゲームの実行中にAlt+Shift+1を押すと、コントローラーのボタンを1つずつ設定できます。
