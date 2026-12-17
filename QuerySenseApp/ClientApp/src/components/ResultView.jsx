import { useState } from "react";
import { Alert, Button, Chip, Stack, Typography } from "@mui/material";
import DataTable from "./DataTable";
import Prose from "./Prose";
import { collectTables, getPluginTables, scalarEntries, stripTableLines } from "../utils/extract";
import { formatValue, label } from "../utils/format";
import useStyles from "./ResultView.styles";

/** Renders one API response: plugin tables first, otherwise text, otherwise any tables / fields found. */
const STEP_COLUMNS = ["number", "function", "arguments", "resultSummary", "durationMs"];

export default function ResultView({ result }) {
  const { classes } = useStyles();
  const [showRaw, setShowRaw] = useState(false);
  const { status, body } = result;
  const ok = body.success ?? body.Success ?? status < 400;

  // Agent runs carry a step trace: show the answer text plus the steps instead of raw plugin rows
  const isAgent = Array.isArray(body.steps) && body.steps.length > 0;
  const pluginTables = isAgent ? [] : getPluginTables(body);
  const tables = isAgent
    ? [{ name: "Agent steps", rows: body.steps, columns: STEP_COLUMNS }]
    : pluginTables.length ? pluginTables : collectTables(body);

  let text = !pluginTables.length && typeof body.response === "string" ? body.response : null;
  if (text && tables.some((t) => t.name === "response")) text = stripTableLines(text);

  const fields = pluginTables.length || text !== null ? [] : scalarEntries(body);
  const meta = [body.provider, body.model, body.timestamp && new Date(body.timestamp).toLocaleString()].filter(Boolean);

  return (
    <Stack spacing={2}>
      {!ok && <Alert severity="error">{body.message ?? `Request failed (HTTP ${status})`}</Alert>}
      {body.stepLimitReached && <Alert severity="warning">The agent reached its step limit, so the answer may be incomplete.</Alert>}
      {text && <div><Prose text={text} /></div>}

      {fields.length > 0 && (
        <div>
          {fields.map(([k, v]) => (
            <div key={k} className={classes.field}>
              <Typography variant="caption" color="text.secondary">{label(k)}</Typography>
              <Typography sx={{ whiteSpace: "pre-wrap" }}>{formatValue(v)}</Typography>
            </div>
          ))}
        </div>
      )}

      {tables.map((t, i) => <DataTable key={i} {...t} />)}
      {ok && !tables.length && !text && !fields.length && <Typography color="text.secondary">The response was empty.</Typography>}

      <div className={classes.meta}>
        {meta.map((m) => <Chip key={m} size="small" variant="outlined" label={m} />)}
        <Chip size="small" color={ok ? "success" : "error"} variant="outlined" label={`HTTP ${status}`} />
        <Button size="small" onClick={() => setShowRaw((s) => !s)}>{showRaw ? "Hide" : "Show"} raw JSON</Button>
      </div>
      {showRaw && <pre className={classes.raw}>{JSON.stringify(body, null, 2)}</pre>}
    </Stack>
  );
}
