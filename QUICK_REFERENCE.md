# Git Best Practices - Quick Reference Guide

## Branch Naming Quick Reference

```
main                                    Production branch
develop                                 Integration branch
feature/TICKET-NUMBER-description       New features
bugfix/TICKET-NUMBER-description        Bug fixes
hotfix/TICKET-NUMBER-description        Critical production fixes
release/vX.Y.Z                          Release preparation
```

**Examples:**
```
feature/ABC-123-add-jwt-validation
bugfix/ABC-456-fix-login-timeout
hotfix/ABC-789-critical-payment-bug
release/v1.2.0
```

## Commit Message Quick Reference

### Format
```
<type>(<scope>): <subject>

<body>

<footer>
```

### Types
- `feat` - New feature
- `fix` - Bug fix
- `docs` - Documentation
- `style` - Formatting
- `refactor` - Code refactoring
- `test` - Tests
- `chore` - Maintenance

### Example Commit
```
feat(auth): add JWT token validation

Implement JWT token validation middleware:
- Extract token from Authorization header
- Validate signature using secret key
- Check token expiration

Closes #ABC-123
```

## Pull Request Checklist

### Before Creating PR
- [ ] Branch created from `develop` (not `main`)
- [ ] Changes tested locally
- [ ] Code follows style guidelines
- [ ] Tests added/updated
- [ ] Documentation updated
- [ ] No debugging code committed
- [ ] Commit messages follow format
- [ ] PR size < 400 lines (ideal)

### Creating PR
- [ ] Use PR template (auto-populated)
- [ ] Fill all required sections
- [ ] Add appropriate labels
- [ ] Request 1-2 reviewers
- [ ] Reference related issues

### After PR Submission
- [ ] Monitor for reviewer feedback
- [ ] Respond to comments promptly
- [ ] Make requested changes
- [ ] Request re-review when ready
- [ ] Merge once approved

## Code Review Checklist Summary

### Quick Review (5 min)
- [ ] Does it do what the PR says?
- [ ] Any obvious bugs?
- [ ] Appropriate tests added?

### Standard Review (15-30 min)
- [ ] Code follows standards
- [ ] Logic is correct
- [ ] Error handling present
- [ ] No security issues
- [ ] Performance acceptable
- [ ] Documentation complete

### Detailed Review (if needed)
- [ ] SOLID principles applied
- [ ] Architecture is sound
- [ ] Tests are meaningful
- [ ] Code is maintainable
- [ ] No code duplication

## Common Git Commands

### Branch Management
```bash
# Create and switch to new branch
git checkout -b feature/ABC-123-my-feature

# Switch to existing branch
git checkout develop

# List all branches
git branch -a

# Delete local branch
git branch -d branch-name

# Delete remote branch
git push origin --delete branch-name
```

### Committing Changes
```bash
# Stage all changes
git add .

# Commit with message
git commit -m "type(scope): subject"

# Push to remote
git push origin feature/ABC-123-my-feature

# View commit history
git log --oneline
```

### Keeping Updated
```bash
# Fetch latest changes
git fetch origin

# Rebase on develop
git rebase origin/develop

# Push updated branch
git push origin feature/ABC-123-my-feature --force-with-lease
```

### Handling Conflicts
```bash
# Start rebase
git rebase origin/develop

# If conflicts occur, edit conflicted files

# Continue rebase
git rebase --continue

# Or abort if needed
git rebase --abort
```

## Review Timeline (SLA)

| Priority | Timeframe | Example |
|----------|-----------|---------|
| Critical (P1) | 4 hours | Database migration, security fix, payment bug |
| Normal (P2) | 24 hours | Feature development, standard bug fix |
| Low (P3) | 48 hours | Documentation, chore, minor fix |

## XML Documentation Template

```csharp
/// <summary>
/// Brief description of what this does.
/// </summary>
/// <param name="paramName">Description of parameter.</param>
/// <returns>Description of return value.</returns>
/// <exception cref="ExceptionType">When this exception is thrown.</exception>
public void MethodName(string paramName)
{
}
```

