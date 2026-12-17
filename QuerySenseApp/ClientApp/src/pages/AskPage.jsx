import { useState } from "react";
import { Stack } from "@mui/material";
import QueryInput from "../components/QueryInput";
import ResultPanel from "../components/ResultPanel";
import Suggestions from "../components/Suggestions";
import useAgentRequest from "../hooks/useAgentRequest";
import { askQuestion } from "../api/agentApi";
import { SUGGESTIONS } from "./suggestions";

export default function AskPage() {
  const [question, setQuestion] = useState("");
  const { loading, error, result, run } = useAgentRequest();

  const submit = (q = question) => { if (q.trim()) run(() => askQuestion(q)); };
  const pick = (s) => { setQuestion(s); submit(s); };

  return (
    <Stack spacing={2.5}>
      <QueryInput value={question} onChange={setQuestion} onSubmit={() => submit()} disabled={loading} placeholder="Ask about cases and stages" />
      <Suggestions items={SUGGESTIONS} onPick={pick} disabled={loading} />
      <ResultPanel loading={loading} error={error} result={result} emptyText="Your answer will appear here. Try one of the suggestions above." />
    </Stack>
  );
}
