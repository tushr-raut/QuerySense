import { createTheme } from "@mui/material/styles";

export default createTheme({
  palette: {
    primary: { main: "#0f766e" },
    background: { default: "#f3f5f8", paper: "#ffffff" },
    text: { primary: "#16202e", secondary: "#5b6877" },
  },
  shape: { borderRadius: 10 },
  typography: {
    fontFamily: '"Segoe UI", Inter, system-ui, sans-serif',
    h6: { fontWeight: 650 },
    button: { textTransform: "none", fontWeight: 600 },
  },
});
