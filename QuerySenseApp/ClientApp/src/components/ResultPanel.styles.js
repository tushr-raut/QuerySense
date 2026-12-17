import { makeStyles } from "tss-react/mui";

export default makeStyles()((theme) => ({
  card: { padding: theme.spacing(2.5) },
  empty: { padding: theme.spacing(6, 2), textAlign: "center", color: theme.palette.text.secondary, border: `1px dashed ${theme.palette.divider}`, borderRadius: theme.shape.borderRadius },
}));
