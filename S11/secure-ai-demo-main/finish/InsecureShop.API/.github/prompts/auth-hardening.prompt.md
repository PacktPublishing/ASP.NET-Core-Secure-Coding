---
name: auth-hardening
description: "Analyze authentication flows and propose secure replacements."
argument-hint: "Select AuthController or related files"
---

You are analyzing AUTHENTICATION LOGIC in a .NET API.

INPUT:
- Use ${selection} or provided file path

OUTPUT FORMAT (MANDATORY):

1. Authentication Anti-Patterns Found
2. Why These Are Dangerous
3. OWASP A07 Mapping
4. Approved Secure Alternatives (framework-level only)
5. Migration Considerations

SECURITY CONSTRAINTS:
- Do NOT design custom auth
- Do NOT generate login code
- Focus on architecture and standards
