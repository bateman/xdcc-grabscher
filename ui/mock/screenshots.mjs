// Screenshots of every page against the mock server, for review in CI artifacts
import { chromium } from 'playwright';

const base = process.env.BASE ?? 'http://localhost:5558/v2';
const out = process.env.OUT ?? 'screenshots';
const pages = ['/networks', '/activity/queue', '/system/status'];
const browser = await chromium.launch();

for (const [scheme, viewport] of [['dark', { width: 1440, height: 900 }], ['light', { width: 390, height: 844 }]]) {
  const context = await browser.newContext({ viewport, colorScheme: scheme });
  const page = await context.newPage();
  page.on('pageerror', (error) => { console.error(error); process.exitCode = 1; });
  const shot = (name) => page.screenshot({ path: `${out}/${scheme}-${name}.png`, fullPage: true });

  await page.goto(base + '/');
  await shot('login');
  await page.fill('#password', 'test');
  await page.click('button[type=submit]');
  await page.waitForSelector('#main-content');

  await page.fill('input[type=search]', 'example movie');
  await page.click('button[type=submit]');
  await page.waitForSelector('table');
  await shot('search-packets');
  await page.click('text=Ask the networks');
  await page.waitForSelector('table');
  await shot('search-networks');

  for (const route of pages) {
    await page.goto(base + route);
    await page.waitForLoadState('networkidle');
    await shot(route.slice(1).replaceAll('/', '-'));
  }
  await context.close();
}

await browser.close();
