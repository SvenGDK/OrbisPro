/** Marks the current section in the list of contents. */

const links = new Map([...document.querySelectorAll<HTMLAnchorElement>('.guide-contents a')].map((link) => [decodeURIComponent(link.hash.slice(1)), link]));
const headings = [...document.querySelectorAll<HTMLElement>('.prose :is(h2, h3)[id]')].filter((heading) => links.has(heading.id));

function mark(): void {
  // The last heading above the upper third of the window belongs to the text that is read.
  const isAtEnd = innerHeight + scrollY >= document.documentElement.scrollHeight - 4;
  const current = isAtEnd ? headings.at(-1) : (headings.filter((heading) => heading.getBoundingClientRect().top < innerHeight / 3).at(-1) ?? headings[0]);
  for (const [id, link] of links) link.classList.toggle('current', id === current?.id);
}

if (headings.length > 0) {
  let waiting = false;
  addEventListener(
    'scroll',
    () => {
      if (waiting) return;
      waiting = true;
      requestAnimationFrame(() => {
        waiting = false;
        mark();
      });
    },
    { passive: true },
  );
  mark();
}
