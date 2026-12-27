import type { APIRoute } from 'astro';
import { consoles } from '../../data/consoles.ts';
import { topics } from '../../data/guide.ts';
import { languagePaths, texts, type Language } from '../../i18n/index.ts';
import { readChanges, readText } from '../../lib/content.ts';
import { readTopic } from '../../lib/guide.ts';
import { linksFor } from '../../lib/links.ts';
import { textOf, type Section } from '../../lib/markdown.ts';
import { withoutMarks } from '../../lib/mixed.ts';

export const getStaticPaths = languagePaths;

/** All texts of one language for the search. scripts/search.ts describes the format. */
export const GET: APIRoute<{ language: Language }> = async ({ props: { language }, url }) => {
  const t = texts(language);
  const links = linksFor(url, language);
  const page = (p: string, title: string, sections: readonly Section[]) => ({ p, t: title, s: sections.map(({ id, title: heading, text }) => [id, heading, text]) });

  const { continue: resume, gamepad } = t.home;
  const { steps, requirements, existing, warning } = t.download;
  const [guide, changes, privacy, credits] = await Promise.all([
    Promise.all(topics.map(async (topic) => page(`guide/${topic}/`, t.guide.topics[topic].title, (await readTopic(topic, language, links)).sections))),
    readChanges(language, links),
    readText('privacy', language, links),
    readText('credits', language, links),
  ]);

  const pages = [
    ...guide,
    page('', 'OrbisPro', [
      { id: '', title: t.home.title, text: t.home.description },
      { id: 'continue', title: resume.title, text: resume.text },
      { id: 'gamepad', title: gamepad.title, text: gamepad.text },
    ]),
    page(
      'features/',
      t.features.title,
      t.features.groups.flatMap(({ id, items }) => items.map(({ title, text }) => ({ id, title, text }))),
    ),
    page(
      'consoles/',
      t.consoles.title,
      consoles.map((entry) => ({
        id: entry.id,
        title: entry.name,
        text: [entry.also, entry.emulators.map(({ name }) => name).join(' '), entry.files.map((file) => `.${file}`).join(' '), entry.needs && t.consoles.notes[entry.needs]].filter(Boolean).join('. '),
      })),
    ),
    page('download/', t.download.title, [
      { id: '', title: t.download.heading, text: [t.download.intro, steps.runtime.title, steps.files.title, textOf(steps.extract.text), textOf(steps.start.text), warning.title, textOf(warning.text)].join(' ') },
      { id: 'requirements', title: requirements.title, text: requirements.rows.map(({ name, minimum, recommended }) => `${name}: ${minimum}, ${recommended}`).join('. ') },
      { id: 'existing', title: existing.title, text: existing.items.map(({ title, text }) => `${title}: ${textOf(text)}`).join(' ') },
    ]),
    page(
      'faq/',
      t.site.faq,
      t.faq.groups.flatMap(({ items }) => items.map(({ id, question, answer }) => ({ id, title: question, text: textOf(answer) }))),
    ),
    page('changelog/', t.changelog.title, changes.sections),
    page('privacy/', t.privacy.title, privacy.sections),
    page('credits/', t.credits.title, credits.sections),
  ];
  return new Response(withoutMarks(JSON.stringify(pages)));
};
