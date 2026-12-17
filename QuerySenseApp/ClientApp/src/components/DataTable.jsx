import { Chip, Paper, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, TableSortLabel, TextField, Typography } from "@mui/material";
import useTableData from "../hooks/useTableData";
import { formatValue, label } from "../utils/format";
import useStyles from "./DataTable.styles";

export default function DataTable({ name, rows, columns }) {
  const { classes } = useStyles();
  const { cols, view, query, setQuery, sort, toggleSort } = useTableData(rows, columns);

  return (
    <Paper variant="outlined">
      <div className={classes.head}>
        <Typography variant="subtitle1" fontWeight={600}>
          {label(name)}
          <span className={classes.count}>{view.length === rows.length ? `${rows.length} rows` : `${view.length} of ${rows.length} rows`}</span>
        </Typography>
        <TextField size="small" placeholder="Filter rows" value={query} onChange={(e) => setQuery(e.target.value)} />
      </div>
      <TableContainer className={classes.container}>
        <Table stickyHeader size="small">
          <TableHead>
            <TableRow>
              {cols.map((c) => (
                <TableCell key={c} sortDirection={sort.key === c ? sort.dir : false}>
                  <TableSortLabel active={sort.key === c} direction={sort.key === c ? sort.dir : "asc"} onClick={() => toggleSort(c)}>
                    {label(c)}
                  </TableSortLabel>
                </TableCell>
              ))}
            </TableRow>
          </TableHead>
          <TableBody>
            {view.map((r, i) => (
              <TableRow key={i} hover>
                {cols.map((c) => (
                  <TableCell key={c} className={classes.cell} align={typeof r[c] === "number" ? "right" : "left"}>
                    {c === "daysOverdue" && r[c] > 0
                      ? <Chip size="small" color="warning" variant="outlined" label={`${r[c]} days`} />
                      : formatValue(r[c])}
                  </TableCell>
                ))}
              </TableRow>
            ))}
            {!view.length && (
              <TableRow><TableCell colSpan={cols.length}><Typography color="text.secondary">No rows match the filter.</Typography></TableCell></TableRow>
            )}
          </TableBody>
        </Table>
      </TableContainer>
    </Paper>
  );
}
