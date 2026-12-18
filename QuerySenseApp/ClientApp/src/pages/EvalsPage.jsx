import { Alert, Button, Chip, LinearProgress, Stack, Typography } from "@mui/material";
import PlayArrowIcon from "@mui/icons-material/PlayArrow";
import DataTable from "../components/DataTable";
import useAgentRequest from "../hooks/useAgentRequest";
import { runEvals } from "../api/agentApi";

const COLUMNS = ["id", "mode", "result", "functions", "steps", "seconds", "problems"];

export default function EvalsPage() {
  const { loading, error, result, run } = useAgentRequest();
  const body = result?.body;
  const failedRequest = result && result.status >= 400 && !body?.results;

  const rows = (body?.results ?? []).map((r) => ({
    id: r.id,
    mode: r.mode,
    result: r.passed ? "Pass" : "Fail",
    functions: r.functionsUsed.join(", "),
    steps: r.stepCount,
    seconds: Math.round(r.durationMs / 100) / 10,
    problems: r.checks.filter((c) => !c.passed).map((c) => (c.detail ? `${c.name}: ${c.detail}` : c.name)).join("; "),
  }));

  return (
    <Stack spacing={2.5}>
      <Stack direction="row" alignItems="center" justifyContent="space-between" gap={2} flexWrap="wrap">
        <Typography color="text.secondary">
          Runs the questions in Evals/eval-cases.json against the live agent and checks the functions called, the step budget and that answers use real data.
        </Typography>
        <Button variant="contained" startIcon={<PlayArrowIcon />} onClick={() => run(runEvals)} disabled={loading}>Run all evals</Button>
      </Stack>

      {loading && <><LinearProgress /><Typography color="text.secondary">Running every case against the model. A local model can take several minutes.</Typography></>}
      {error && <Alert severity="error">Could not reach the API. {error}</Alert>}
      {failedRequest && <Alert severity="error">{body?.message ?? body?.title ?? `Request failed (HTTP ${result.status})`}</Alert>}

      {body?.results && (
        <>
          <Stack direction="row" gap={1} flexWrap="wrap">
            <Chip color={body.allPassed ? "success" : "warning"} label={`${body.passed} of ${body.total} passed`} />
            {body.failed > 0 && <Chip color="error" variant="outlined" label={`${body.failed} failed`} />}
            <Chip variant="outlined" label={`${Math.round(body.durationMs / 1000)} s total`} />
          </Stack>
          <DataTable name="Eval results" rows={rows} columns={COLUMNS} />
        </>
      )}

      {!loading && !result && !error && (
        <Typography color="text.secondary">No run yet. Use this after changing a prompt, a model or a tool.</Typography>
      )}
    </Stack>
  );
}
