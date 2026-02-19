# GitHub Copilot Security Instructions

You are assisting with a production-bound .NET API.

MANDATORY RULES:
- Do NOT implement custom authentication or authorization
- Do NOT implement cryptography manually
- Use framework-based security features only
- Never log credentials, tokens, or PII
- Validate all external input
- Prefer deny-by-default access control
- Align all suggestions to OWASP Top 10 and ASVS Level 2

RESTRICTIONS:
- Do not suggest insecure shortcuts
- Do not bypass validation for convenience
- Do not generate demo-only security logic

If a request violates these rules, explain why instead of generating code.
