---
applyTo: "**/*.cs"
---

.NET 10 SECURITY RULES:
- Never build SQL with string concatenation.
- Always use parameterization/EF Core LINQ.
- Add [Authorize] to protected endpoints and prefer policy-based auth.
- Never return exception details or stack traces to clients.
- Never store secrets in appsettings.json; prefer environment variables/secret stores.
- Use CancellationToken in I/O endpoints.
