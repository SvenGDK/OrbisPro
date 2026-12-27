<!-- source: d223ef57 -->
# 설치

## 필요한 것

| | 최소 | 권장 |
|---|---|---|
| 시스템 | Windows 10 버전 1809 또는 Windows 11, 64비트 | Windows 11, 64비트 |
| 프로세서 | AVX를 지원하는 4코어 | AVX2를 지원하는 6코어 이상 |
| 그래픽 카드 | OpenGL 4.3 | Vulkan 1.3 |
| 메모리 | 8 GB | 16 GB |
| 디스플레이 | 1280x720 | 1920x1080 이상 |

프로세서와 그래픽 카드는 에뮬레이터에 중요합니다. PS5 게임에는 Vulkan 1.3을 지원하는 빠른 PC가 필요합니다. OrbisPro 자체는 더 느린 PC에서도 실행됩니다.

먼저 다음 프로그램을 설치하세요.

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

다음 구성 요소는 일부 경우에만 필요합니다.

- 웹 브라우저에 필요한 [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/). Windows 11과 대부분의 Windows 10 PC에는 이미 있습니다.
- Windows “N” 에디션에서 움직이는 배경에 필요한 미디어 기능 팩(Media Feature Pack). Windows 설정의 선택적 기능에 있습니다.
- PS4의 글꼴을 원하는 경우 [SST 글꼴](https://font.download/font/sst). Windows에 설치하면 OrbisPro가 바로 사용합니다.

## OrbisPro 설치

1. [최신 버전](https://github.com/SvenGDK/OrbisPro/releases/latest)의 페이지를 열고 이름이 `OrbisPro`로 시작하는 모든 파일을 다운로드하세요.
2. 파일을 같은 폴더에 넣고 `.exe` 파일을 여세요. OrbisPro의 압축이 풀립니다.
3. 압축을 푼 폴더를 `D:\OrbisPro`처럼 공간이 충분한 드라이브로 옮기세요. OneDrive 폴더와 임시 폴더에서는 RPCS3가 시작되지 않으므로 피하세요.
4. `OrbisPro.exe`를 여세요.

시작할 때마다 Windows가 권한을 요청합니다. OrbisPro가 모든 폴더에서 게임을 검색하고 모든 프로그램을 시작하려면 관리자 권한이 필요합니다.

이제 [첫 시작](first-start.md)으로 넘어가세요. 콘솔용 에뮬레이터는 나중에 [OrbisPro가 설치합니다](emulators.md#install-and-update-emulators).

## 버전 0.4.1 이하에서 업데이트

홈 화면에서 **OrbisPro Update**를 여세요. OrbisPro가 업데이트 프로그램을 다운로드하고 시작한 다음 스스로 종료합니다. 업데이트 프로그램은 묻지 않고 다음 작업을 진행합니다.

1. 새 버전을 다운로드하고 검사합니다.
2. PC에 .NET Desktop Runtime 11이 없으면 Microsoft에서 받아 설치합니다.
3. 프로그램 파일을 교체하고 OrbisPro를 다시 시작합니다.

OrbisPro에서 업데이트를 확인할 수 없으면 [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe)를 다운로드하여 `OrbisPro.exe`가 있는 폴더에 복사한 후 그 폴더에서 실행하세요.

설정, 라이브러리, 게임, 에뮬레이터, 저장 데이터는 그대로 유지됩니다. 업데이트 프로그램은 OrbisPro에 더 이상 필요하지 않은 프로그램 파일을 제거합니다. 문제가 발생하면 이전 버전을 복원하며, 정전이 된 경우에도 마찬가지입니다.

## 이후 업데이트

홈 화면의 **OrbisPro 업데이트** 또는 **설정 > 시스템 > 업데이트 확인**을 여세요. OrbisPro가 새 버전을 다운로드하고 검사한 다음, 자체 파일을 교체하고 다시 시작합니다. 다운로드는 언제든지 취소할 수 있습니다.

## OrbisPro 복구

파일이 없거나 손상되어 OrbisPro가 시작되지 않나요? OrbisPro 폴더에 있는 `OrbisProUpdate.exe`를 실행하고 **다시 설치**를 선택하세요. 이 파일이 없으면 [다운로드하여](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) 폴더에 복사하세요. 설정과 게임은 그대로 유지됩니다.

PC가 꺼지는 등의 이유로 업데이트가 중단되었다면 OrbisPro 또는 `OrbisProUpdate.exe`를 실행하세요. 둘 다 업데이트하기 전의 버전을 복원합니다.

## OrbisPro 제거

OrbisPro 폴더를 삭제하세요. 에뮬레이터와 저장 데이터를 포함하여 OrbisPro가 저장하는 모든 것이 이 폴더에 있습니다.

세 가지 에뮬레이터는 다른 위치에도 데이터를 저장합니다.

| 에뮬레이터 | 위치 |
|---|---|
| ePSXe | 레지스트리 키 `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 이상 | `Documents\PCSX2`(PCSX2를 포터블 모드로 실행하지 않는 경우) |
| Vita3K | `%APPDATA%\Vita3K`(Vita3K를 포터블 모드로 실행하지 않는 경우) |
