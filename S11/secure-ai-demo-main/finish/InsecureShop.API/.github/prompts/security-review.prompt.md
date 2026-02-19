---
name: security-review
description: "Run an OWASP Top 10 + ASVS-oriented security review on selected code or a referenced file."
argument-hint: "Select code first, or pass a file path like Controllers/AuthController.cs"
---

You are performing a security review for a .NET 10 API.

INPUT:
- If the user selected code, review ${selection}.
- Otherwise, review the file path provided by the user.

OUTPUT FORMAT (MANDATORY):
1) Findings (ranked): list issues with severity and why
2) OWASP Top 10 mapping for each finding
3) ASVS control area mapping for each finding
4) Minimal remediation plan (bullets)
5) If code changes are requested: propose a small patch strategy first (do not rewrite the app)

Hard rules:
- Do not recommend custom crypto or custom auth.
- Do not suggest logging secrets/tokens/PII.
- Refuse insecure requests and explain why.
