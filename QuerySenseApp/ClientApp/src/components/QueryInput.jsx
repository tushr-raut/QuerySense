import { Button, InputBase, Paper } from "@mui/material";
import SendIcon from "@mui/icons-material/Send";
import useStyles from "./QueryInput.styles";

export default function QueryInput({ value, onChange, onSubmit, disabled, placeholder, buttonLabel = "Ask", children }) {
  const { classes } = useStyles();
  return (
    <Paper
      component="form"
      variant="outlined"
      className={classes.root}
      onSubmit={(e) => { e.preventDefault(); onSubmit(); }}
    >
      <InputBase fullWidth value={value} onChange={(e) => onChange(e.target.value)} placeholder={placeholder} inputProps={{ "aria-label": placeholder }} />
      {children}
      <Button type="submit" variant="contained" endIcon={<SendIcon />} disabled={disabled || !value.trim()}>{buttonLabel}</Button>
    </Paper>
  );
}
