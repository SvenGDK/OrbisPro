import type { Dictionary } from '../i18n/en.ts';

export type Maker = Exclude<keyof Dictionary['consoles']['makers'], 'all'>;
type Note = keyof Dictionary['consoles']['notes'];

export interface Emulator {
  readonly name: string;
  readonly website: string;
}

export interface GameConsole {
  readonly id: string;
  readonly name: string;
  /** Other names for the search. */
  readonly also: string;
  readonly maker: Maker;
  /** The preferred one comes first. */
  readonly emulators: readonly Emulator[];
  /** Version that is needed, when older ones cannot play the games. */
  readonly emulatorNote?: Note;
  readonly files: readonly string[];
  readonly folders?: boolean;
  readonly needs?: Note;
  readonly discs: 'yes' | 'no' | 'cartridge' | Note;
}

const emulators = {
  epsxe: { name: 'ePSXe', website: 'https://www.epsxe.com' },
  pcsx2: { name: 'PCSX2', website: 'https://pcsx2.net' },
  rpcs3: { name: 'RPCS3', website: 'https://rpcs3.net' },
  shadps4: { name: 'shadPS4', website: 'https://shadps4.net' },
  kytyps5: { name: 'KytyPS5', website: 'https://github.com/KytyPS5/KytyPS5' },
  sharpemu: { name: 'SharpEmu', website: 'https://sharpemu.app' },
  ppsspp: { name: 'PPSSPP', website: 'https://www.ppsspp.org' },
  vita3k: { name: 'Vita3K', website: 'https://vita3k.org' },
  dolphin: { name: 'Dolphin', website: 'https://dolphin-emu.org' },
  fusion: { name: 'Kega Fusion', website: 'https://segaretro.org/Kega_Fusion' },
  mednafen: { name: 'Mednafen', website: 'https://mednafen.github.io' },
  flycast: { name: 'Flycast', website: 'https://github.com/flyinghead/flycast' },
  xemu: { name: 'xemu', website: 'https://xemu.app' },
  xenia: { name: 'Xenia', website: 'https://xenia.jp' },
} satisfies Record<string, Emulator>;

