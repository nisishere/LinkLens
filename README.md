# LinkLens

Paste a link and get a phishing risk score with the reasons behind it.

## Requirements
- .NET 10 SDK
- Node.js 22.22.3+ or 24.15+

## Run
Terminal 1:

    dotnet run --project src/LinkLens.Api --launch-profile http

Terminal 2:

    cd web
    npm install
    npm start

Open http://localhost:4200.

## Test
    dotnet test
    cd web && npm test

## Status
- [x] 1. Skeleton (API returns a hardcoded score)
- [ ] 2. Feature extractor (started: 5 features, 5 tests)
- [ ] 3. Rule-based score
- [ ] 4. ML.NET model
- [ ] 5. Redirects (with SSRF protection) and history
- [ ] 6. Deploy and write up results
