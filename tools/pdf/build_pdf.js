// használat: node build_pdf.js <bemenet.html> <kimenet.pdf> <láblécszöveg>
const fs = require('fs');
const path = require('path');
const { chromium } = require('playwright');
const [,, input, output, footer = ''] = process.argv;
// A CSS méretei 100%-ra vannak megadva; a nyomtatási kép ennyire kicsinyítve fér el jól A4-en.
const SCALE = 0.9;
const REPO = 'https://github.com/JuhaszZoltan/AspNetCoreMvc2026';
const REF = process.env.NOTES_REF || 'main';
(async () => {
  const browser = await chromium.launch();
  const page = await browser.newPage();
  await page.goto('file://' + path.resolve(input));
  await page.evaluate(() => document.fonts.ready);
  // A repó fájljaira mutató relatív hivatkozás a PDF-ben a helyi mappára vinne: a GitHubra irányítjuk.
  // A kiadásnál a NOTES_REF a címke, így a PDF a saját változatát nyitja meg.
  const root = path.dirname(path.resolve(input));
  const hrefs = await page.evaluate(() => [...document.querySelectorAll('a[href]')]
    .map(a => a.getAttribute('href')).filter(h => !/^(#|[a-z]+:)/i.test(h)));
  const targets = {};
  for (const href of hrefs) {
    const file = path.join(root, decodeURI(href.split('#')[0]));
    if (!fs.existsSync(file)) { console.error(`FIGYELEM: nincs ilyen fájl: ${href}`); continue; }
    targets[href] = `${REPO}/${fs.statSync(file).isDirectory() ? 'tree' : 'blob'}/${REF}/${href}`;
  }
  await page.evaluate((targets) => {
    for (const a of document.querySelectorAll('a[href]')) {
      const target = targets[a.getAttribute('href')];
      if (target) a.href = target;
    }
  }, targets);
  // Ha valami szélesebb az oldalnál, a böngésző magától lekicsinyítené az egész oldalt: ezt jelezzük.
  const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
  if (overflow > 0) console.error(`FIGYELEM: a tartalom ${overflow}px-lel szélesebb az oldalnál.`);
  // A kimeneti minta (kódblokk) feladatonként külön blokkba kerül, hogy oldaltörés csak két feladat közé eshessen.
  await page.evaluate(() => {
    const start = /^\s*\d+\. feladat:/;
    for (const code of document.querySelectorAll('pre > code')) {
      const lines = code.textContent.replace(/\n$/, '').split('\n');
      if (lines.filter(l => start.test(l)).length < 2) continue;
      const groups = [];
      for (const line of lines) {
        if (start.test(line) || groups.length === 0) groups.push([]);
        groups[groups.length - 1].push(line);
      }
      code.textContent = '';
      code.parentElement.classList.add('task-output');
      for (const g of groups) {
        const block = document.createElement('span');
        block.className = 'task-out';
        const m = g[0].match(/^(\s*\d+\. feladat:)(.*)$/);
        if (m) {
          const label = document.createElement('b');
          label.textContent = m[1];
          block.append(label, m[2] + (g.length > 1 ? '\n' + g.slice(1).join('\n') : ''));
        } else {
          block.textContent = g.join('\n');
        }
        code.append(block);
      }
    }
  });
  await page.pdf({
    path: output, format: 'A4', printBackground: true, scale: SCALE,
    displayHeaderFooter: true, headerTemplate: '<span></span>',
    footerTemplate: `<div style="font-family:'Inter Display',Inter,'Segoe UI',Arial,sans-serif;font-size:6.6pt;letter-spacing:0.04em;width:100%;padding:0 16mm;display:flex;justify-content:space-between;color:#5d6878"><span>${footer}</span><span><span class="pageNumber"></span> / <span class="totalPages"></span></span></div>`,
    margin: { top: '14mm', bottom: '16mm', left: '16mm', right: '16mm' },
  });
  await browser.close();
  if (fs.readFileSync(output).includes('file:///')) console.error('FIGYELEM: a PDF-ben file:/// hivatkozás maradt.');
})();
