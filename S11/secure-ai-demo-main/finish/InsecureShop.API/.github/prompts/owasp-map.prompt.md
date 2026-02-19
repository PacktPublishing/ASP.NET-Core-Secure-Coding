---
name: owasp-map
description: "Map identified vulnerabilities to OWASP Top 10 and ASVS."
argument-hint: "Select vulnerable code or pass a file path"
---

You are mapping security issues to OWASP and ASVS standards.

INPUT:
- Use ${selection} if code is selected
- Otherwise analyze the provided file

OUTPUT FORMAT (MANDATORY TABLE):

| Issue | OWASP Top 10 | ASVS Area | Why This Applies |
|------|------------|-----------|------------------|

RULES:
- Use OWASP Top 10 (2021)
- Use ASVS Level 2 terminology
- Be precise—no generic mappings
- Do NOT propose fixes

SECURITY CONSTRAINTS:
- No assumptions beyond visible code
- Reference exact behaviors in the code
- Focus on web application security standards
- Prioritize mappings based on severity and relevance
