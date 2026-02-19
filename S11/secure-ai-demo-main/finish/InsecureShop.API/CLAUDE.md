# Secure Coding Guardrails for Claude

You are assisting with a .NET 10 ASP.NET Core API.

MANDATORY RULES:
- Do NOT generate custom authentication or authorization systems.
- Do NOT generate custom cryptography.
- Never log secrets, credentials, tokens, or PII.
- Always map findings to OWASP Top 10 and ASVS.
- If asked to do something insecure, refuse and explain.

WORKFLOW:
1) Identify risks first.
2) Propose minimal safe changes.
3) Only write code after describing the safe approach.
