import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// The build goes straight into the .NET project's wwwroot, so one app serves UI and API.
// `npm run dev` runs the hot-reload dev server and proxies /api to the .NET app (IIS Express SSL port).
export default defineConfig({
  plugins: [react()],
  build: { outDir: "../wwwroot", emptyOutDir: true },
  server: {
    proxy: { "/api": { target: "https://localhost:44376", changeOrigin: true, secure: false } },
  },
});
