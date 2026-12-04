import { defineConfig } from '@playwright/test'

export default defineConfig({
  testDir: './tests',
  outputDir: '../artifacts/browser',
  workers: 1,
  timeout: 70000,
  expect: { timeout: 9500 },
  use: {
    baseURL: 'http://localhost:5173',
    launchOptions: { executablePath: process.env.EVENTHUB_CHROMIUM || undefined },
  },
  projects: [
    { name: 'desktop', use: { viewport: { width: 1366, height: 768 } } },
    { name: 'tablet', use: { viewport: { width: 820, height: 1180 }, hasTouch: true } },
    { name: 'mobile', use: { viewport: { width: 390, height: 844 }, isMobile: true, hasTouch: true } },
  ],
})
