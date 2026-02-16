# Best Practices by Scenario

This document provides guidance for common development scenarios encountered when following Git best practices.

## Scenario 1: Starting Your First Feature

### ✅ What to Do

1. **Sync with Latest Development**
   ```bash
   git checkout develop
   git pull origin develop
   ```

2. **Create Feature Branch**
   ```bash
   git checkout -b feature/ABC-123-user-login
   ```

3. **Make Your Changes**
   - Keep changes focused
   - Follow coding standards
   - Add comprehensive tests
   - Add XML documentation

4. **Commit Often with Clear Messages**
   ```bash
   git add .
   git commit -m "feat(auth): add login endpoint"
   ```

5. **Create Pull Request**
   - Use PR template
   - Link issue: "Closes #ABC-123"
   - Request 2 reviewers
   - Add labels

### ❌ What NOT to Do

- ❌ Commit directly to `develop` or `main`
- ❌ Create feature from `main` branch
- ❌ Make multiple unrelated changes in one PR
- ❌ Commit debugging code or console.log statements
- ❌ Use vague commit messages like "fixes stuff"
- ❌ Create PR without description

---

## Scenario 2: Code Review Feedback Received

### ✅ What to Do

1. **Read Feedback Carefully**
   - Assume good intent
   - Ask clarifying questions if needed
   - Discuss disagreements respectfully

2. **Make Requested Changes**
   - Fix the code as suggested
   - Test locally before committing
   - Add new commit for each change request

3. **Commit with Clear Message**
   ```bash
   git add .
   git commit -m "refactor: address PR review feedback

   - Extracted token parsing logic per review
   - Added edge case tests for null values
   - Improved error messages"
   ```

4. **Push and Request Re-review**
   ```bash
   git push origin feature/ABC-123-user-login
   ```
   - Comment: "@reviewer Ready for re-review"
   - Mark resolved in review comments

### Example Review Exchange

**Reviewer:** "This method is doing too much. Consider splitting the validation and processing into separate methods."

**You:** "Good point! I've refactored it into ValidateLogin and ProcessLogin methods. Please review."

**✅ Correct Response** - Action-oriented and professional

**❌ Wrong Response** - "I like my way better" or defensive tone

---

## Scenario 3: Merge Conflict Occurred

### ✅ What to Do

1. **Update Your Branch**
   ```bash
   git fetch origin
   git rebase origin/develop
   ```

2. **Git Reports Conflict**
   ```
   CONFLICT (content merge): Merge conflict in src/LoginService.cs
   ```

3. **Resolve Conflicts**
   - Open the conflicted file
   - Look for markers: `<<<<<<<`, `=======`, `>>>>>>>`
   - Keep the best version (usually yours + their changes)
   - Test the merged code

4. **Continue Rebase**
   ```bash
   git add src/LoginService.cs
   git rebase --continue
   ```

5. **Push Updated Branch**
   ```bash
   git push origin feature/ABC-123-user-login --force-with-lease
   ```

### Conflict Example

```csharp
// CONFLICT: You added logging, they added validation
<<<<<<< HEAD (your branch)
_logger.LogInformation("User login attempt");
await _loginService.LoginAsync(request);
=======
if (request.Username == null)
    throw new ArgumentNullException(nameof(request.Username));
await _loginService.LoginAsync(request);
>>>>>>> origin/develop

// RESOLVED: Keep both
_logger.LogInformation("User login attempt");
if (request.Username == null)
    throw new ArgumentNullException(nameof(request.Username));
await _loginService.LoginAsync(request);
```

---

## Scenario 4: Found a Bug in Production

### ✅ What to Do

1. **Create Hotfix Branch from Main**
   ```bash
   git checkout main
   git pull origin main
   git checkout -b hotfix/ABC-999-payment-failure
   ```

2. **Fix the Bug**
   - Make minimal changes
   - Test thoroughly
   - Add regression test

3. **Commit with Urgent Marker**
   ```bash
   git add .
   git commit -m "fix(payment): resolve duplicate charge bug

   Critical: Payment service was processing duplicate charges
   on retry due to missing idempotency validation.
   
   Fix: Added transaction isolation and idempotency keys"
   ```

4. **Create PR to Main**
   ```bash
   git push origin hotfix/ABC-999-payment-failure
   ```
   - Create PR with HIGH priority
   - Explain urgency
   - Notify team leads

5. **After Merge to Main**
   ```bash
   # Also merge to develop
   git checkout develop
   git pull origin develop
   git merge hotfix/ABC-999-payment-failure
   git push origin develop
   ```

---

## Scenario 5: Need to Keep Feature Branch Updated

### ✅ What to Do

1. **Fetch Latest Changes**
   ```bash
   git fetch origin
   ```

2. **Check Status**
   ```bash
   git status
   # Your branch is behind origin/develop by 3 commits
   ```

3. **Rebase onto Develop**
   ```bash
   git rebase origin/develop
   ```

4. **Handle Conflicts if Any**
   - Resolve (see Scenario 3)
   - Continue rebase

5. **Push Updated Branch**
   ```bash
   git push origin feature/ABC-123-user-login --force-with-lease
   ```

### Why Use `--force-with-lease`?

- **`git push --force`** ❌ Dangerous - could overwrite others' work
- **`git push --force-with-lease`** ✅ Safe - checks remote before forcing

---

## Scenario 6: Need to Undo Changes

### Scenario 6A: Undo Uncommitted Changes

```bash
# See what changed
git diff

# Discard all changes (WARNING: cannot undo)
git reset --hard

# Or discard specific file
git checkout -- filename
```

### Scenario 6B: Undo Last Commit (Not Pushed)

```bash
# Keep the changes, undo the commit
git reset HEAD~1

# Make more changes if needed
git add .
git commit -m "corrected message"
```

