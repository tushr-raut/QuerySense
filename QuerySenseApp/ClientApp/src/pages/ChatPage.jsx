import { useState } from "react";
import { Alert, Button, Paper, Stack, Typography } from "@mui/material";
import AddCommentOutlinedIcon from "@mui/icons-material/AddCommentOutlined";
import QueryInput from "../components/QueryInput";
import ResultView from "../components/ResultView";
import Suggestions from "../components/Suggestions";
import useChat from "../hooks/useChat";
import useScrollToBottom from "../hooks/useScrollToBottom";
import { SUGGESTIONS } from "./suggestions";
import useStyles from "./ChatPage.styles";

export default function ChatPage() {
  const { classes } = useStyles();
  const { turns, busy, send, reset } = useChat();
  const [message, setMessage] = useState("");
  const endRef = useScrollToBottom(turns);

  const submit = (text = message) => {
    if (!text.trim() || busy) return;
    setMessage("");
    send(text);
  };

  return (
    <div>
      <div className={classes.thread}>
        {!turns.length && (
          <div className={classes.empty}>
            <Typography variant="h6" gutterBottom>What do you want to know?</Typography>
            <Typography gutterBottom>Answers appear as text or tables, and follow-up questions keep their context.</Typography>
            <Suggestions items={SUGGESTIONS} onPick={submit} />
          </div>
        )}
        {turns.map((t) => (
          <div key={t.id} style={{ display: "flex", flexDirection: "column" }}>
            <div className={classes.you}>{t.text}</div>
            <Paper variant="outlined" className={classes.bot}>
              {t.error ? <Alert severity="error">Could not reach the API. {t.error}</Alert>
                : t.body ? <ResultView result={{ status: t.status, body: t.body }} />
                : <Typography color="text.secondary">Thinking…</Typography>}
            </Paper>
          </div>
        ))}
        <div ref={endRef} />
      </div>

      <Stack className={classes.composer} spacing={1}>
        <QueryInput value={message} onChange={setMessage} onSubmit={() => submit()} disabled={busy} placeholder="Message QuerySense" buttonLabel="Send" />
        {turns.length > 0 && (
          <Button size="small" startIcon={<AddCommentOutlinedIcon />} onClick={reset} sx={{ alignSelf: "flex-start" }}>New conversation</Button>
        )}
      </Stack>
    </div>
  );
}
