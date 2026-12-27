<!-- source: 5fdb34b8 -->
# 소스에서 빌드

## 도구

- Windows 10 버전 1809 이상, 64비트
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- 선택 사항: **.NET 데스크톱 개발** 워크로드가 포함된 Visual Studio 2026
- 완성된 업데이트 프로그램을 만들 때만 필요: **C++를 사용한 데스크톱 개발** 워크로드

## 빌드

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

프로그램은 `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`에 있습니다.

저장소에는 배경, 게임 이미지, 에뮬레이터가 들어 있지 않습니다. 기존에 설치된 OrbisPro의 파일로 빌드를 테스트하려면 환경 변수 `ORBISPRO_DATA`에 해당 폴더를 지정하세요.

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## 프로젝트

| 프로젝트 | 내용 |
|---|---|
| `OrbisPro` | 프로그램 본체(C#, WPF) |
| `OrbisProUpdate` | 버전 0.4.1 이하의 업데이트와 복구에 사용하는 업데이트 프로그램(C#, .NET 없이 실행되는 파일 하나) |
| `LibOrbisPkg` | [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg)의 PS4 패키지 라이브러리, LGPL-3.0. 날짜와 이름이 더 이상 Windows의 언어에 따라 달라지지 않습니다 |

## 업데이트 프로그램

다음 명령은 완성된 `OrbisProUpdate.exe`를 만듭니다.

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro와 업데이트 프로그램은 `OrbisPro\Updates`의 코드를 함께 사용합니다. 둘 다 자신의 버전을 저장소 최상위 폴더에 있는 `LatestBuild.txt`와 비교하고, 그 옆에 있는 `Update.zip`을 설치합니다.

## 프로그램 구조

| 폴더 | 내용 |
|---|---|
| `Shell` | 창, 페이지, 대화 상자, 텍스트 입력, 메시지 |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | 페이지 |
| `Controls`, `Themes` | 함께 사용하는 컨트롤과 스타일 |
| `Input` | 컨트롤러와 버튼 아이콘 |
| `Emulators` | 에뮬레이터마다 클래스 하나: 폴더, 파일 형식, 명령줄, BIOS 검사, 최신 버전의 위치 |
| `Updates` | 새 버전을 다운로드하고, 검사하고, 설치합니다. 업데이트 프로그램에도 들어 있습니다 |
| `Services` | 인터페이스가 없는 모든 부분: 라이브러리, 디스크 이미지, 게임 검색, 세션, 네트워크, 사운드 |
| `Tasks` | 백그라운드에서 진행되는 다운로드, 복사, 설치 |
| `Config` | INI, TOML, YAML, JSON 및 다른 설정 파일의 편집기 |
| `Localization` | 모든 언어의 텍스트, 글꼴, 쓰기 방향 |
| `Typing` | 화상 키보드의 키와 한국어, 일본어, 중국어 입력 규칙 |

코드를 단순하게 유지하는 몇 가지 규칙이 있습니다.

- 창은 하나입니다. 모든 페이지는 `OrbisPage`에서 파생되며 `OnButton`으로 버튼 입력을 받습니다. 키보드, 마우스, 컨트롤러의 입력은 모두 `PadButton`으로 전달됩니다.
- 느린 작업은 백그라운드에서 실행됩니다. 몇 초보다 오래 걸리는 작업은 `BackgroundTask`에서 파생됩니다.
- 텍스트는 코드가 아니라 `Localization`에 넣습니다.
- 경고는 오류로 처리됩니다.

## 언어 추가

`xx`는 `fr`이나 `pt-BR` 같은 언어 코드를 뜻합니다.

1. `OrbisPro\Localization\Strings.resx`를 `Strings.xx.resx`로 복사하고 값을 번역하세요. `{0}` 같은 자리 표시자는 그대로 두세요.
2. `OrbisPro\Localization\Options.resx`를 `Options.xx.resx`로 복사하세요. 이 파일에는 에뮬레이터 설정의 텍스트가 들어 있습니다. 영어 텍스트가 키입니다. `|` 뒤의 단어는 키를 설명할 뿐이므로 번역에 넣지 마세요.
3. `OrbisProUpdate\Texts\en.txt`를 `xx.txt`로 복사하고 업데이트 프로그램의 텍스트를 번역하세요.
4. `LanguageCodes.cs`에 언어 코드를, `Loc.cs`의 `Languages` 목록에 언어 이름을, `OrbisPro.csproj`의 `SatelliteResourceLanguages`에 언어 코드를 추가하세요.
5. `Typing\KeyboardLayout.cs`에 화상 키보드의 키를, `Emulators\ConsoleLanguage.cs`에 콘솔이 그 언어에 사용하는 번호를 추가하세요.

텍스트가 없는 곳에는 영어가 표시됩니다. 오른쪽에서 왼쪽으로 쓰는 언어에도 다른 작업은 필요하지 않습니다. 창이 페이지의 좌우를 자동으로 뒤집습니다.

## 에뮬레이터 설정 변경

에뮬레이터 설정 페이지는 `Settings\Definitions`에 있는 JSON 파일로 만들어집니다. 각 항목은 에뮬레이터 설정 파일의 섹션과 키를 지정합니다.

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

텍스트는 영어로 되어 있습니다. 번역은 `Localization` 폴더의 `Options` 파일에 있습니다.

| 유형 | 의미 |
|---|---|
| `bool` | 켬 또는 끔 |
| `choice` | `choices`에 있는 값의 목록 |
| `number` | `min`, `max`, `step`이 있는 숫자 |
| `text` | 자유로운 텍스트 |
| `files` | `folder`에 있고 `pattern`과 일치하는 파일 중 하나 |
| `folder` | 사용자가 선택하는 폴더 |

## 에뮬레이터 추가

1. `Emulators` 폴더에 `Emulator`에서 파생된 클래스를 만드세요. 이 클래스는 폴더, 프로그램, 콘솔, 파일 형식, 다운로드 위치를 지정하고 명령줄을 만듭니다.
2. 클래스를 `EmulatorCatalog`에 추가하세요.
3. 설정을 표시하려면 `Settings\Definitions`에 파일을, `EmulatorSettings.cs`에 항목을 추가하세요.
