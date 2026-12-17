import { useState } from "react";
import { Stack } from "@mui/material";
import QueryInput from "../components/QueryInput";
import ResultPanel from "../components/ResultPanel";
import Suggestions from "../components/Suggestions";
import useAgentRequest from "../hooks/useAgentRequest";
import { runAgent } from "../api/agentApi";
import { AGENT_GOALS } from "./suggestions";

export default function AgentPage() {
  const [goal, setGoal] = useState("");
  const { loading, error, result, run } = useAgentRequest();

  const submit = (g = goal) => { if (g.trim()) run(() => runAgent(g)); };
  const pick = (g) => { setGoal(g); submit(g); };

  return (
    <Stack spacing={2.5}>
      <QueryInput value={goal} onChange={setGoal} onSubmit={() => submit()} disabled={loading} placeholder="Give the agent a goal" buttonLabel="Run" />
      <Suggestions items={AGENT_GOALS} onPick={pick} disabled={loading} />
      <ResultPanel loading={loading} error={error} result={result} emptyText="The agent's answer and the steps it took will appear here. Multi-step runs can take a while on a local model." />
    </Stack>
  );
}
