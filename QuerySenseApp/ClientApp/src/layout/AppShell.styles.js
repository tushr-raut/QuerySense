import { makeStyles } from "tss-react/mui";

export const SIDEBAR_WIDTH = 248;

export default makeStyles()((theme) => ({
  root: { display: "flex", minHeight: "100vh" },
  drawer: { flexShrink: 0, [theme.breakpoints.up("md")]: { width: SIDEBAR_WIDTH } },
  paper: { width: SIDEBAR_WIDTH, background: "#12202f", color: "#c5d1de", borderRight: 0 },
  brand: { display: "flex", alignItems: "center", gap: theme.spacing(1.5), padding: theme.spacing(3, 2.5, 2.5) },
  logo: { width: 38, height: 38, borderRadius: 10, display: "grid", placeItems: "center", color: "#fff", background: theme.palette.primary.main },
  brandName: { color: "#fff", fontWeight: 700, lineHeight: 1.1 },
  tagline: { color: "#8fa0b3", fontSize: 12 },
  navItem: {
    borderRadius: 8,
    margin: theme.spacing(0.25, 1.5),
    color: "inherit",
    "&:hover": { background: "rgba(255,255,255,.07)" },
    "&.Mui-selected, &.Mui-selected:hover": { background: "rgba(255,255,255,.12)", color: "#fff" },
  },
  navIcon: { color: "inherit", minWidth: 38 },
  main: { flex: 1, minWidth: 0 },
  bar: { background: theme.palette.background.paper, color: theme.palette.text.primary, borderBottom: `1px solid ${theme.palette.divider}` },
  content: { padding: theme.spacing(3), [theme.breakpoints.down("sm")]: { padding: theme.spacing(2) } },
}));
