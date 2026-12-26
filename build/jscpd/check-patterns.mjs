// jscpd skips an ignore pattern that it cannot compile, without a word. So every pattern has to hide a clone here
// that jscpd finds without it.
import { execFileSync } from "node:child_process";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { fileURLToPath } from "node:url";

const folder = fileURLToPath(new URL(".", import.meta.url));
const runner = join(folder, "node_modules", "jscpd", "run-jscpd.js");
const repeat = (count, line) => Array.from({ length: count }, (_, index) => line(index)).join("\n");
const samples = [
  repeat(20, (index) => `using Sample.Area${index}.Part;`),
  repeat(8, () => "_field = collaborator ?? throw new ArgumentNullException(nameof(collaborator));"),
  repeat(8, () => "ArgumentNullException.ThrowIfNull(node);"),
  repeat(8, () => "ArgumentException.ThrowIfNullOrWhiteSpace(name);"),
];
const unique = [
  `class Values { ${repeat(20, (index) => `public int Value${index} => ${index};`)} }`,
  `enum Members { ${repeat(20, (index) => `Member${index},`)} }`,
];

function clones(sample, ignorePattern) {
  const work = mkdtempSync(join(tmpdir(), "jscpd-patterns-"));
  try {
    unique.forEach((code, index) => writeFileSync(join(work, `Part${index}.cs`), `${sample}\n${code}\n`));
    const config = { path: ["."], format: ["csharp"], ignorePattern, minTokens: 50, minLines: 1, reporters: ["json"], output: "report", failOnEmpty: true };
    writeFileSync(join(work, "config.json"), JSON.stringify(config));
    execFileSync(process.execPath, [runner, "--config", "config.json"], { cwd: work, stdio: "pipe" });
    return JSON.parse(readFileSync(join(work, "report", "jscpd-report.json"), "utf8")).statistics.total.clones;
  } finally {
    rmSync(work, { recursive: true, force: true });
  }
}

for (const scope of ["product", "tests", "generated"]) {
  const { ignorePattern } = JSON.parse(readFileSync(join(folder, `${scope}.json`), "utf8"));
  if (ignorePattern.length !== samples.length) {
    throw new Error(`${scope}.json has ${ignorePattern.length} patterns; add a sample for each one.`);
  }

  ignorePattern.forEach((pattern, index) => {
    const hidden = clones(samples[index], ignorePattern);
    const shown = clones(samples[index], ignorePattern.filter((other) => other !== pattern));
    if (hidden > 0 || shown === 0) {
      throw new Error(`${scope}.json, pattern ${index + 1} hides nothing: ${hidden} clones with it, ${shown} without it.`);
    }
  });
}

console.log("Every ignore pattern takes effect.");
