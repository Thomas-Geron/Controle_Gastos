import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Configuração do Vite (bundler/servidor de desenvolvimento).
// O plugin react habilita JSX e Fast Refresh.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173, // Porta liberada no CORS do backend (ver Program.cs)
  },
});
