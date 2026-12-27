<!-- source: 80309e4b -->
# 디스크

게임 디스크를 넣으면 OrbisPro가 홈 화면 맨 앞에 제목과 콘솔을 함께 표시합니다. 디스크를 선택하면 게임이 시작됩니다. 디스크는 옵션에서 꺼낼 수 있습니다.

| 콘솔 | 작동 방식 | 필요한 것 |
|---|---|---|
| PlayStation | 드라이브에서 ePSXe로 시작 | BIOS 파일 |
| PlayStation 2 | 드라이브에서 PCSX2로 시작 | BIOS 파일 |
| PlayStation 3 | 드라이브에서 RPCS3로 시작 | PS3 디스크를 읽을 수 있는 Blu-ray 드라이브, `System\Emulators\rpcs3\data\redump`에 있는 디스크의 키 |
| Mega CD | 드라이브에서 Kega Fusion으로 시작 | BIOS 파일 |
| PC Engine CD | OrbisPro가 디스크를 PC에 복사하고 게임을 라이브러리에 추가합니다. 이전 버전인 Mednafen 0.9만 드라이브에서 시작합니다 | `syscard3.pce` |
| Saturn | OrbisPro가 디스크를 PC에 복사하고 게임을 라이브러리에 추가합니다 | Mednafen 1.21 이상, BIOS 파일 |
| Dreamcast | CD-R 디스크만 드라이브에서 Flycast로 시작 | 없음 |

BIOS 파일에 관한 내용은 [에뮬레이터](emulators.md)를 참고하세요.

## PC 드라이브가 읽을 수 없는 디스크

- **Dreamcast(GD-ROM):** PC 드라이브는 정품 디스크의 작은 안쪽 부분만 읽습니다. 게임은 바깥쪽 부분에 있습니다. 디스크 이미지를 사용하세요.
- **GameCube 및 Wii:** PC 드라이브는 이 디스크를 읽지 못합니다. 디스크 이미지를 사용하세요.
- **Xbox 및 Xbox 360:** PC 드라이브는 이 디스크에서 게임을 찾지 못합니다. 디스크 이미지를 사용하세요.

## 디스크 복사

홈 화면에서 Saturn 또는 PC Engine 디스크를 선택하면 OrbisPro가 **디스크 복사** 페이지를 엽니다.

1. 복사를 확인하세요. 복사본은 `Games`에 있는 해당 콘솔의 폴더에 저장됩니다.
2. 복사가 끝날 때까지 기다리세요. 페이지에서 나가도 백그라운드에서 계속됩니다.
3. 라이브러리에서 게임을 시작하세요. 디스크는 더 이상 필요하지 않습니다.

디스크에 흠집이 있으면 복사가 중단될 수 있습니다. 디스크를 닦고 다시 시도하세요.
