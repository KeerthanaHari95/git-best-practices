# Git Workflow Examples

This file provides real-world examples of how to use Git and GitHub following the best practices outlined in this repository.

## Example 1: Creating a Feature Branch

### Scenario
You need to implement JWT token validation for the authentication system.

### Steps

```bash
# 1. Switch to develop branch and get latest changes
git checkout develop
git pull origin develop

# 2. Create a feature branch using the naming convention
git checkout -b feature/ABC-123-jwt-token-validation

# 3. Make your changes
# - Edit src/YourApp.Api/Middleware/TokenValidationMiddleware.cs
# - Add tests in tests/YourApp.Application.Tests/
# - Update documentation

# 4. Commit your changes with proper message format
git add .
git commit -m "feat(auth): implement JWT token validation

Add JWT token validation middleware to secure API endpoints:
- Extract token from Authorization header
- Validate token signature using secret key
- Check token expiration and claims
- Return 401 Unauthorized for invalid tokens
- Log validation failures for audit trail

Implementation includes:
- TokenValidationMiddleware class
- ITokenValidator interface
- JwtTokenValidator implementation
- Unit tests with 100% coverage
- XML documentation comments

Closes #ABC-123"

# 5. Push to remote
git push origin feature/ABC-123-jwt-token-validation

# 6. Create Pull Request on GitHub
# - GitHub will suggest the PR template
# - Fill out all sections
# - Add appropriate labels
# - Request reviewers
```

### Git Log Output
```
commit abc123def456 (HEAD -> feature/ABC-123-jwt-token-validation)
Author: John Developer <john@company.com>
Date:   Wed Feb 16 10:30:00 2026 +0000

    feat(auth): implement JWT token validation

    Add JWT token validation middleware to secure API endpoints:
    - Extract token from Authorization header
    - Validate token signature using secret key
    - Check token expiration and claims
    - Return 401 Unauthorized for invalid tokens
    - Log validation failures for audit trail

    Implementation includes:
    - TokenValidationMiddleware class
    - ITokenValidator interface
    - JwtTokenValidator implementation
    - Unit tests with 100% coverage
    - XML documentation comments

    Closes #ABC-123
```

## Example 2: Fixing a Bug

### Scenario
Users are experiencing login failures because tokens expire 1 hour early due to a timezone bug.

### Steps

```bash
# 1. Create a bugfix branch
git checkout develop
git pull origin develop
git checkout -b bugfix/ABC-456-fix-token-expiration-timezone

# 2. Implement the fix
# - Fix: Convert all times to UTC in TokenValidator.cs
# - Test: Add tests for different timezones
# - Update: Document the timezone handling

# 3. Commit with proper message
git add src/YourApp.Application/Services/TokenValidator.cs tests/
git commit -m "fix(auth): resolve token expiration timezone issue

Token was expiring 1 hour early due to local timezone usage.
The system was calculating expiration using local time instead
of UTC, causing inconsistency across different timezones.

Solution:
- Convert all time operations to use UTC
- Update token creation to use DateTime.UtcNow
- Update token validation to compare UTC times
- Added timezone-specific unit tests

Verification:
- Tested with UTC-8 timezone (PST)
- Tested with UTC+9 timezone (JST)
- Tested with UTC timezone
- All edge cases pass

Fixes #ABC-456"

# 4. Push and create PR
git push origin bugfix/ABC-456-fix-token-expiration-timezone
```

## Example 3: Creating a Hotfix for Production

### Scenario
Critical bug: duplicate payments occurring on payment retry. Needs immediate fix in production.

### Steps

```bash
# 1. Start hotfix from main (production branch)
git checkout main
git pull origin main
git checkout -b hotfix/ABC-789-prevent-duplicate-payments

# 2. Implement the critical fix
# - Add idempotency key validation
# - Check payment history before processing
# - Add retry-safe logic

# 3. Commit with clear message
git add src/
git commit -m "fix(payments): prevent duplicate charge on retry

Critical fix: Payment service was processing duplicate charges
when clients retried failed payment requests, causing financial
impact for affected customers.

Root Cause:
- Idempotency key check was not implemented
- No payment history check before processing

Solution:
- Added idempotency key validation
- Check existing payments before processing
- Use database transaction for atomicity
- Log all payment attempts for audit trail

Impact:
- Prevents duplicate charges on retry
- Ensures payment idempotency
- Maintains transaction integrity

Tested:
- Simulated multiple rapid requests
- Verified single charge processed
- Verified idempotency key tracking
- All edge cases covered

Closes #ABC-789"

# 4. Create PR to main
git push origin hotfix/ABC-789-prevent-duplicate-payments
# Create PR to main with HIGH priority label

# 5. Once merged to main, also merge to develop
git checkout develop
git pull origin develop
git merge hotfix/ABC-789-prevent-duplicate-payments
git push origin develop

# 6. Create release tag
git tag -a v1.1.1 -m "Hotfix: Prevent duplicate payments"
git push origin v1.1.1
```