### Scenario 6C: Undo Pushed Commit

```bash
# Create a new commit that reverts the changes
git revert abc123def456

# Push the revert
git push origin feature/ABC-123-user-login
```

---

## Scenario 7: Squash Multiple Commits

### Why Squash?
- Cleaner Git history
- Logical grouping of changes
- Before PR merge (optional)

### ✅ How to Do It

1. **Start Interactive Rebase**
   ```bash
   git rebase -i HEAD~3  # Last 3 commits
   ```

2. **Edit Instructions**
   ```
   pick abc1234 feat: add login endpoint
   squash def5678 WIP: fix validation
   squash ghi9012 WIP: add tests
   ```

3. **Write Combined Commit**
   ```
   feat(auth): add login endpoint with validation and tests
   
   Complete authentication endpoint implementation:
   - Login endpoint with JWT token generation
   - Input validation for username/password
   - Unit tests for success and error cases
   - Comprehensive logging
   ```

4. **Push Updated History**
   ```bash
   git push origin feature/ABC-123-user-login --force-with-lease
   ```

---

## Scenario 8: Release Process

### ✅ Release Checklist

1. **Create Release Branch**
   ```bash
   git checkout develop
   git pull origin develop
   git checkout -b release/v1.2.0
   ```

2. **Update Version**
   - Update csproj version to 1.2.0
   - Update CHANGELOG.md
   - Update API documentation

3. **Commit Version Updates**
   ```bash
   git commit -m "chore(release): bump to v1.2.0"
   ```

4. **Create PR to Main**
   ```bash
   git push origin release/v1.2.0
   ```
   - PR title: "Release: v1.2.0"
   - Include changelog summary
   - Request tech lead approval

5. **After Main Merge**
   ```bash
   # Create tag
   git checkout main
   git pull origin main
   git tag -a v1.2.0 -m "Release v1.2.0 - See CHANGELOG.md"
   git push origin v1.2.0
   ```

6. **Merge Back to Develop**
   ```bash
   git checkout develop
   git pull origin develop
   git merge release/v1.2.0
   git push origin develop
   ```

7. **Clean Up**
   ```bash
   git branch -d release/v1.2.0
   git push origin --delete release/v1.2.0
   ```

---

## Scenario 9: Cherry-pick a Specific Commit

### Use Case
A critical fix was merged to develop, but your release branch needs it now.

### ✅ How to Do It

1. **Find the Commit Hash**
   ```bash
   git log --oneline develop | grep "payment fix"
   # abc123def456 fix: payment processing error
   ```

2. **Switch to Your Branch**
   ```bash
   git checkout release/v1.1.1
   ```

3. **Cherry-pick the Commit**
   ```bash
   git cherry-pick abc123def456
   ```

4. **Push**
   ```bash
   git push origin release/v1.1.1
   ```

---

## Scenario 10: Recover Deleted Branch

### ✅ Recovery Steps

1. **Find the Branch**
   ```bash
   git reflog
   # Shows all recent branch changes
   ```

2. **Recover from Reflog**
   ```bash
   # Recreate branch from commit hash
   git checkout -b feature/ABC-123-user-login abc123def456
   ```

3. **Push to Remote**
   ```bash
   git push origin feature/ABC-123-user-login
   ```

---

## Common Mistakes & How to Avoid Them

### ❌ Mistake 1: Committing Secrets
```csharp
// WRONG: Hardcoded credentials
string apiKey = "sk_live_abc123def456";
```

**Solution:** Use configuration files and environment variables
```bash
# In appsettings.json (not in git)
"ApiKey": "${API_KEY}"

# In environment
export API_KEY="sk_live_abc123def456"
```

### ❌ Mistake 2: Large Commits
**Problem:** PR with 1500 lines is hard to review

**Solution:** Break into logical commits/PRs
```bash
# Instead of one PR with:
# - Authentication feature (400 lines)
# - Notification service (400 lines)
# - Bug fix (300 lines)

# Create three PRs:
# 1. feature/ABC-123-authentication (400 lines)
# 2. feature/ABC-124-notifications (400 lines)
# 3. bugfix/ABC-125-timeout-issue (100 lines)
```

### ❌ Mistake 3: Vague Commit Messages
```
git commit -m "fix stuff"           # ❌ Too vague
git commit -m "more updates"        # ❌ No context

git commit -m "fix(auth): resolve token validation bug

Token was expiring prematurely due to UTC
conversion issue. Added proper timezone handling."  # ✅ Clear
```

### ❌ Mistake 4: Not Testing Before PR
**Solution:** Always test locally
```bash
dotnet test
dotnet build
# Verify the feature works manually
```

### ❌ Mistake 5: Force Pushing to Shared Branches
```bash
git push origin main --force        # ❌ NEVER for main/develop

git push origin feature/ABC-123 --force-with-lease  # ✅ OK for feature
```

---

## Summary Checklist

- ✅ Create branch from correct base (feature → develop)
- ✅ Use consistent branch naming
- ✅ Write clear, structured commit messages
- ✅ Keep PRs focused and reasonably sized
- ✅ Request appropriate reviewers
- ✅ Respond to feedback promptly
- ✅ Test before committing
- ✅ Don't commit secrets or debug code
- ✅ Keep feature branches updated
- ✅ Use --force-with-lease, not --force
- ✅ Follow review guidelines
- ✅ Document complex decisions

---

For detailed information, see:
- [CONTRIBUTING.md](CONTRIBUTING.md)
- [CODE_REVIEW_GUIDELINES.md](CODE_REVIEW_GUIDELINES.md)
- [GIT_WORKFLOW_EXAMPLES.md](GIT_WORKFLOW_EXAMPLES.md)
- [QUICK_REFERENCE.md](QUICK_REFERENCE.md)
