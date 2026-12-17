import { makeStyles } from "tss-react/mui";

export default makeStyles()((theme) => ({
  meta: { display: "flex", flexWrap: "wrap", alignItems: "center", gap: theme.spacing(1) },
  raw: { margin: 0, padding: theme.spacing(1.5), overflow: "auto", maxHeight: 360, fontSize: 12, background: theme.palette.action.hover, borderRadius: theme.shape.borderRadius },
  field: { marginBottom: theme.spacing(1.5) },
}));
