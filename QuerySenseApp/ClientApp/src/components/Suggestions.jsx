import { Chip, Stack } from "@mui/material";

export default function Suggestions({ items, onPick, disabled }) {
  return (
    <Stack direction="row" flexWrap="wrap" gap={1}>
      {items.map((s) => <Chip key={s} label={s} variant="outlined" clickable disabled={disabled} onClick={() => onPick(s)} />)}
    </Stack>
  );
}