/** Same facts as docs/emulators.md and docs/discs.md. */
export const consoles: readonly GameConsole[] = [
  { id: 'ps1', name: 'PlayStation', also: 'PS1 PSX PSone', maker: 'playstation', emulators: [emulators.epsxe], files: ['cue', 'bin', 'iso', 'img', 'ccd', 'mds', 'mdf', 'nrg', 'ecm'], needs: 'ps1', discs: 'yes' },
  { id: 'ps2', name: 'PlayStation 2', also: 'PS2', maker: 'playstation', emulators: [emulators.pcsx2], files: ['iso', 'bin', 'img', 'mdf', 'iso.gz', 'cso', 'chd', 'elf'], needs: 'ps2', discs: 'yes' },
  { id: 'ps3', name: 'PlayStation 3', also: 'PS3', maker: 'playstation', emulators: [emulators.rpcs3], files: ['iso'], folders: true, needs: 'ps3', discs: 'ps3Disc' },
  { id: 'ps4', name: 'PlayStation 4', also: 'PS4', maker: 'playstation', emulators: [emulators.shadps4, emulators.sharpemu], files: ['pkg'], folders: true, needs: 'ps4', discs: 'no' },
  { id: 'ps5', name: 'PlayStation 5', also: 'PS5', maker: 'playstation', emulators: [emulators.sharpemu, emulators.kytyps5], files: ['pkg', 'zar', 'exfat'], folders: true, discs: 'no' },
  { id: 'psp', name: 'PlayStation Portable', also: 'PSP', maker: 'playstation', emulators: [emulators.ppsspp], files: ['iso', 'cso', 'chd', 'pbp'], folders: true, discs: 'no' },
  { id: 'vita', name: 'PlayStation Vita', also: 'PS Vita PSV', maker: 'playstation', emulators: [emulators.vita3k], files: ['vpk'], folders: true, needs: 'vita', discs: 'cartridge' },
  { id: 'nes', name: 'NES', also: 'Nintendo Entertainment System Famicom', maker: 'nintendo', emulators: [emulators.mednafen], files: ['nes', 'fds'], needs: 'nes', discs: 'cartridge' },
  { id: 'snes', name: 'Super Nintendo', also: 'SNES Super Famicom', maker: 'nintendo', emulators: [emulators.mednafen], files: ['sfc', 'smc'], discs: 'cartridge' },
  { id: 'gameboy', name: 'Game Boy', also: 'Game Boy Color GB GBC', maker: 'nintendo', emulators: [emulators.mednafen], files: ['gb', 'gbc'], discs: 'cartridge' },
  { id: 'virtualboy', name: 'Virtual Boy', also: 'VB', maker: 'nintendo', emulators: [emulators.mednafen], files: ['vb'], discs: 'cartridge' },
  { id: 'gba', name: 'Game Boy Advance', also: 'GBA', maker: 'nintendo', emulators: [emulators.mednafen], files: ['gba'], discs: 'cartridge' },
  { id: 'gamecube', name: 'GameCube', also: 'Nintendo GameCube GC NGC', maker: 'nintendo', emulators: [emulators.dolphin], files: ['iso', 'gcm', 'rvz', 'wia', 'gcz', 'ciso', 'tgc', 'dol'], discs: 'no' },
  { id: 'wii', name: 'Wii', also: 'Nintendo Wii', maker: 'nintendo', emulators: [emulators.dolphin], files: ['iso', 'wbfs', 'rvz', 'wia', 'gcz', 'ciso', 'wad'], discs: 'no' },
  { id: 'mastersystem', name: 'Master System', also: 'SMS SG-1000 Mark III', maker: 'sega', emulators: [emulators.fusion], files: ['sms', 'sg', 'sc'], discs: 'cartridge' },
  { id: 'megadrive', name: 'Mega Drive', also: 'Genesis MD', maker: 'sega', emulators: [emulators.fusion], files: ['md', 'gen', 'smd', 'bin'], discs: 'cartridge' },
  { id: 'gamegear', name: 'Game Gear', also: 'GG', maker: 'sega', emulators: [emulators.fusion], files: ['gg'], discs: 'cartridge' },
  { id: 'megacd', name: 'Mega CD', also: 'Sega CD', maker: 'sega', emulators: [emulators.fusion], files: ['cue', 'iso'], needs: 'megacd', discs: 'yes' },
  { id: 's32x', name: '32X', also: 'Mega Drive 32X Genesis 32X', maker: 'sega', emulators: [emulators.fusion], files: ['32x'], discs: 'cartridge' },
  { id: 'saturn', name: 'Saturn', also: 'Sega Saturn', maker: 'sega', emulators: [emulators.mednafen], emulatorNote: 'saturnEmulator', files: ['cue', 'ccd', 'toc', 'm3u'], needs: 'saturn', discs: 'saturnDisc' },
  { id: 'dreamcast', name: 'Dreamcast', also: 'Sega Dreamcast DC', maker: 'sega', emulators: [emulators.flycast], files: ['cdi', 'gdi', 'chd', 'cue'], discs: 'dreamcastDisc' },
  { id: 'xbox', name: 'Xbox', also: 'original first Xbox', maker: 'xbox', emulators: [emulators.xemu], files: ['iso'], needs: 'xbox', discs: 'no' },
  { id: 'xbox360', name: 'Xbox 360', also: 'X360', maker: 'xbox', emulators: [emulators.xenia], files: ['iso', 'xex', 'zar'], discs: 'no' },
  { id: 'pcengine', name: 'PC Engine', also: 'TurboGrafx-16 TurboGrafx CD PCE NEC', maker: 'other', emulators: [emulators.mednafen], files: ['pce', 'sgx', 'cue'], needs: 'pce', discs: 'pceDisc' },
  { id: 'lynx', name: 'Atari Lynx', also: '', maker: 'other', emulators: [emulators.mednafen], files: ['lnx'], needs: 'lynx', discs: 'cartridge' },
  { id: 'ngp', name: 'Neo Geo Pocket', also: 'Neo Geo Pocket Color NGPC SNK', maker: 'other', emulators: [emulators.mednafen], files: ['ngp', 'ngc'], discs: 'cartridge' },
  { id: 'wonderswan', name: 'WonderSwan', also: 'WonderSwan Color Bandai WSC', maker: 'other', emulators: [emulators.mednafen], files: ['ws', 'wsc'], discs: 'cartridge' },
];
