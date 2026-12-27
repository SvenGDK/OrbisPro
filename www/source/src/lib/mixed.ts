/**
 * Keeps the English parts of Arabic and Hebrew texts in order, like the class MixedText of OrbisPro. Without help, the sign at the
 * edge of a name such as ".NET", "C++" or "Runtime 11 (x64)" jumps to its other side, because the text around it runs from
 * right to left.
 */

/** Invisible characters that enclose a part with its own direction. */
const START = '\u2066';
const END = '\u2069';

const RIGHT_TO_LEFT = '\\u0590-\\u08FF\\uFB1D-\\uFDFF\\uFE70-\\uFEFC';
const WORD = `[^\\s{}«»“”״،؛؟${RIGHT_TO_LEFT}]+`;
const ENGLISH = new RegExp(`${WORD}(?: +${WORD})*`, 'g');
const PREFIX = new RegExp(`[${RIGHT_TO_LEFT}]`);
const LETTER = /[\p{L}\p{N}]/u;

export function isolate(text: string): string {
  if (text.includes(START)) return text;

  return text.replace(ENGLISH, (value, index: number) => {
    // The hyphen joins a Hebrew prefix to a name. It belongs to the prefix.
    let start = value[0] === '-' && index > 0 && PREFIX.test(text[index - 1]!) ? 1 : 0;
    let end = value.length;
    for (;;) {
      const [before, after] = findEdge(value.slice(start, end));
      if (before + after === 0) break;
      start += before;
      end -= after;
    }

    const name = value.slice(start, end);
    const isSimple = !name.includes(' ') && LETTER.test(name[0] ?? '') && LETTER.test(name.at(-1) ?? '');
    return !/[A-Za-z0-9]/.test(name) || isSimple ? value : value.slice(0, start) + START + name + END + value.slice(end);
  });
}

/** For the search, which compares the letters. */
export const withoutMarks = (text: string): string => text.replace(/[\u2066\u2069]/g, '');

const count = (text: string, character: string): number => text.split(character).length - 1;

/** Number of signs at the beginning and at the end that belong to the text around the name. */
function findEdge(name: string): [before: number, after: number] {
  if (name === '') return [0, 0];

  // The full stop of ".NET" is part of the name, the one of a sentence is not.
  if (' ,:;!?)'.includes(name[0]!) || (name[0] === '.' && !LETTER.test(name[1] ?? ''))) return [1, 0];
  if (' ,:;!?(.'.includes(name.at(-1)!)) return [0, 1];

  // Brackets around the complete part, or with their other half somewhere else.
  const closing = name[0] === '(' ? closingBracket(name) : 0;
  if (closing < 0) return [1, 0];
  if (closing > 0 && closing === name.length - 1) return [1, 1];
  if (name.at(-1) === ')' && count(name, '(') < count(name, ')')) return [0, 1];

  // A sign of its own, for example the dash between two names.
  const first = name.indexOf(' ');
  if (first > 0 && !LETTER.test(name.slice(0, first))) return [first, 0];
  const last = name.lastIndexOf(' ');
  return last > 0 && !LETTER.test(name.slice(last)) ? [0, name.length - last] : [0, 0];
}

function closingBracket(text: string): number {
  let depth = 0;
  for (let position = 0; position < text.length; position++) {
    if (text[position] === '(') depth++;
    if (text[position] === ')') depth--;
    if (depth === 0) return position;
  }
  return -1;
}
