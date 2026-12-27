import type { Dictionary } from '../i18n/en.ts';

/**
 * Older versions, the newest one first. Their descriptions are in the dictionaries under "changelog". Move the current version
 * here when a new one appears.
 */
export const history: readonly { readonly version: keyof Dictionary['changelog']['versions']; readonly date: string }[] = [
  { version: '0.4.1', date: '2025-04-21' },
  { version: '0.3.1', date: '2025-04-06' },
  { version: '0.2', date: '2024-04-05' },
  { version: '0.1', date: '2024-03-28' },
  { version: '0.0.1', date: '2023-03-05' },
];
