import { Typography } from "@mui/material";

const inline = (text) => text.split(/\*\*(.+?)\*\*/g).map((p, i) => (i % 2 ? <strong key={i}>{p}</strong> : p));

/** Paragraphs, "- " bullet lists and **bold** from LLM text. */
export default function Prose({ text }) {
  const blocks = [];
  let list = null;
  text.split("\n").forEach((line) => {
    const m = line.match(/^\s*[-*]\s+(.*)/);
    if (m) {
      if (!list) { list = []; blocks.push({ list }); }
      list.push(m[1]);
      return;
    }
    list = null;
    if (line.trim()) blocks.push({ p: line });
  });

  return blocks.map((b, i) =>
    b.list ? (
      <ul key={i} style={{ margin: "0 0 8px", paddingLeft: 20 }}>
        {b.list.map((x, j) => <li key={j}><Typography component="span">{inline(x)}</Typography></li>)}
      </ul>
    ) : (
      <Typography key={i} paragraph sx={{ mb: 1, maxWidth: "75ch" }}>{inline(b.p)}</Typography>
    )
  );
}
