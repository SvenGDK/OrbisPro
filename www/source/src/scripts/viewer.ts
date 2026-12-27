/** Shows screenshots in the full window. Without this script, the links open the picture itself. */

const dialog = document.querySelector<HTMLDialogElement>('.viewer');
const links = [...document.querySelectorAll<HTMLAnchorElement>('a[data-enlarge]')];

/** In Arabic and Hebrew, the next picture is on the left. */
const forward = document.documentElement.dir === 'rtl' ? -1 : 1;

if (dialog) {
  const area = dialog.querySelector<HTMLElement>('.viewer-picture')!;
  const caption = dialog.querySelector('p')!;
  let index = 0;

  const show = (next: number): void => {
    index = (next + links.length) % links.length;
    const link = links[index]!;
    // The same picture again. With the full width, the browser chooses a larger file.
    const picture = link.querySelector('picture')!.cloneNode(true) as HTMLPictureElement;
    for (const source of picture.querySelectorAll('source')) source.sizes = '100vw';
    area.replaceChildren(picture);
    caption.textContent = link.dataset['enlarge'] ?? '';
  };

  links.forEach((link, position) => {
    link.addEventListener('click', (event) => {
      if (event.ctrlKey || event.metaKey || event.shiftKey) return;
      event.preventDefault();
      show(position);
      dialog.showModal();
    });
  });
  dialog.querySelector('[data-previous]')!.addEventListener('click', () => show(index - 1));
  dialog.querySelector('[data-next]')!.addEventListener('click', () => show(index + 1));
  dialog.querySelector('[data-close]')!.addEventListener('click', () => dialog.close());
  area.addEventListener('click', () => dialog.close());
  dialog.addEventListener('keydown', (event) => {
    if (event.key === 'ArrowLeft') show(index - forward);
    if (event.key === 'ArrowRight') show(index + forward);
  });
  dialog.addEventListener('close', () => {
    area.replaceChildren();
    links[index]?.focus();
  });
}
