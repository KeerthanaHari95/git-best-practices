## Description
Brief description of what this PR accomplishes and why these changes were made.

## Type of Change
- [ ] Bug fix (fixes issue, no API change)
- [ ] New feature (adds functionality)
- [ ] Breaking change (API changes that could break existing code)
- [ ] Documentation update
- [ ] Performance improvement
- [ ] Code refactoring

## Related Issues
Closes #ABC-123

## Changes Made
Provide detailed bullet points of the changes:
- First change
- Second change  
- Third change

## How Has This Been Tested?
Describe the testing approach:
- [ ] Unit tests added/updated
- [ ] Integration tests added/updated
- [ ] Manual testing completed
- [ ] All existing tests pass
- [ ] Test coverage >= 80% for new code

**Test Coverage:**
- Unit tests: X% coverage
- Integration tests: included
- Manual testing: steps to reproduce

## Performance Impact
- [ ] No performance impact
- [ ] Minor performance improvement
- [ ] Minor performance regression
- [ ] Significant performance change (needs analysis)

Performance analysis (if applicable):
- Before: [metrics]
- After: [metrics]

## Screenshots (if applicable)
Add screenshots for UI changes or visual improvements.

## Checklist
Code Quality:
- [ ] Code follows style guidelines of this project
- [ ] I have performed a self-review of my own code
- [ ] Comments added for complex logic
- [ ] Code is DRY (not repeating myself)
- [ ] No magic numbers or strings (used constants)
- [ ] Variable/method names are meaningful

Documentation:
- [ ] Documentation updated (README, API docs, etc.)
- [ ] XML comments added for public APIs
- [ ] Complex logic is explained
- [ ] Commit messages follow conventional commits format

Testing:
- [ ] Tests added for new functionality
- [ ] Tests added for edge cases
- [ ] Tests added for error conditions
- [ ] All tests pass locally
- [ ] No flaky or skipped tests

Standards:
- [ ] Code follows SOLID principles
- [ ] No code smells detected
- [ ] No unnecessary dependencies added
- [ ] No security vulnerabilities

## Dependencies
List any new dependencies or library versions changed:
- Dependency X: version Y
- Dependency Z: version W

## Migration Guide (if applicable)
For breaking changes, provide migration steps:

```
// Old code:
await service.DoSomething(param1);

// New code:
await service.DoSomethingNew(param1, param2);
```

## Rollback Plan (if applicable)
Steps to rollback if needed:
1. Step 1
2. Step 2

## Additional Notes
Any additional context that reviewers should know:
- Architectural decisions and why
- Trade-offs considered
- Future improvements planned
- Known limitations

## Reviewer Notes
- Approve PR if all items in checklist are satisfied
- Blockers: [if any]
- Priority: Priority 1 / Priority 2 / Priority 3

---

**PR Size Guide:**
- Ideal: < 400 lines changed
- Maximum: < 800 lines changed
- If larger: consider breaking into smaller PRs

**Review SLA:**
- Critical: 4 hours
- Normal: 24 hours  
- Low: 48 hours
