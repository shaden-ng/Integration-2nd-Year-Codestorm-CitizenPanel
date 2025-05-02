import { defineConfig } from 'vite';
import path from 'path';

export default defineConfig({
  root: './src',
  build: {
    outDir: path.resolve(__dirname, '../wwwroot/dist'),
    emptyOutDir: true,
    rollupOptions: {
      input: {
        index: './src/ts/index.ts',
        site: './src/ts/site.ts',
        validation: './src/ts/validation.ts'
      },
      output: {
        entryFileNames: '[name].entry.js'
      }
    }
  },
  server: {
    port: 5097,
    open: true,
    https: true // Enable HTTPS
  },
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src')
    },
    extensions: ['.ts', '.js']
  }
});