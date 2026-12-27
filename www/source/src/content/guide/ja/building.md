<!-- source: 5fdb34b8 -->
# ソースからビルドする

## ツール

- Windows 10バージョン1809以降（64ビット）
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- 任意：Visual Studio 2026と、ワークロード「**.NET デスクトップ開発**」
- アップデーターの完成版を作成する場合のみ：ワークロード「**C++ によるデスクトップ開発**」

## ビルド

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

プログラムは、`OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`に作成されます。

リポジトリには、背景、ゲームの画像、エミュレーターは含まれていません。インストール済みのOrbisProのファイルを使ってビルドをテストするには、環境変数`ORBISPRO_DATA`にそのフォルダーを設定します。

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## プロジェクト

| プロジェクト | 内容 |
|---|---|
| `OrbisPro` | アプリ本体（C#、WPF） |
| `OrbisProUpdate` | バージョン0.4.1以前からのアップデートと修復に使用するアップデーター（C#、.NETなしで動作する1つのファイル） |
| `LibOrbisPkg` | [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg)のPS4パッケージ用ライブラリー、LGPL-3.0。日付と名前がWindowsの言語に依存しないように変更しています。 |

## アップデーター

次のコマンドで、`OrbisProUpdate.exe`の完成版を作成します。

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisProとアップデーターは、`OrbisPro\Updates`のコードを共有しています。どちらも、自分のバージョンを、リポジトリのメインフォルダーにある`LatestBuild.txt`と比較し、同じ場所にある`Update.zip`をインストールします。

## アプリの構造

| フォルダー | 内容 |
|---|---|
| `Shell` | ウィンドウとその画面、ダイアログ、文字入力、メッセージ |
| `Home`、`Explorers`、`Multimedia`、`Queues`、`Dialogs`、`Settings`、`SystemSetup`、`EmulatorSetup` | 各画面 |
| `Controls`、`Themes` | 共通のコントロールとスタイル |
| `Input` | コントローラーとボタンのアイコン |
| `Emulators` | エミュレーターごとに1つのクラス：フォルダー、ファイル形式、コマンドライン、BIOSの確認、最新バージョンの入手先 |
| `Updates` | 新しいバージョンのダウンロード、確認、インストール。アップデーターでも使用します。 |
| `Services` | 画面を持たないすべての機能：ライブラリー、ディスクイメージ、ゲームの検索、セッション、ネットワーク、サウンド |
| `Tasks` | バックグラウンドでのダウンロード、コピー、インストール |
| `Config` | INI、TOML、YAML、JSONなどの設定ファイルの編集 |
| `Localization` | すべての言語のテキスト、フォント、書字方向 |
| `Typing` | スクリーンキーボードのキーと、韓国語、日本語、中国語の入力規則 |

コードを簡潔に保つためのルール：

- ウィンドウは1つだけです。すべての画面は`OrbisPage`を継承し、ボタンの入力を`OnButton`で受け取ります。キーボード、マウス、コントローラーの入力は、すべて`PadButton`として届きます。
- 時間のかかる処理は、バックグラウンドで実行します。数秒以上かかる処理は、`BackgroundTask`を継承します。
- テキストは、コードではなく`Localization`に入れます。
- 警告は、エラーとして扱います。

## 言語を追加する

`xx`は、`fr`や`pt-BR`などの言語コードを表します。

1. `OrbisPro\Localization\Strings.resx`を`Strings.xx.resx`にコピーし、値を翻訳します。`{0}`などのプレースホルダーは、そのまま残します。
2. `OrbisPro\Localization\Options.resx`を`Options.xx.resx`にコピーします。このファイルには、エミュレーターの設定のテキストが含まれています。英語のテキストがキーです。`|`の後ろの言葉はキーの説明なので、翻訳には含めません。
3. `OrbisProUpdate\Texts\en.txt`を`xx.txt`にコピーし、アップデーターのテキストを翻訳します。
4. 言語コードを`LanguageCodes.cs`に、言語の名前を`Loc.cs`の一覧`Languages`に、言語コードを`OrbisPro.csproj`の`SatelliteResourceLanguages`に追加します。
5. スクリーンキーボードのキーを`Typing\KeyboardLayout.cs`に、ゲーム機で使用される言語の番号を`Emulators\ConsoleLanguage.cs`に追加します。

テキストがない場合は、英語が使用されます。右から左に書く言語でも、追加の作業は必要ありません。ウィンドウが、画面を自動的に左右反転します。

## エミュレーターの設定を変更する

エミュレーターの設定画面は、`Settings\Definitions`のJSONファイルから作成されます。各項目には、エミュレーターの設定ファイルのセクションとキーを記述します。

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

テキストは、英語で記述します。翻訳は、`Localization`フォルダーの`Options`ファイルにあります。

| 種類 | 意味 |
|---|---|
| `bool` | オンまたはオフ |
| `choice` | `choices`にある値の一覧 |
| `number` | `min`、`max`、`step`を持つ数値 |
| `text` | 自由に入力できるテキスト |
| `files` | `folder`の中で、`pattern`に一致するファイルのいずれか |
| `folder` | ユーザーが選択するフォルダー |

## エミュレーターを追加する

1. `Emulators`フォルダーで、`Emulator`を継承するクラスを作成します。このクラスでフォルダー、プログラム、ゲーム機、ファイル形式、ダウンロード元を指定し、コマンドラインを作成します。
2. クラスを`EmulatorCatalog`に追加します。
3. 設定画面を作成するには、`Settings\Definitions`にファイルを、`EmulatorSettings.cs`に項目を追加します。
