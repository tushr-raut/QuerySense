import { useCallback, useMemo, useState } from "react";
import { formatValue } from "../utils/format";

/** Column list, text filter and click-to-sort for a set of rows. */
export default function useTableData(rows, columns) {
  const cols = useMemo(() => columns ?? [...new Set(rows.flatMap((r) => Object.keys(r)))], [rows, columns]);
  const [query, setQuery] = useState("");
  const [sort, setSort] = useState({ key: null, dir: "asc" });

  const toggleSort = useCallback(
    (key) => setSort((s) => ({ key, dir: s.key === key && s.dir === "asc" ? "desc" : "asc" })),
    []
  );

  const view = useMemo(() => {
    const q = query.trim().toLowerCase();
    let out = q ? rows.filter((r) => cols.some((c) => formatValue(r[c]).toLowerCase().includes(q))) : rows;
    if (sort.key) {
      const m = sort.dir === "asc" ? 1 : -1;
      out = [...out].sort((a, b) => {
        const x = a[sort.key], y = b[sort.key];
        if (x == null) return 1;
        if (y == null) return -1;
        return (x > y ? 1 : x < y ? -1 : 0) * m;
      });
    }
    return out;
  }, [rows, cols, query, sort]);

  return { cols, view, query, setQuery, sort, toggleSort };
}