## Common Issues & Solutions

### Issue: Need to update feature branch with develop changes
```bash
git fetch origin
git rebase origin/develop
git push origin feature/ABC-123-my-feature --force-with-lease
```

### Issue: Accidentally committed to main
```bash
git reset HEAD~1              # Undo commit, keep changes
git push origin main --force-with-lease  # Force push (be careful!)
# Better: Create branch and PR
```

### Issue: Merge conflict while rebasing
```bash
# 1. Edit conflicted files and resolve
# 2. Stage resolved files
git add .
# 3. Continue rebase
git rebase --continue
```

### Issue: Need to squash multiple commits
```bash
git rebase -i HEAD~3         # Interactive rebase of last 3 commits
# Change 'pick' to 'squash' for commits to combine
# Save and write new commit message
git push origin feature/ABC-123-my-feature --force-with-lease
```

## Team Communication Patterns

### In PR Comments
- ✅ "Consider using dependency injection here..."
- ✅ "Great use of async/await! One suggestion..."
- ✅ "This looks good. Approved!"
- ❌ "This is wrong"
- ❌ "Why did you do it this way?"

### When Responding to Feedback
- "Thanks for the suggestion! I've made those changes in the latest commit."
- "Good point. I've updated the code to handle that edge case."
- "I had a question about your feedback..."

## Resources

- **Branch Strategy:** Gitflow or GitHub Flow
- **Commit Format:** Conventional Commits (https://www.conventionalcommits.org/)
- **Versioning:** Semantic Versioning (https://semver.org/)
- **Documentation:** Keep a CHANGELOG (https://keepachangelog.com/)

## Documentation Files

| File | Purpose |
|------|---------|
| README.md | Project overview and getting started |
| CONTRIBUTING.md | Contribution guidelines |
| CODE_REVIEW_GUIDELINES.md | Code review standards and checklist |
| ARCHITECTURE.md | Project structure and design |
| GIT_WORKFLOW_EXAMPLES.md | Real-world Git workflow examples |
| CHANGELOG.md | Release history and changes |
| QUICK_REFERENCE.md | This file |

## IDE Setup Recommendations

### Visual Studio / Rider
- Install GitFlow extension for easy branch creation
- Configure commit message template
- Set up pre-commit hooks for validation

### VS Code
- Install GitLens extension
- Install GitHub Pull Requests extension
- Configure Git in settings

## Pre-Commit Checklist

Before pushing your branch:
- [ ] Code compiles without errors
- [ ] All tests pass locally: `dotnet test`
- [ ] No warnings generated
- [ ] Code follows style guidelines
- [ ] XML comments added for public APIs
- [ ] No sensitive data committed
- [ ] Commit messages follow format
- [ ] Branch is up to date with develop

## Merge vs. Rebase

### Use Merge When
- Pull request to main/develop
- Merging long-lived branches
- Want to preserve history
- Collaborating on same branch

### Use Rebase When
- Updating feature branch with develop changes
- Cleaning up commit history
- Keeping history linear
- Before creating PR (optional)

## Example Workflow (Start to Finish)

```bash
# 1. Get latest develop
git checkout develop
git pull origin develop

# 2. Create feature branch
git checkout -b feature/ABC-123-new-feature

# 3. Make changes and commit
git add .
git commit -m "feat(orders): add cancellation"

# 4. Keep updated
git fetch origin
git rebase origin/develop

# 5. Push and create PR
git push origin feature/ABC-123-new-feature

# 6. After approval, merge in GitHub UI
# (or use command: git merge origin/develop)

# 7. Clean up
git checkout develop
git pull origin develop
git branch -d feature/ABC-123-new-feature
```

---

**Need more help?** See the full documentation:
- [CONTRIBUTING.md](CONTRIBUTING.md)
- [CODE_REVIEW_GUIDELINES.md](CODE_REVIEW_GUIDELINES.md)  
- [GIT_WORKFLOW_EXAMPLES.md](GIT_WORKFLOW_EXAMPLES.md)
- [ARCHITECTURE.md](ARCHITECTURE.md)
