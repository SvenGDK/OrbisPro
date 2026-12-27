<!-- source: 8244e37b -->
# 에뮬레이터

OrbisPro는 에뮬레이터라는 다른 프로그램으로 콘솔 게임을 시작합니다. OrbisPro에서 에뮬레이터를 설치하고 업데이트하고 설정을 변경할 수 있습니다.

## 에뮬레이터 설치 및 업데이트

![에뮬레이터 초기 설정](images/emulators.jpg)

1. **설정 > 에뮬레이터 > 에뮬레이터 초기 설정**을 여세요. 모든 에뮬레이터가 표시되고, 무엇이 없는지 알 수 있습니다.
2. 에뮬레이터를 선택하고 **설치**를 선택하세요. OrbisPro가 공식 배포처에서 최신 버전을 다운로드하고 검사한 후 해당 폴더에 넣습니다.
3. □버튼(Xbox 컨트롤러는 X, 키보드는 S)을 누르면 업데이트를 확인합니다. 새 버전이 있는 에뮬레이터를 선택하여 설치하거나, 옵션 메뉴에서 **모든 업데이트 설치**를 선택하세요.

업데이트해도 설정, 저장 데이터, BIOS 파일은 유지됩니다. PCSX2 1.6, Mednafen 0.9, Xenia 원래 버전만 업데이트 후 설정이 초기화되며, OrbisPro가 이를 미리 알려 줍니다. 문제가 발생하면 이전 버전으로 돌아갑니다. OrbisPro는 요청할 때만 업데이트를 설치합니다.

게임을 시작할 때 에뮬레이터가 없으면 OrbisPro가 설치할지 묻습니다.

에뮬레이터를 해당 폴더에 직접 복사할 수도 있습니다.

## 지원 콘솔

| 콘솔 | 에뮬레이터 | `System\Emulators`의 폴더 | 파일 형식 |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. **에뮬레이터를 선택하여 시작**을 사용하면 pbp와 cdi도 가능 |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf, 버전 1.7부터 chd |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, 게임 폴더 |
| PlayStation 4 | shadPS4 | `shadps4` | pkg(게임 설치), 게임 폴더 |
| PlayStation 5 | KytyPS5 | `KytyPS5` | 게임 폴더, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg(PS5 게임 설치), 게임 폴더, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, 게임 폴더 |
| PS Vita | Vita3K | `vita3k` | vpk, 게임 폴더 |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 이상 | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso(전체 디스크 이미지와 XISO 이미지) |
| Xbox 360 | Xenia Canary 또는 Xenia | `Xenia` | iso, xex, zar, 파일 확장자가 없는 다운로드 게임 |

Xenia는 맨 처음 시작할 때 안내 창을 표시할 수 있습니다. 마우스나 키보드로 한 번만 확인하면 됩니다.

## 한 콘솔에 여러 에뮬레이터 사용

PS5 게임은 KytyPS5와 SharpEmu에서, PS4 게임은 shadPS4와 SharpEmu에서 실행됩니다. 선택하지 않으면 PS5 게임에는 SharpEmu를, PS4 게임에는 shadPS4를 사용합니다. 둘 다 설치했다면 선택할 수 있습니다.

- **콘솔의 모든 게임에 적용:** **설정 > 에뮬레이터 > 우선 사용할 에뮬레이터**를 열고 하나를 선택하세요.
- **게임 하나에만 적용:** 게임의 옵션을 열고 **에뮬레이터 선택**을 선택하세요.

게임 옵션의 **정보**에는 게임이 각 에뮬레이터에서 얼마나 잘 실행되는지 표시됩니다. 에뮬레이터 제작자가 결과를 공개한 게임에만 표시됩니다.

## PlayStation 5

PS5 에뮬레이터는 아직 초기 단계입니다. 플레이할 수 있는 게임도 있지만, 메뉴까지만 실행되거나 아직 시작되지 않는 게임도 있습니다. 게임에 문제가 있으면 다른 에뮬레이터를 사용해 보고, 가끔 새 버전을 설치하세요.

두 에뮬레이터 모두 Vulkan 1.3을 지원하는 그래픽 카드와 최신 드라이버가 필요합니다. BIOS 파일과 시스템 소프트웨어는 필요하지 않습니다.

- 압축을 푼 게임을 `Games\PS5`에 복사하거나, **라이브러리 > 백업**에서 게임이 있는 폴더를 추가하세요. 게임 폴더에는 `eboot.bin` 파일이 들어 있습니다.
- `.zar` 파일로 된 게임은 두 에뮬레이터에서, `.exfat` 이미지는 SharpEmu에서 시작됩니다.
- SharpEmu의 메뉴를 열려면 L1, R1, R3를 함께 길게 누르세요.
- KytyPS5에서 F2 키를 누르면 프레임 속도가 표시되고, F11 키를 누르면 전체 화면 모드가 끝납니다.
- KytyPS5는 게임마다 13GB의 여유 메모리가 필요합니다.

