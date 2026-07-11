/// <reference types="vitest/config" />
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Destino del API para el proxy del dev server. En Docker se pasa VITE_API_TARGET=http://api:8080;
// en local por defecto apunta al API publicado en el puerto 5000.
const apiTarget = process.env.VITE_API_TARGET ?? 'http://localhost:5000'

const proxy = {
  '/api': { target: apiTarget, changeOrigin: true },
  '/health': { target: apiTarget, changeOrigin: true },
}

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: { proxy },
  preview: { proxy },
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: ['./src/test/setup.ts'],
  },
})