## Example 4: Updating Documentation

### Scenario
API documentation is outdated and needs refresh.

### Steps

```bash
# 1. Create docs branch
git checkout develop
git checkout -b docs/update-api-documentation

# 2. Update documentation files
# - Update README.md with new endpoints
# - Update API.md with current examples
# - Add swagger annotations

# 3. Commit documentation changes
git add docs/ README.md
git commit -m "docs: update API documentation

- Added new JWT validation endpoint documentation
- Updated authentication flow diagram
- Added code examples for token refresh
- Clarified error response formats
- Added troubleshooting section
- Updated prerequisite versions

Closes #ABC-999"

# 4. Push and create PR
git push origin docs/update-api-documentation
```

## Example 5: Responding to Code Review Feedback

### Scenario
Reviewer asked for changes to your code. You need to make improvements.

### Steps

```bash
# 1. You're still on your feature branch
git status
# On branch feature/ABC-123-jwt-token-validation

# 2. Make the requested changes
# - Refactor method into smaller functions
# - Add additional unit tests
# - Improve error messages

# 3. Stage and commit changes
git add .
git commit -m "refactor(auth): extract token parsing logic

Per code review feedback:
- Extract token parsing into separate TokenParser class
- Improve Single Responsibility Principle
- Add additional edge case tests
- Enhance error messages for debugging

This improves testability and maintainability."

# 4. Push updated code
git push origin feature/ABC-123-jwt-token-validation

# 5. GitHub will update the PR automatically
# - Add comment on PR: 'Changes made, ready for re-review'
# - Mark PR as ready for review if applicable
```

## Example 6: Handling Merge Conflicts

### Scenario
While working on your feature, someone merged changes to develop that conflict with yours.

### Steps

```bash
# 1. Fetch latest changes
git fetch origin

# 2. Rebase your branch onto latest develop
git rebase origin/develop

# 3. Git will notify of conflicts
# CONFLICT (content merge): Merge conflict in src/YourApp.Api/Startup.cs

# 4. Open the conflicted file and resolve manually
# Look for conflict markers:
# <<<<<<< HEAD (current branch)
# your code
# =======
# incoming code
# >>>>>>> origin/develop

# 5. Choose which changes to keep
# Keep your feature implementation but merge in their infrastructure changes

# 6. Stage the resolved file
git add src/YourApp.Api/Startup.cs

# 7. Continue the rebase
git rebase --continue

# 8. Force push (only to your own feature branch!)
git push origin feature/ABC-123-jwt-token-validation --force-with-lease

# The --force-with-lease flag is safer than --force
# It prevents accidentally overwriting others' work
```

## Example 7: Cherry-picking a Commit

### Scenario
A bug fix was merged to develop but you need it in your release branch immediately.

### Steps

```bash
# 1. Find the commit hash
git log develop | grep "fix(payments)"
# commit abc123def456

# 2. Switch to your release branch
git checkout release/v1.1.0

# 3. Cherry-pick the commit
git cherry-pick abc123def456

# 4. If conflicts occur, resolve them
# (same as merge conflict resolution)

# 5. Push the cherry-picked commit
git push origin release/v1.1.0
```

## Example 8: Creating a Release

### Scenario
You need to create a release for v1.2.0 with bug fixes and new features.

### Steps

