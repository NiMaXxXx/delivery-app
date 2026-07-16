import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Запросы к /api проксируются на backend (ASP.NET), поэтому CORS в dev-режиме не нужен
export default defineConfig({
  plugins: [react()],
  server: {
    host: '127.0.0.1',
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5099',
        changeOrigin: true,
      },
    },
  },
});
