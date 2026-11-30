import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

// In development the API runs on :5100 and Vite forwards /api and /uploads to it,
// so the browser sees ONE origin (no CORS, same setup as production behind a reverse proxy).
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '/api': 'http://localhost:5100',
      '/uploads': 'http://localhost:5100',
    },
  },
})
