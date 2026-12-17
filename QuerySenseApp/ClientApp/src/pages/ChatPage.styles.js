import { makeStyles } from "tss-react/mui";

export default makeStyles()((theme) => ({
  thread: { display: "flex", flexDirection: "column", gap: theme.spacing(2.5), minHeight: "50vh", paddingBottom: theme.spacing(2) },
  you: {
    alignSelf: "flex-end", maxWidth: "80%", whiteSpace: "pre-wrap",
    padding: theme.spacing(1.25, 2), color: "#fff", background: theme.palette.primary.main,
    borderRadius: "14px 14px 4px 14px",
  },
  bot: { alignSelf: "stretch", padding: theme.spacing(2), marginTop: theme.spacing(1) },
  composer: { position: "sticky", bottom: 0, padding: theme.spacing(1.5, 0, 0.5), background: theme.palette.background.default },
  empty: { margin: "auto", textAlign: "center", color: theme.palette.text.secondary, maxWidth: 480 },
}));
