const { copyFileSync, mkdirSync, readFileSync } = require("node:fs");
const { join, resolve } = require("node:path");
const { Script } = require("node:vm");

// Publishes the step-by-step guide (a single self-contained HTML file) to GitHub Pages.
const root = resolve(__dirname, "..");
const output = resolve(process.argv[2] || join(root, ".utmp", "pages"));
const guide = "EscapeRoom/Documentacio/GuiaNova/index.html";

mkdirSync(output, { recursive: true });
copyFileSync(join(__dirname, "index.html"), join(output, "index.html"));

const html = readFileSync(join(root, guide), "utf8");
for (const [, script] of html.matchAll(/<script>([\s\S]*?)<\/script>/g)) {
  new Script(script, { filename: guide });
}

const destination = join(output, "escape-room");
mkdirSync(destination, { recursive: true });
copyFileSync(join(root, guide), join(destination, "index.html"));
console.log(`Documentació preparada a ${output}`);
