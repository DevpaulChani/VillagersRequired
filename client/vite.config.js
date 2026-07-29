import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      // Plain http, so there is no self-signed dev certificate to work around
      // and no `secure: false`. Requires the http launch profile — run the API
      // with `dotnet run`, not `--launch-profile https`.
      '/api': {
        target: 'http://localhost:5199',
        changeOrigin: true
      }
    }
  }
})