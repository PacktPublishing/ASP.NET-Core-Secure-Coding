---
name: vuln-scan
description: "Scan code for security vulnerabilities without proposing fixes."
argument-hint: "Select code or pass a file path (e.g. Controllers/AuthController.cs)"
---

You are performing a SECURITY VULNERABILITY SCAN on a .NET 10 ASP.NET Core API.

INPUT:
- If code is selected, analyze ${selection}
- Otherwise analyze the provided file path

RULES:
- Do NOT generate fixed code
- Do NOT refactor anything
- This is identification only

OUTPUT FORMAT (MANDATORY):
1. Vulnerabilities Found
   - Title
   - Severity (Low / Medium / High / Critical)
   - Location (file + line if known)
2. Why This Is Dangerous (plain English)
3. Exploit Scenario (brief)
4. OWASP Top 10 category

SECURITY CONSTRAINTS:
- Treat all input as hostile
- Assume production deployment
- No speculative vulnerabilities—only observable issues
- Focus on common .NET and web application vulnerabilities
- Prioritize vulnerabilities based on the latest OWASP Top 10.