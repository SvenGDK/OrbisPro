<!-- source: f5982af7 -->
# フォルダーとファイル

OrbisProは、すべてのデータを自分のフォルダーに保存します。

| フォルダーまたはファイル | 内容 |
|---|---|
| `OrbisPro.exe`とその他のファイル | プログラム |
| `Apps\AppsList.json` | アプリの一覧 |
| `Games\GamesList.json` | ゲームの一覧 |
| `Games\PS1`、`Games\PS2`など | ディスクイメージとROMの保存先 |
| `Assets\GameIcons`、`Assets\GameBackgrounds` | ゲームの画像。インターネットからダウンロードしたカバー画像は、`Assets\GameIcons\Covers`に保存されます。 |
| `System\Settings.ini` | OrbisProの設定 |
| `System\Folders.json` | ホーム画面のフォルダー |
| `System\Emulators` | エミュレーターとその設定、BIOSファイル、セーブデータ |
| `System\Backgrounds` | 動く背景 |
| `System\Downloads` | ダウンロードしたファイル（別のフォルダーを選択した場合を除く） |
| `System\Emulators\Versions.json` | OrbisProがインストールしたエミュレーターのバージョン |
| `System\Cache` | ゲームのタイトルの一覧、ゲームの画像、名前に特殊文字を含むゲームへのリンク、完了していないアップデート。OrbisProを終了しているときに削除できます。 |
| `System\WebView2` | WebブラウザーのCookieとその他のデータ |
| `System\Logs` | ログファイル |

## バックアップ

設定と登録した内容をバックアップするには、OrbisProを終了してから、次のファイルをコピーします。

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

セーブデータとBIOSファイルもバックアップするには、`System\Emulators`もコピーします。

## OrbisProを移動する

OrbisProを終了し、フォルダー全体を移動します。ライブラリーの項目には、ゲームの完全なパスが保存されています。移動したフォルダーの中にゲームがある場合は、ゲームをもう一度追加してください。

## 破損したファイル

OrbisProは、一覧のファイルを読み込めない場合、空の一覧で起動し、元のファイルに拡張子`.damaged`を付けて残します。このファイルは、テキストエディターで修復し、名前を元に戻すと使用できます。
