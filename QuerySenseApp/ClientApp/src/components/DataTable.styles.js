import { makeStyles } from "tss-react/mui";

export default makeStyles()((theme) => ({
  head: { display: "flex", justifyContent: "space-between", alignItems: "center", flexWrap: "wrap", gap: theme.spacing(1), padding: theme.spacing(1.5, 2) },
  count: { color: theme.palette.text.secondary, marginLeft: theme.spacing(1) },
  container: { maxHeight: 520 },
  cell: { whiteSpace: "nowrap", maxWidth: 360, overflow: "hidden", textOverflow: "ellipsis" },
}));
