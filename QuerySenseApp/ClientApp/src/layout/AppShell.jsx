import { useState } from "react";
import { AppBar, Drawer, IconButton, List, ListItemButton, ListItemIcon, ListItemText, Toolbar, Typography, useMediaQuery } from "@mui/material";
import { useTheme } from "@mui/material/styles";
import MenuIcon from "@mui/icons-material/Menu";
import QueryStatsIcon from "@mui/icons-material/QueryStats";
import useStyles from "./AppShell.styles";

export default function AppShell({ items, active, onChange, title, subtitle, children }) {
  const { classes } = useStyles();
  const theme = useTheme();
  const desktop = useMediaQuery(theme.breakpoints.up("md"));
  const [open, setOpen] = useState(false);

  const pick = (key) => { onChange(key); setOpen(false); };

  return (
    <div className={classes.root}>
      <Drawer
        variant={desktop ? "permanent" : "temporary"}
        open={desktop || open}
        onClose={() => setOpen(false)}
        ModalProps={{ keepMounted: true }}
        className={classes.drawer}
        classes={{ paper: classes.paper }}
      >
        <div className={classes.brand}>
          <div className={classes.logo}><QueryStatsIcon /></div>
          <div>
            <Typography className={classes.brandName} variant="h6">QuerySense</Typography>
            <Typography className={classes.tagline}>Ask your case data</Typography>
          </div>
        </div>
        <List component="nav" aria-label="Main">
          {items.map((it) => (
            <ListItemButton key={it.key} selected={it.key === active} onClick={() => pick(it.key)} className={classes.navItem}>
              <ListItemIcon className={classes.navIcon}>{it.icon}</ListItemIcon>
              <ListItemText primary={it.label} />
            </ListItemButton>
          ))}
        </List>
      </Drawer>

      <div className={classes.main}>
        <AppBar position="sticky" elevation={0} className={classes.bar}>
          <Toolbar>
            {!desktop && (
              <IconButton edge="start" onClick={() => setOpen(true)} aria-label="Open menu"><MenuIcon /></IconButton>
            )}
            <div>
              <Typography variant="h6">{title}</Typography>
              <Typography variant="body2" color="text.secondary">{subtitle}</Typography>
            </div>
          </Toolbar>
        </AppBar>
        <main className={classes.content}>{children}</main>
      </div>
    </div>
  );
}
