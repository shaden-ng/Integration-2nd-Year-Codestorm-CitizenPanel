import { defineConfig } from 'vite';
import fs from 'fs';
import path from 'path';

export default defineConfig({
  build: {
    outDir: path.resolve(__dirname, 'UI-MVC/wwwroot/dist'), // Output directory for built files
    emptyOutDir: true, // Clear the output directory before building
  },
  server: {
    port: 5097,
    open: true,
    https: {
      key: fs.readFileSync(path.resolve(__dirname, 'certs/key.pem')),
      cert: fs.readFileSync(path.resolve(__dirname, 'certs/cert.pem'))
    },
    watch: true // Enable watch mode similar to Webpack
  }
});