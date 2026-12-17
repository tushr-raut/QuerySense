import { useCallback, useEffect } from "react";
import { Button, Stack, Typography } from "@mui/material";
import RefreshIcon from "@mui/icons-material/Refresh";
import ResultPanel from "../components/ResultPanel";
import useAgentRequest from "../hooks/useAgentRequest";

/** A page with one button that calls a GET endpoint (summary, status). */
export default function ActionPage({ description, buttonLabel, action, autoRun = false }) {
  const { loading, error, result, run } = useAgentRequest();
  const execute = useCallback(() => run(action), [run, action]);

  useEffect(() => { if (autoRun) execute(); }, [autoRun, execute]);

  return (
    <Stack spacing={2.5}>
      <Stack direction="row" alignItems="center" justifyContent="space-between" gap={2} flexWrap="wrap">
        <Typography color="text.secondary">{description}</Typography>
        <Button variant="contained" startIcon={<RefreshIcon />} onClick={execute} disabled={loading}>{buttonLabel}</Button>
      </Stack>
      <ResultPanel loading={loading} error={error} result={result} emptyText="Nothing loaded yet." />
    </Stack>
  );
}
