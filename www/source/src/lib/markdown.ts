import { Marked, type Token, type Tokens } from 'marked';
import type { Links } from './links.ts';
import { isolate } from './mixed.ts';

export interface Heading {
  readonly id: string;
  readonly text: string;
  readonly depth: number;
}

/** Part of a page for the search. */
export interface Section {
  readonly id: string;
  readonly title: string;
  readonly text: string;
}

export interface Document {
  readonly title: string;
  readonly html: string;
  readonly headings: readonly Heading[];
  readonly sections: readonly Section[];
}

export interface DocumentOptions {
  /** Translates a link, for example "emulators.md#bios-files". */
  readonly link: (href: string) => string;
  /** Creates the HTML of a picture. */
  readonly picture?: (href: string, text: string) => Promise<string>;
  readonly headingLink: string;
  readonly isRightToLeft?: boolean;
  /** Anchors of the headings, in their order. Translations use those of the English page, so links work in every language. */
  readonly anchors?: readonly string[];
}

const escape = (text: string): string =>
  text.replaceAll('&', '&amp;').replaceAll('<', '&lt;').replaceAll('>', '&gt;').replaceAll('"', '&quot;');

const isExternal = (href: string): boolean => /^https?:/.test(href);

/** Links to other websites have a small arrow, except for numbers of reports such as "#14". */
function anchor(href: string, content: string): string {
  if (!isExternal(href)) return `<a href="${escape(href)}">${content}</a>`;
  return `<a href="${escape(href)}"${/^#\d+$/.test(content) ? '' : ' class="external"'} rel="noopener">${content}</a>`;
}

/** "Settings > System" is a way through the menus. Arrows are easier to read than the character. */
const way = (content: string): string =>
  content.includes(' &gt; ') ? `<strong class="way">${content.replaceAll(' &gt; ', ' <span aria-hidden="true">›</span> ')}</strong>` : `<strong>${content}</strong>`;

/** Folder names may continue in the next line after a backslash. */
const code = (text: string): string => (text.includes('\\') ? `<code class="folder">${escape(text).replace(/\\(?=.)/g, '\\<wbr>')}</code>` : `<code>${escape(text)}</code>`);

/** The same rules as on GitHub, so links with anchors work there and here. */
export const slug = (text: string): string =>
  text.trim().toLowerCase().replace(/[^\p{L}\p{M}\p{N}\p{Pc}\- ]/gu, '').replaceAll(' ', '-');

function plain(tokens: readonly Token[] | undefined): string {
  return (tokens ?? [])
    .map((token): string => {
      switch (token.type) {
        case 'table': {
          const table = token as Tokens.Table;
          return [table.header, ...table.rows].map((row) => row.map((cell) => plain(cell.tokens)).join(' ')).join('. ');
        }
        case 'list':
          return (token as Tokens.List).items.map((item) => plain(item.tokens)).join(' ');
        case 'code':
        case 'html':
        case 'image':
          return '';
        case 'space':
        case 'br':
          return ' ';
        default:
          return 'tokens' in token && token.tokens ? plain(token.tokens) : 'text' in token ? String(token.text) : '';
      }
    })
    .join('')
    .replace(/\s+/g, ' ');
}

/** Protects the English parts of a text that runs from right to left. */
function isolateToken(token: Token): void {
  if (token.type === 'text' && !('tokens' in token && token.tokens)) token.text = isolate(token.text as string);
}

/** Short text of the dictionaries: links, bold words and code. */
export function inline(text: string, links: Links): string {
  const parser = new Marked({
    walkTokens: links.isRightToLeft ? isolateToken : null,
    renderer: {
      link({ href, tokens }) {
        return anchor(isExternal(href) ? href : links.to(href), this.parser.parseInline(tokens));
      },
      strong({ tokens }) {
        return way(this.parser.parseInline(tokens));
      },
      codespan({ text: content }) {
        return code(content);
      },
    },
  });
  return parser.parseInline(text, { async: false });
}

/** Short text of the dictionaries without links and formats, for the search. */
export const textOf = (text: string): string => plain(new Marked().lexer(text)).trim();

/** Anchors of all headings of a page. */
export async function anchorsOf(source: string): Promise<readonly string[]> {
  const { headings } = await render(source, { link: (href) => href, headingLink: '' });
  return headings.map(({ id }) => id);
}

