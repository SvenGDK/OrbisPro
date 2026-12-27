/** Descriptions for search engines, see https://schema.org. */
import { texts, type Language } from '../i18n/index.ts';
import { address, issues, latestRelease, repository, version } from '../site.ts';
import { absolute, pathOf } from './links.ts';
import { inline } from './markdown.ts';
import type { Links } from './links.ts';

const author = { '@type': 'Person', name: 'SvenGDK', url: 'https://github.com/SvenGDK' };

export const website = (language: Language) => ({
  '@type': 'WebSite',
  '@id': `${address}#website`,
  name: 'OrbisPro',
  url: absolute(pathOf(language, '')),
  inLanguage: language,
  publisher: author,
});

export const application = (language: Language, url: string) => {
  const t = texts(language);
  return {
    '@type': 'SoftwareApplication',
    '@id': `${address}#orbispro`,
    name: 'OrbisPro',
    description: t.home.description,
    url,
    image: absolute(`social/orbispro-${language}.png`),
    screenshot: absolute(`social/orbispro-${language}.png`),
    applicationCategory: 'GameApplication',
    applicationSubCategory: 'Game launcher, media center',
    operatingSystem: 'Windows 10, Windows 11',
    processorRequirements: 'x64, 4 cores',
    memoryRequirements: '8 GB',
    softwareRequirements: '.NET Desktop Runtime 11',
    softwareVersion: version,
    releaseNotes: absolute(pathOf(language, 'changelog/')),
    downloadUrl: latestRelease,
    installUrl: absolute(pathOf(language, 'download/')),
    softwareHelp: { '@type': 'CreativeWork', url: absolute(pathOf(language, 'guide/')) },
    discussionUrl: issues,
    sameAs: repository,
    inLanguage: ['en', 'de', 'ru'],
    isAccessibleForFree: true,
    offers: { '@type': 'Offer', price: '0', priceCurrency: 'EUR' },
    featureList: t.features.groups.flatMap((group) => group.items.map((item) => item.title)),
    author,
  };
};

/** Way from the home page to the current page. */
export const breadcrumbs = (language: Language, steps: readonly { name: string; page: string }[]) => ({
  '@type': 'BreadcrumbList',
  itemListElement: [{ name: 'OrbisPro', page: '' }, ...steps].map(({ name, page }, index) => ({
    '@type': 'ListItem',
    position: index + 1,
    name,
    item: absolute(pathOf(language, page)),
  })),
});

export const article = (language: Language, headline: string, description: string, url: string) => ({
  '@type': 'TechArticle',
  headline,
  description,
  url,
  inLanguage: language,
  about: { '@id': `${address}#orbispro` },
  isPartOf: { '@id': `${address}#website` },
  author,
});

export const questions = (language: Language, links: Links) => ({
  '@type': 'FAQPage',
  inLanguage: language,
  mainEntity: texts(language).faq.groups.flatMap((group) =>
    group.items.map(({ question, answer }) => ({
      '@type': 'Question',
      name: question,
      // Links in the answer have to be complete, because search engines show it on their own pages.
      acceptedAnswer: { '@type': 'Answer', text: inline(answer, { ...links, to: (target) => absolute(pathOf(language, target)) }) },
    })),
  ),
});
