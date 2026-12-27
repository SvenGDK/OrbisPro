/** Filters the list of consoles by text and maker. */

const form = document.querySelector<HTMLFormElement>('.console-tools')!;
const search = form.querySelector<HTMLInputElement>('input[type="search"]')!;
const output = form.querySelector('output')!;
const cards = [...document.querySelectorAll<HTMLElement>('.console-card')];
const none = document.querySelector<HTMLElement>('[data-none]')!;

function filter(): void {
  const words = search.value.toLowerCase().split(/\s+/).filter(Boolean);
  const maker = new FormData(form).get('maker');
  let count = 0;
  for (const card of cards) {
    const text = card.dataset['search'] ?? '';
    const isShown = (maker === 'all' || card.dataset['maker'] === maker) && words.every((word) => text.includes(word));
    card.hidden = !isShown;
    if (isShown) count++;
  }
  output.textContent = form.dataset['count']!.replace('{0}', String(count));
  none.hidden = count > 0;
}

form.addEventListener('input', filter);
form.addEventListener('submit', (event) => event.preventDefault());
// The browser can restore the last input after the visitor returns to the page.
addEventListener('pageshow', filter);
