const ISO = /^\d{4}-\d{2}-\d{2}T/;

export const label = (key) => key.replace(/([a-z])([A-Z])/g, "$1 $2").replace(/^./, (c) => c.toUpperCase());

export function formatValue(v) {
  if (v === null || v === undefined || v === "") return "—";
  if (typeof v === "boolean") return v ? "Yes" : "No";
  if (typeof v === "string" && ISO.test(v)) {
    const d = new Date(v);
    return isNaN(d) ? v : d.toLocaleDateString(undefined, { year: "numeric", month: "short", day: "numeric" });
  }
  if (typeof v === "object") return JSON.stringify(v);
  return String(v);
}
