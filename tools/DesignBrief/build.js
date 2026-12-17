// Builds Design_Brief.docx, Design_Brief.html and Design_Brief.md from content.js.
const fs = require('fs');
const path = require('path');
const docx = require('docx');
const C = require('./content.js');

const OUT = process.argv[2]; // DesignBrief folder
const FONT = 'Segoe UI';
const PAGE_W_PX = 642; // A4 width minus 2 cm margins at 96 dpi
const MAX_H_PX = 760;

function pngSize(file) {
  const b = fs.readFileSync(file);
  return { w: b.readUInt32BE(16), h: b.readUInt32BE(20) };
}
function fit(file, maxW) {
  const s = pngSize(file);
  let w = Math.min(maxW || PAGE_W_PX, s.w);
  let h = Math.round(s.h * w / s.w);
  if (h > MAX_H_PX) { h = MAX_H_PX; w = Math.round(s.w * h / s.h); }
  return { w, h };
}

// Inline **bold** and `code`.
function parts(text) {
  const out = [];
  const re = /(\*\*[^*]+\*\*|`[^`]+`)/g;
  let last = 0, m;
  while ((m = re.exec(text))) {
    if (m.index > last) out.push({ t: text.slice(last, m.index) });
    if (m[0].startsWith('**')) out.push({ t: m[0].slice(2, -2), b: true });
    else out.push({ t: m[0].slice(1, -1), c: true });
    last = re.lastIndex;
  }
  if (last < text.length) out.push({ t: text.slice(last) });
  return out;
}

// Numbering of headings.
const heads = [];
{
  let n1 = 0, n2 = 0;
  for (const b of C.blocks) {
    if (b.h1) { n1++; n2 = 0; b.num = `${n1}.`; b.id = `s${n1}`; heads.push(b); }
    else if (b.h2) { n2++; b.num = `${n1}.${n2}.`; b.id = `s${n1}_${n2}`; heads.push(b); }
  }
}
let figNo = 0;
for (const b of C.blocks) if (b.img) b.fig = ++figNo;

// Screenshot list for the appendix.
function listPngs(dir, rel) {
  return fs.readdirSync(dir).filter(f => f.endsWith('.png')).sort().map(f => rel + f);
}
const allShots = [
  ...listPngs(path.join(OUT, 'screens'), 'screens/'),
  ...listPngs(path.join(OUT, 'screens', 'bcu'), 'screens/bcu/'),
  ...listPngs(path.join(OUT, 'screens', 'icon'), 'screens/icon/'),
];

// ------------------------------------------------------------------ HTML
function esc(s) { return s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'); }
function htmlInline(t) {
  return parts(t).map(p => p.b ? `<strong>${esc(p.t)}</strong>` : p.c ? `<code>${esc(p.t)}</code>` : esc(p.t)).join('');
}
function buildHtml() {
  const h = [];
  h.push(`<!DOCTYPE html><html lang="uk"><head><meta charset="utf-8"><title>${esc(C.title)} — ${esc(C.subtitle)}</title><style>
@page { size: A4; margin: 18mm 18mm 18mm 18mm; }
body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 11pt; line-height: 1.45; color: #1b1e24; max-width: 180mm; margin: 0 auto; }
.title { page-break-after: always; padding-top: 70mm; }
.title h1 { font-size: 32pt; margin: 0; page-break-before: avoid; border: none; } .title .sub { font-size: 16pt; color: #3B82F6; margin: 6mm 0 12mm; }
.title p { margin: 1.5mm 0; color: #444; } .title img { width: 28mm; margin-bottom: 8mm; }
.toc { page-break-after: always; } .toc a { color: #1b1e24; text-decoration: none; } .toc .l2 { margin-left: 8mm; color: #444; }
.toc p { margin: 1mm 0; }
h1 { font-size: 20pt; color: #0F1115; border-bottom: 2px solid #3B82F6; padding-bottom: 2mm; page-break-before: always; margin-top: 0; }
h2 { font-size: 14pt; color: #1d2a44; margin-top: 7mm; page-break-after: avoid; }
figure { margin: 4mm 0 6mm; page-break-inside: avoid; text-align: center; }
figure img { max-width: 100%; max-height: 200mm; border: 1px solid #ccd; }
figcaption { font-size: 9.5pt; color: #444; margin-top: 1.5mm; text-align: left; }
table { border-collapse: collapse; width: 100%; margin: 3mm 0 5mm; font-size: 9.5pt; page-break-inside: auto; }
th, td { border: 1px solid #c9ced8; padding: 1.5mm 2mm; vertical-align: top; text-align: left; }
th { background: #E8EEF9; } tr { page-break-inside: avoid; }
code { font-family: Consolas, monospace; font-size: 9.5pt; background: #f0f2f5; padding: 0 1mm; }
ul, ol { padding-left: 7mm; } li { margin: 1mm 0; }
.shots { columns: 2; font-size: 9pt; font-family: Consolas, monospace; }
</style></head><body>`);
  h.push(`<div class="title"><img src="screens/icon/AppIcon.png" alt=""><h1>${esc(C.title)}</h1><div class="sub">${esc(C.subtitle)}</div>`);
  for (const m of C.meta) h.push(`<p>${esc(m)}</p>`);
  h.push('</div><div class="toc"><h2 style="margin-top:0">Зміст</h2>');
  for (const x of heads) h.push(`<p class="${x.h1 ? 'l1' : 'l2'}"><a href="#${x.id}">${x.num} ${esc(x.h1 || x.h2)}</a></p>`);
  h.push('</div>');
  for (const b of C.blocks) {
    if (b.h1) h.push(`<h1 id="${b.id}">${b.num} ${esc(b.h1)}</h1>`);
    else if (b.h2) h.push(`<h2 id="${b.id}">${b.num} ${esc(b.h2)}</h2>`);
    else if (b.p) h.push(`<p>${htmlInline(b.p)}</p>`);
    else if (b.ul) h.push('<ul>' + b.ul.map(i => `<li>${htmlInline(i)}</li>`).join('') + '</ul>');
    else if (b.ol) h.push('<ol>' + b.ol.map(i => `<li>${htmlInline(i)}</li>`).join('') + '</ol>');
    else if (b.img) {
      const s = fit(path.join(OUT, b.img), b.w);
      h.push(`<figure><img src="${b.img}" style="width:${(s.w / PAGE_W_PX * 100).toFixed(1)}%" alt=""><figcaption><strong>Рис. ${b.fig}.</strong> ${htmlInline(b.cap)} <span style="color:#888">(${b.img})</span></figcaption></figure>`);
    } else if (b.table) {
      const t = b.table;
      h.push('<table><colgroup>' + t.widths.map(w => `<col style="width:${w}%">`).join('') + '</colgroup><tr>' + t.head.map(x => `<th>${esc(x)}</th>`).join('') + '</tr>');
      for (const r of t.rows) h.push('<tr>' + r.map(c => `<td>${htmlInline(c)}</td>`).join('') + '</tr>');
      h.push('</table>');
    }
  }
  h.push('<div class="shots">' + allShots.map(s => esc(s)).join('<br>') + '</div>');
  h.push('</body></html>');
  fs.writeFileSync(path.join(OUT, 'Design_Brief.html'), h.join('\n'), 'utf8');
}

// ------------------------------------------------------------------ Markdown
function buildMd() {
  const m = [`# ${C.title} — ${C.subtitle}`, '', ...C.meta.map(x => `- ${x}`), '', '## Зміст', ''];
  for (const x of heads) m.push(`${x.h1 ? '' : '  '}- ${x.num} ${x.h1 || x.h2}`);
  m.push('');
  for (const b of C.blocks) {
    if (b.h1) m.push(`## ${b.num} ${b.h1}`, '');
    else if (b.h2) m.push(`### ${b.num} ${b.h2}`, '');
    else if (b.p) m.push(b.p, '');
    else if (b.ul) m.push(...b.ul.map(i => `- ${i}`), '');
    else if (b.ol) m.push(...b.ol.map((i, k) => `${k + 1}. ${i}`), '');
    else if (b.img) m.push(`![Рис. ${b.fig}](${b.img})`, '', `*Рис. ${b.fig}. ${b.cap}*`, '');
    else if (b.table) {
      const t = b.table; const cell = s => s.replace(/\|/g, '\\|');
      m.push('| ' + t.head.join(' | ') + ' |', '|' + t.head.map(() => ' --- |').join(''));
      for (const r of t.rows) m.push('| ' + r.map(cell).join(' | ') + ' |');
      m.push('');
    }
  }
  m.push(...allShots.map(s => `- \`${s}\``), '');
  fs.writeFileSync(path.join(OUT, 'Design_Brief.md'), m.join('\n'), 'utf8');
}

// ------------------------------------------------------------------ DOCX
const { Document, Packer, Paragraph, TextRun, HeadingLevel, ImageRun, Table, TableRow, TableCell, WidthType,
  ShadingType, AlignmentType, PageBreak, LevelFormat, Bookmark, InternalHyperlink, Footer, PageNumber, BorderStyle } = docx;
const CONTENT_DXA = 11906 - 2 * 1021; // A4 width minus 1.8 cm margins

function runs(text, extra) {
  return parts(text).map(p => new TextRun({ text: p.t, bold: p.b || (extra && extra.bold), font: p.c ? 'Consolas' : FONT, size: extra && extra.size, color: extra && extra.color }));
}
function buildDocx() {
  const children = [];
  // Title page
  const icon = path.join(OUT, 'screens/icon/AppIcon.png');
  children.push(new Paragraph({ spacing: { before: 2400 }, children: [new ImageRun({ type: 'png', data: fs.readFileSync(icon), transformation: { width: 110, height: 110 } })] }));
  children.push(new Paragraph({ heading: HeadingLevel.TITLE, children: [new TextRun({ text: C.title, font: FONT })] }));
  children.push(new Paragraph({ spacing: { after: 480 }, children: [new TextRun({ text: C.subtitle, font: FONT, size: 32, color: '3B82F6' })] }));
  for (const m of C.meta) children.push(new Paragraph({ children: [new TextRun({ text: m, font: FONT, color: '444444' })] }));
  children.push(new Paragraph({ children: [new PageBreak()] }));
  // Static TOC with internal links (works in OnlyOffice without field update)
  children.push(new Paragraph({ heading: HeadingLevel.HEADING_2, children: [new TextRun({ text: 'Зміст', font: FONT })] }));
  for (const x of heads) {
    children.push(new Paragraph({ indent: { left: x.h1 ? 0 : 400 }, spacing: { after: 40 },
      children: [new InternalHyperlink({ anchor: x.id, children: [new TextRun({ text: `${x.num} ${x.h1 || x.h2}`, font: FONT, bold: !!x.h1, color: x.h1 ? '1B1E24' : '444444' })] })] }));
  }
  let first = true;
  for (const b of C.blocks) {
    if (b.h1) {
      children.push(new Paragraph({ heading: HeadingLevel.HEADING_1, pageBreakBefore: true,
        children: [new Bookmark({ id: b.id, children: [new TextRun({ text: `${b.num} ${b.h1}`, font: FONT })] })] }));
      first = false;
    } else if (b.h2) {
      children.push(new Paragraph({ heading: HeadingLevel.HEADING_2,
        children: [new Bookmark({ id: b.id, children: [new TextRun({ text: `${b.num} ${b.h2}`, font: FONT })] })] }));
    } else if (b.p) children.push(new Paragraph({ spacing: { after: 120 }, children: runs(b.p) }));
    else if (b.ul) for (const i of b.ul) children.push(new Paragraph({ numbering: { reference: 'bul', level: 0 }, spacing: { after: 60 }, children: runs(i) }));
    else if (b.ol) {
      const ref = 'num' + (b.olId = (buildDocx.ol = (buildDocx.ol || 0) + 1));
      numberingConfigs.push({ reference: ref, levels: [{ level: 0, format: LevelFormat.DECIMAL, text: '%1.', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 400, hanging: 300 } } } }] });
      for (const i of b.ol) children.push(new Paragraph({ numbering: { reference: ref, level: 0 }, spacing: { after: 60 }, children: runs(i) }));
    } else if (b.img) {
      const s = fit(path.join(OUT, b.img), b.w);
      children.push(new Paragraph({ alignment: AlignmentType.CENTER, keepNext: true, spacing: { before: 120 },
        children: [new ImageRun({ type: 'png', data: fs.readFileSync(path.join(OUT, b.img)), transformation: { width: s.w, height: s.h } })] }));
      children.push(new Paragraph({ spacing: { after: 200 }, children: [
        new TextRun({ text: `Рис. ${b.fig}. `, bold: true, font: FONT, size: 19 }), ...runs(b.cap, { size: 19, color: '444444' }),
        new TextRun({ text: ` (${b.img})`, font: FONT, size: 16, color: '888888' })] }));
    } else if (b.table) {
      const t = b.table;
      const cols = t.widths.map(w => Math.floor(CONTENT_DXA * w / 100));
      const total = cols.reduce((a, c) => a + c, 0);
      const border = { style: BorderStyle.SINGLE, size: 4, color: 'C9CED8' };
      const borders = { top: border, bottom: border, left: border, right: border };
      const mk = (cells, head) => new TableRow({ tableHeader: head, cantSplit: true, children: cells.map((c, k) => new TableCell({
        width: { size: cols[k], type: WidthType.DXA }, borders, margins: { top: 60, bottom: 60, left: 100, right: 100 },
        shading: head ? { type: ShadingType.CLEAR, fill: 'E8EEF9', color: 'auto' } : undefined,
        children: [new Paragraph({ children: runs(c, { size: 19, bold: head }) })] })) });
      children.push(new Table({ width: { size: total, type: WidthType.DXA }, columnWidths: cols, rows: [mk(t.head, true), ...t.rows.map(r => mk(r, false))] }));
      children.push(new Paragraph({ spacing: { after: 120 }, children: [] }));
    }
  }
  for (const s of allShots) children.push(new Paragraph({ spacing: { after: 0 }, children: [new TextRun({ text: s, font: 'Consolas', size: 17 })] }));

  const doc = new Document({
    creator: 'Dorennor', title: `${C.title} — ${C.subtitle}`,
    styles: {
      default: { document: { run: { font: FONT, size: 22 } } },
      paragraphStyles: [
        { id: 'Title', name: 'Title', basedOn: 'Normal', next: 'Normal', run: { font: FONT, size: 64, bold: true, color: '0F1115' }, paragraph: { spacing: { before: 240, after: 120 }, keepNext: true } },
        { id: 'Heading1', name: 'Heading 1', basedOn: 'Normal', next: 'Normal', quickFormat: true, run: { font: FONT, size: 36, bold: true, color: '0F1115' }, paragraph: { spacing: { before: 0, after: 200 }, keepNext: true, outlineLevel: 0, border: { bottom: { style: BorderStyle.SINGLE, size: 12, color: '3B82F6', space: 4 } } } },
        { id: 'Heading2', name: 'Heading 2', basedOn: 'Normal', next: 'Normal', quickFormat: true, run: { font: FONT, size: 28, bold: true, color: '1D2A44' }, paragraph: { spacing: { before: 320, after: 120 }, keepNext: true, outlineLevel: 1 } },
      ],
    },
    numbering: { config: numberingConfigs },
    sections: [{
      properties: { page: { size: { width: 11906, height: 16838 }, margin: { top: 1021, bottom: 1021, left: 1021, right: 1021 } } },
      footers: { default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.RIGHT, children: [new TextRun({ children: [PageNumber.CURRENT], font: FONT, size: 18, color: '888888' })] })] }) },
      children,
    }],
  });
  return Packer.toBuffer(doc).then(buf => fs.writeFileSync(path.join(OUT, 'Design_Brief.docx'), buf));
}
const numberingConfigs = [{ reference: 'bul', levels: [{ level: 0, format: LevelFormat.BULLET, text: '\u2022', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 400, hanging: 300 } } } }] }];

buildHtml();
buildMd();
buildDocx().then(() => console.log('ok', figNo, 'figures,', heads.length, 'headings,', allShots.length, 'shots'));