## BIOS 파일

일부 에뮬레이터에는 콘솔의 BIOS가 필요합니다. OrbisPro는 이 파일을 제공하지 않습니다. 직접 소유한 콘솔에서 에뮬레이터의 폴더로 복사하세요.

| 콘솔 | `System\Emulators`의 폴더 | 파일 |
|---|---|---|
| PlayStation | `ePSXe\bios` | 예: `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | 4 MB 이상의 파일(예: `SCPH-70012.bin`) |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin`(일본), `mpr-17933.bin`(기타 지역) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin`, `xbox_hdd.qcow2` |
| Mega CD | 아무 폴더나 가능 | Kega Fusion을 열고 **Options > Set Config > Sega CD**에서 파일을 선택하세요 |
| PlayStation 4 | `shadps4\user\sys_modules` | 일부 게임에 필요한 시스템 모듈 |

PlayStation, PlayStation 2, Xbox의 BIOS 파일은 OrbisPro가 자동으로 찾습니다. 파일이 없으면 알맞은 폴더가 메시지에 표시됩니다. `xbox_hdd.qcow2` 파일은 Xbox용 빈 하드 디스크이며 [xemu 웹사이트](https://xemu.app/docs/required-files/)에서 다운로드할 수 있습니다.

## PS3 및 PS Vita 시스템 소프트웨어

1. **설정 > 에뮬레이터 > 에뮬레이터 초기 설정**을 열고 RPCS3 또는 Vita3K를 선택하세요.
2. **시스템 소프트웨어 다운로드**를 선택하세요. 파일은 공식 PlayStation 서버에서 받습니다.
3. **시스템 소프트웨어 설치**를 선택하세요. RPCS3는 창이 열립니다. 확인 창이 나타나면 마우스나 키보드로 확인하고, 설치가 끝나면 RPCS3를 닫으세요. Vita3K는 백그라운드에서 파일을 설치하며, 진행 상황은 OrbisPro에 표시됩니다.
4. PS Vita의 경우 글꼴 패키지로 두 단계를 반복하세요.

## PS Vita 게임

처음 시작할 때 게임을 Vita3K에 복사하므로 시간이 더 걸립니다. 게임 폴더의 `sce_sys\package`에는 `work.bin` 파일이 있어야 합니다. 이 파일에는 게임의 라이선스가 들어 있습니다.

## PS3 디스크 이미지

PS3 디스크 이미지는 암호화된 경우가 많습니다. 이때 RPCS3에는 디스크의 키가 필요합니다. 키는 이미지와 이름이 같고 확장자가 `.dkey` 또는 `.key`인 작은 파일입니다.

OrbisPro는 다음 위치 중 한 곳에 있는 키를 찾습니다.

- 이미지와 같은 폴더
- 이미지 옆 또는 이미지 폴더 옆에 있는 폴더(예: `PS3\Images\Game.iso`의 키는 `PS3\Keys`)
- `System\Emulators\rpcs3\data\redump`

암호화가 해제된 이미지와 압축을 푼 게임에는 키가 필요하지 않습니다.

## PS4 및 PS5 패키지

1. 파일 브라우저에서 `.pkg` 파일을 선택하세요. OrbisPro가 패키지의 내용과 게임이 에뮬레이터에서 얼마나 잘 실행되는지 표시합니다.
2. **설치**를 선택하세요. 설치가 끝나면 게임이 라이브러리에 나타납니다.

게임을 먼저 설치한 다음 업데이트와 추가 콘텐츠를 설치하세요.

PS5 패키지는 SharpEmu가 설치합니다. 설치한 게임은 KytyPS5에서도 실행됩니다.

PlayStation Store의 패키지는 콘솔 한 대에 맞춰 암호화되어 있어 어떤 PC에서도 열 수 없습니다. 이 경우 OrbisPro가 설치 전에 알려 줍니다.

## 에뮬레이터 설정

**설정 > 에뮬레이터**에는 에뮬레이터마다 설정이 있어 컨트롤러로 변경할 수 있습니다. OrbisPro는 에뮬레이터의 원래 설정 파일에 저장하며 해당 설정이 있는 줄만 변경합니다. 에뮬레이터는 종료할 때 자체 값을 저장하므로, 설정을 변경하기 전에 에뮬레이터를 종료하세요.

콘솔이 OrbisPro의 언어를 지원하면 새 설정은 그 언어로 시작됩니다. 설정이 없는 에뮬레이터는 한 번 열면 설정을 만듭니다. 컨트롤러 설정과 다른 특수한 창이 필요하면 목록의 첫 번째 항목(예: **RPCS3 열기**)을 선택하세요. 에뮬레이터 자체가 열립니다.

Mednafen에는 설정 창이 없습니다. 게임 실행 중에 Alt+Shift+1을 누르면 컨트롤러의 버튼을 하나씩 묻습니다.
