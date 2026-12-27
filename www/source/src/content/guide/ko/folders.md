<!-- source: f5982af7 -->
# 폴더 및 파일

OrbisPro는 모든 것을 자체 폴더에 보관합니다.

| 폴더 또는 파일 | 내용 |
|---|---|
| `OrbisPro.exe` 및 다른 파일 | 프로그램 |
| `Apps\AppsList.json` | 추가한 앱 |
| `Games\GamesList.json` | 추가한 게임 |
| `Games\PS1`, `Games\PS2` 등 | 디스크 이미지와 ROM을 넣는 곳 |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | 게임 이미지. 인터넷에서 받은 커버는 `Assets\GameIcons\Covers`에 있습니다 |
| `System\Settings.ini` | OrbisPro의 설정 |
| `System\Folders.json` | 홈 화면의 폴더 |
| `System\Emulators` | 에뮬레이터와 설정, BIOS 파일, 저장 데이터 |
| `System\Backgrounds` | 움직이는 배경 |
| `System\Downloads` | 다운로드(다른 폴더를 선택하지 않은 경우) |
| `System\Emulators\Versions.json` | OrbisPro가 설치한 에뮬레이터의 버전 |
| `System\Cache` | 게임 제목 목록, 게임 이미지, 이름에 특수 문자가 있는 게임의 링크, 완료되지 않은 업데이트. OrbisPro를 종료한 상태에서 삭제할 수 있습니다 |
| `System\WebView2` | 웹 브라우저의 쿠키와 기타 데이터 |
| `System\Logs` | 로그 파일 |

## 백업

설정을 백업하려면 OrbisPro를 종료한 상태에서 다음 파일을 복사하세요.

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

저장 데이터와 BIOS 파일도 백업하려면 `System\Emulators`도 복사하세요.

## OrbisPro 옮기기

OrbisPro를 종료하고 폴더 전체를 옮기세요. 라이브러리의 항목에는 게임의 전체 경로가 들어 있습니다. 옮긴 폴더 안에 게임이 있으면 다시 추가하세요.

## 손상된 파일

OrbisPro가 목록 파일을 읽을 수 없으면 빈 목록으로 시작하고, 이전 파일은 이름 끝에 `.damaged`를 붙여 보관합니다. 텍스트 편집기로 이 파일을 고친 다음 원래 이름으로 되돌리면 됩니다.
