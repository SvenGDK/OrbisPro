import { defineConfig } from 'astro/config';
import { finish } from './scripts/finish.ts';

export default defineConfig({
  // The build changes all addresses to relative ones, see scripts/finish.ts. So the website works in every folder.
  site: 'https://svengdk.github.io',
  trailingSlash: 'always',
  compressHTML: true,
  build: { assets: 'assets', format: 'directory', inlineStylesheets: 'never' },
  devToolbar: { enabled: false },
  integrations: [finish()],
  vite: {
    build: {
      assetsInlineLimit: 0,
      modulePreload: false,
      // Browsers since 2023. Newer functions are extras that older browsers leave out.
      cssTarget: ['chrome111', 'edge111', 'firefox114', 'safari16.4'],
      target: ['chrome111', 'edge111', 'firefox114', 'safari16.4'],
    },
    environments: {
      client: {
        build: {
          rolldownOptions: {
            output: {
              // "hero.Ab12Cd34.js" instead of the long names that Astro gives to the scripts of components.
              entryFileNames: ({ name }) => `assets/${name.split('.')[0]?.toLowerCase().replaceAll('_', '')}.[hash].js`,
            },
          },
        },
      },
    },
  },
});
