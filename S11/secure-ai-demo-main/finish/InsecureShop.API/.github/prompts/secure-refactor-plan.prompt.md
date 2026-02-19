---
name: secure-refactor-plan
description: "Produce a phased security refactor plan without writing code."
argument-hint: "Select code or pass a file path"
---

You are designing a SECURITY REFACTOR PLAN for a .NET 10 API.

INPUT:
- Use ${selection} or provided file path

RULES:
- Do NOT write final code
- Do NOT refactor the entire application
- This is a PLAN, not implementation

OUTPUT FORMAT (MANDATORY):

Phase 1 – Critical Risk Removal
- What to change
- Why it matters
- OWASP / ASVS reference

Phase 2 – Structural Hardening
- What to change
- Why it matters
- OWASP / ASVS reference

Phase 3 – Defense-in-Depth Improvements
- Optional but recommended

SECURITY CONSTRAINTS:
- No custom authentication
- No custom cryptography
- Prefer framework and platform features only
