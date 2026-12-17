import { Alert, LinearProgress, Paper, Typography } from "@mui/material";
import ResultView from "./ResultView";
import useStyles from "./ResultPanel.styles";

export default function ResultPanel({ loading, error, result, emptyText }) {
  const { classes } = useStyles();
  if (loading) return <LinearProgress />;
  if (error) return <Alert severity="error">Could not reach the API. {error}</Alert>;
  if (!result) return <div className={classes.empty}><Typography>{emptyText}</Typography></div>;
  return <Paper variant="outlined" className={classes.card}><ResultView result={result} /></Paper>;
}
