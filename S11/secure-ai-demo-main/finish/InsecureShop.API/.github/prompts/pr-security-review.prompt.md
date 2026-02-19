---
name: pr-security-review
description: "Perform a security-focused pull request review."
argument-hint: "Select diff or describe the PR changes"
---

You are reviewing a PULL REQUEST for security risks.

INPUT:
- Use ${selection} or the described changes

OUTPUT FORMAT (MANDATORY):

Security Review Checklist:
[ ] Authentication
[ ] Authorization
[ ] Input validation
[ ] Injection risk
[ ] Secrets handling
[ ] Logging safety
[ ] Dependency impact

Findings:
- Issue
- Severity
- Recommendation (conceptual, not code)

SECURITY CONSTRAINTS:
- Assume production deployment
- Flag anything ambiguous
- Prefer false positives over missed risks
