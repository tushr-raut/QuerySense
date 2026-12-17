import { label } from "./format";

const STAGE_COLUMNS = ["recno", "title", "deadlinedate", "remainingdays", "useddays", "calcdays", "daysOverdue"];
const isRecord = (v) => v && typeof v === "object" && !Array.isArray(v);

export function parseMarkdownTables(text) {
  const lines = text.split("\n");
  const tables = [];
  const cells = (l) => l.trim().replace(/^\||\|$/g, "").split("|").map((c) => c.trim());
  for (let i = 0; i < lines.length - 1; i++) {
    if (lines[i].includes("|") && /^\s*\|?\s*:?-{2,}/.test(lines[i + 1])) {
      const head = cells(lines[i]);
      const rows = [];
      let j = i + 2;
      while (j < lines.length && lines[j].includes("|")) {
        const c = cells(lines[j]);
        rows.push(Object.fromEntries(head.map((h, k) => [h, c[k] ?? ""])));
        j++;
      }
      if (rows.length) tables.push({ name: "response", rows });
      i = j;
    }
  }
  return tables;
}

export const stripTableLines = (text) => text.split("\n").filter((l) => !l.includes("|")).join("\n");

/** Finds arrays of objects anywhere in a response (and inside JSON / markdown strings). */
export function collectTables(value, path = "", out = []) {
  if (Array.isArray(value)) {
    if (value.length && value.every(isRecord)) out.push({ name: path || "result", rows: value });
  } else if (isRecord(value)) {
    Object.entries(value).forEach(([k, v]) => collectTables(v, path ? `${path}.${k}` : k, out));
  } else if (typeof value === "string") {
    const t = value.trim();
    if (t.startsWith("[") || t.startsWith("{")) {
      try { collectTables(JSON.parse(t), path, out); return out; } catch { /* plain text */ }
    }
    out.push(...parseMarkdownTables(value).map((x) => ({ ...x, name: path || x.name })));
  }
  return out;
}

/** Tables built from the agent's plugin calls: data[].result (rows, or a flat object of metrics). */
export function getPluginTables(body) {
  const calls = Array.isArray(body.data) ? body.data : [];
  return calls.flatMap((d) => {
    const r = d?.result;
    const name = d?.functionName ?? "Result";
    if (Array.isArray(r) && r.length && r.every(isRecord)) {
      return [{ name, rows: r, columns: r[0].recno !== undefined ? STAGE_COLUMNS : undefined }];
    }
    if (isRecord(r)) {
      const rows = Object.entries(r).filter(([, v]) => !isRecord(v) && !Array.isArray(v)).map(([k, v]) => ({ metric: label(k), value: v }));
      return rows.length ? [{ name, rows, columns: ["metric", "value"] }] : [];
    }
    return [];
  });
}

/** Top-level simple fields (used for endpoints like /status that return no rows). */
export const scalarEntries = (body) =>
  Object.entries(body)
    .filter(([, v]) => v !== null && v !== "" && (typeof v !== "object" || (Array.isArray(v) && v.every((x) => typeof x !== "object"))))
    .map(([k, v]) => [k, Array.isArray(v) ? v.join(", ") : v]);
