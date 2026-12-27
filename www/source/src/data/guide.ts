import type { Dictionary } from '../i18n/en.ts';

export type Topic = keyof Dictionary['guide']['topics'];
type Group = keyof Dictionary['guide']['groups'];

/** Topics of the guide in reading order. The names are those of the files in the folder "docs". */
export const guide: readonly { readonly group: Group; readonly topics: readonly Topic[] }[] = [
  { group: 'start', topics: ['installation', 'first-start', 'controls'] },
  { group: 'use', topics: ['home-screen', 'library-and-files', 'media-and-web', 'settings'] },
  { group: 'games', topics: ['emulators', 'discs'] },
  { group: 'help', topics: ['folders', 'troubleshooting', 'building'] },
];

export const topics: readonly Topic[] = guide.flatMap((group) => group.topics);
