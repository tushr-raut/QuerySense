import { useCallback, useEffect } from "react";
import { Button, Stack, Typography } from "@mui/material";
import RefreshIcon from "@mui/icons-material/Refresh";
import PlayArrowIcon from "@mui/icons-material/PlayArrow";
import ResultPanel from "../components/ResultPanel";
import useAgentRequest from "../hooks/useAgentRequest";
import { getLatestBriefing, runBriefing } from "../api/agentApi";

export default function BriefingPage() {
  const { loading, error, result, run } = useAgentRequest();
  const load = useCallback(() => run(getLatestBriefing), [run]);
  const generate = useCallback(() => run(runBriefing), [run]);

  useEffect(() => { load(); }, [load]);

  return (
    <Stack spacing={2.5}>
      <Stack direction="row" alignItems="center" justifyContent="space-between" gap={2} flexWrap="wrap">
        <Typography color="text.secondary">The agent prepares this every morning. You can also generate it now.</Typography>
        <Stack direction="row" gap={1}>
          <Button variant="outlined" startIcon={<RefreshIcon />} onClick={load} disabled={loading}>Latest</Button>
          <Button variant="contained" startIcon={<PlayArrowIcon />} onClick={generate} disabled={loading}>Generate now</Button>
        </Stack>
      </Stack>
      <ResultPanel loading={loading} error={error} result={result} emptyText="No briefing yet." />
    </Stack>
  );
}
