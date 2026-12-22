import { defineConfig } from "@playwright/test";
import { randomBytes } from "node:crypto";

const database = process.env.TESTALUME_TEST_DATABASE_CONNECTIONSTRING;
if (!database || !/Database=testalume_integration_tests\b/i.test(database)) {
  throw new Error("Defina TESTALUME_TEST_DATABASE_CONNECTIONSTRING para o banco testalume_integration_tests.");
}

export const apiEnvironment = {
  ASPNETCORE_ENVIRONMENT: "Development",
  TESTALUME_DATABASE_CONNECTIONSTRING: database,
  SecurityKey: process.env.SecurityKey ?? randomBytes(48).toString("base64"),
  RateLimiting__IdentityPerMinute: "1000",
  Web__BaseUrl: "http://localhost:3099",
};

export default defineConfig({
  testDir: "e2e",
  timeout: 120_000,
  expect: { timeout: 15_000 },
  reporter: "list",
  use: {
    baseURL: "http://localhost:3099",
    // Localmente usa o Edge já instalado; no CI, o Chromium do Playwright.
    channel: process.env.CI ? undefined : "msedge",
  },
  webServer: [
    {
      // O build restaura os pacotes, necessário em um clone limpo.
      command:
        "dotnet build api_rest.csproj && dotnet ef database update --no-build --project api_rest.csproj && dotnet run --no-build --project api_rest.csproj --no-launch-profile --urls http://localhost:5099",
      cwd: "../backend",
      url: "http://localhost:5099/swagger/v1/swagger.json",
      env: apiEnvironment,
      timeout: 180_000,
    },
    {
      command: "npm run build && npm run start -- --port 3099",
      url: "http://localhost:3099/login",
      env: { API_URL: "http://localhost:5099" },
      timeout: 180_000,
    },
  ],
});