```bash
# 1. Create release branch from develop
git checkout develop
git pull origin develop
git checkout -b release/v1.2.0

# 2. Update version numbers
# - Update package.json or .csproj version
# - Update API version in documentation
# - Update CHANGELOG.md

git commit -m "chore(release): bump version to v1.2.0

- Updated package version to 1.2.0
- Updated changelog with new features and fixes
- Updated API documentation version references"

# 3. Create release PR
git push origin release/v1.2.0
# Create PR with title: 'Release: v1.2.0'

# 4. Once approved, merge to main
# Create PR to main and merge with --no-ff flag

# 5. Create release tag
git checkout main
git pull origin main
git tag -a v1.2.0 -m "Release version 1.2.0

Features:
- JWT token validation
- Order cancellation

Bug Fixes:
- Token expiration timezone issue
- Payment duplicate charge

See CHANGELOG.md for full details"

# 6. Push tag
git push origin v1.2.0

# 7. Also merge release branch back to develop
git checkout develop
git pull origin develop
git merge release/v1.2.0
git push origin develop

# 8. Clean up release branch
git branch -d release/v1.2.0
git push origin --delete release/v1.2.0
```

## Example 9: Squashing Commits Before Merge

### Scenario
You have multiple small commits that should be combined into one clean commit.

### Steps

```bash
# 1. Check your commit history
git log --oneline -5
# abc1234 WIP: add tests
# def5678 WIP: fix typo
# ghi9012 WIP: refactor method
# jkl3456 feat: add token validation
# mno7890 Initial commit

# 2. Start interactive rebase
git rebase -i HEAD~3
# This opens editor with last 3 commits

# 3. Edit the rebase instructions
# Change 'pick' to 'squash' (or 's') for commits you want to combine:
# pick abc1234 WIP: add tests
# squash def5678 WIP: fix typo
# squash ghi9012 WIP: refactor method

# 4. Save and exit
# Git will open editor to create combined commit message

# 5. Write the final commit message
git commit -m "feat(auth): add JWT token validation

Comprehensive JWT token validation implementation:
- Token signature verification
- Expiration validation
- Claims validation
- Proper error handling
- Unit tests with 100% coverage
- XML documentation"

# 6. Force push (only to your own feature branch!)
git push origin feature/ABC-123-jwt-token-validation --force-with-lease
```

## Example 10: Undoing Mistakes

### Scenario: Uncommit changes without losing work

```bash
# You committed something you didn't mean to
# But the commit hasn't been pushed yet

# Undo the last commit but keep changes
git reset HEAD~1

# Now you can make more changes or recommit
```

### Scenario: Undo pushed commits (use with caution!)

```bash
# Only do this if others haven't pulled your changes
# Create a new commit that reverts the changes

git revert abc123def456
git push origin feature/ABC-123-jwt-token-validation

# This is safer than force push as it preserves history
```

### Scenario: Completely discard local changes

```bash
# WARNING: This is destructive and cannot be undone
git reset --hard origin/develop

# This discards all uncommitted changes
```

## Common Commands Reference

### Branch Management
```bash
# List all branches
git branch -a

# Delete a local branch
git branch -d branch-name

# Delete a remote branch
git push origin --delete branch-name

# Rename current branch
git branch -m new-name
```

### Commit Management
```bash
# View commit history
git log --oneline -10

# View changes in a commit
git show abc123def456

# View all changes not yet staged
git diff

# View all staged changes
git diff --cached
```

### Stashing Changes
```bash
# Save current changes without committing
git stash

# List all stashes
git stash list

# Apply most recent stash
git stash pop

# Apply specific stash
git stash apply stash@{0}
```

### Remote Management
```bash
# View remote URLs
git remote -v

# Add new remote
git remote add upstream https://github.com/upstream/repo.git

# Update from remote
git fetch origin

# Sync fork with upstream
git fetch upstream
git checkout develop
git merge upstream/develop
git push origin develop
```

## Review Process Example

### As a PR Author

```bash
1. Create branch from develop
2. Make changes with clear commits
3. Create PR with complete template
4. Respond to review feedback promptly
5. Make requested changes in new commits
6. Request re-review
7. Once approved, merge to develop
```

### As a Reviewer

```bash
1. Check PR size (< 400 lines ideal)
2. Read PR description to understand intent
3. Review code against checklist
4. Run locally and test if needed
5. Leave constructive feedback
6. Approve when all concerns addressed
7. Merge when ready
```

---

For more information, see [CONTRIBUTING.md](CONTRIBUTING.md) and [CODE_REVIEW_GUIDELINES.md](CODE_REVIEW_GUIDELINES.md).