/** Complete page, for example from the folder "docs". */
export async function render(source: string, options: DocumentOptions): Promise<Document> {
  const headings: Heading[] = [];
  const pictures = new Map<string, string>();
  const used = new Map<string, number>();

  const parser = new Marked({
    async: true,
    async walkTokens(token) {
      if (options.isRightToLeft) isolateToken(token);
      if (token.type === 'image' && options.picture) pictures.set(token.href, await options.picture(token.href, token.text));
    },
    renderer: {
      heading({ tokens, depth, text }) {
        const count = used.get(text) ?? 0;
        used.set(text, count + 1);
        const id = options.anchors?.[headings.length] ?? slug(plain(tokens)) + (count > 0 ? `-${count}` : '');
        const name = plain(tokens).replaceAll(' > ', ' › ');
        headings.push({ id, text: name, depth });
        const content = this.parser.parseInline(tokens).replaceAll(' &gt; ', ' › ');
        return `<h${depth} id="${id}">${content} <a class="anchor" href="#${id}" aria-label="${escape(`${options.headingLink}: ${name}`)}">#</a></h${depth}>\n`;
      },
      link({ href, tokens }) {
        return anchor(options.link(href), this.parser.parseInline(tokens));
      },
      strong({ tokens }) {
        return way(this.parser.parseInline(tokens));
      },
      codespan({ text }) {
        return code(text);
      },
      image({ href }) {
        return pictures.get(href) ?? '';
      },
      paragraph({ tokens }) {
        const content = this.parser.parseInline(tokens);
        return tokens.length === 1 && tokens[0]?.type === 'image' ? content : `<p>${content}</p>\n`;
      },
      code({ text, lang }) {
        return `<pre tabindex="0"${lang ? ` data-language="${escape(lang)}"` : ''}><code>${escape(text)}</code></pre>\n`;
      },
      // The roles keep the meaning of the table when narrow screens show every row as a block.
      table({ header, rows }) {
        const labels = header.map((cell) => plain(cell.tokens));
        const hasHeader = labels.some((label) => label !== '');
        const head = header
          .map((cell, index) => (labels[index] ? `<th role="columnheader" scope="col">${this.parser.parseInline(cell.tokens)}</th>` : '<td role="cell"></td>'))
          .join('');
        const body = rows
          .map((row) => {
            const cells = row.map((cell, index) => {
              const content = this.parser.parseInline(cell.tokens);
              if (index === 0) return `<th role="rowheader" scope="row">${content}</th>`;
              return `<td role="cell"${labels[index] ? ` data-label="${escape(labels[index])}"` : ''}${content === '' ? ' class="empty"' : ''}>${labels[index] && content !== '' ? `<span>${content}</span>` : content}</td>`;
            });
            return `<tr role="row">${cells.join('')}</tr>`;
          })
          .join('\n');
        return `<table role="table" class="columns-${header.length}">${hasHeader ? `<thead role="rowgroup"><tr role="row">${head}</tr></thead>` : ''}<tbody role="rowgroup">${body}</tbody></table>\n`;
      },
    },
  });

  const tokens = parser.lexer(source.replace(/<!--[\s\S]*?-->/g, '').trimStart());
  const first = tokens.findIndex((token) => token.type === 'heading' && token.depth === 1);
  const title = first < 0 ? '' : plain((tokens[first] as Tokens.Heading).tokens);
  const content = tokens.filter((_, index) => index !== first);
  await Promise.all(parser.walkTokens(content, parser.defaults.walkTokens ?? (() => undefined)) as Promise<void>[]);
  const html = parser.parser(content);
  return { title, html, headings, sections: sectionsOf(content, title, headings) };
}

function sectionsOf(tokens: readonly Token[], title: string, headings: readonly Heading[]): Section[] {
  const sections: { id: string; title: string; text: string }[] = [{ id: '', title, text: '' }];
  let next = 0;
  for (const token of tokens) {
    if (token.type === 'heading') {
      const heading = headings[next++];
      sections.push({ id: heading?.id ?? '', title: heading?.text ?? '', text: '' });
    } else {
      const section = sections.at(-1);
      if (section) section.text = `${section.text} ${plain([token])}`.trim();
    }
  }
  return sections.filter((section) => section.text !== '' || section.id !== '');
}
