# Contributing Guidelines

Welcome! We appreciate your interest in contributing to this Git Best Practices project. This guide will help you understand our development workflow and standards.

## Code of Conduct

- Be respectful and inclusive
- Assume good intent in code reviews
- Focus on ideas, not individuals
- Report violations to the team

## Getting Started

1. **Fork the repository** (if external contributor)
2. **Clone the repository**
   ```bash
   git clone https://github.com/yourorg/git-best-practices.git
   ```
3. **Create a branch** following our naming conventions
4. **Make your changes** following our coding standards
5. **Submit a Pull Request** using our PR template

## Branch Naming Conventions

### Feature Branch
```
feature/ABC-123-brief-description
```
- Use ticket number from your issue tracking system
- Use hyphens to separate words
- Keep description concise (3-5 words)

**Example:**
```bash
git checkout -b feature/ABC-123-user-authentication
git checkout -b feature/ABC-456-add-order-cancellation
```

### Bugfix Branch
```
bugfix/ABC-456-fix-brief-description
```
- Prefix with `bugfix/`
- Include ticket number
- Describe the bug being fixed

**Example:**
```bash
git checkout -b bugfix/ABC-456-fix-login-error
git checkout -b bugfix/ABC-789-resolve-payment-timeout
```

### Hotfix Branch
```
hotfix/ABC-789-critical-fix-description
```
- Only for critical production issues
- Branch from `main`, not `develop`
- Merge back to both `main` and `develop`

**Example:**
```bash
git checkout main
git checkout -b hotfix/ABC-789-critical-payment-fix
```

### Release Branch
```
release/v1.2.0
```
- Used for release preparation
- Branch from `develop`
- Only bug fixes allowed
- Merge to `main` and back to `develop`

**Example:**
```bash
git checkout develop
git checkout -b release/v1.2.0
```

## Commit Message Format

We follow the Conventional Commits specification.

### Format
```
<type>(<scope>): <subject>

<body>

<footer>
```

### Type
Must be one of the following:

- **feat:** A new feature
- **fix:** A bug fix
- **docs:** Documentation only changes
- **style:** Changes that do not affect the meaning of the code (formatting, semicolons, etc.)
- **refactor:** A code change that neither fixes a bug nor adds a feature
- **test:** Adding missing tests or correcting existing tests
- **chore:** Changes to the build process, dependencies, or development tools

### Scope
The scope specifies what part of the codebase is affected:
- `auth` - Authentication functionality
- `orders` - Order management
- `payments` - Payment processing
- `inventory` - Inventory management
- `notifications` - Email/notification system
- `api` - API endpoints
- `database` - Database schema/queries
- etc.

### Subject
- Use imperative mood ("add" not "added" or "adds")
- Don't capitalize first letter
- No period (.) at the end
- Limit to 50 characters
- Be specific and descriptive

### Body
- Wrap at 72 characters
- Explain **what** and **why**, not how
- Separate from subject by blank line
- Use bullet points for multiple changes

### Footer
- Reference issue tickets: `Closes #ABC-123`
- Can reference multiple issues: `Closes #ABC-123, #ABC-124`
- Use `Fixes` for bugs, `Closes` for features
- Use `BREAKING CHANGE:` if applicable

### Examples

#### Feature Example
```
feat(orders): add ability to cancel orders

Implement order cancellation feature allowing customers to cancel
orders within 24 hours of placement. Includes:
- Check order status before cancellation
- Update inventory on cancellation
- Send notification email to customer
- Log cancellation reason

Closes #ABC-123
```

#### Bugfix Example
```
fix(auth): resolve token expiration issue

Token was expiring 1 hour early due to timezone bug.
The system was using local timezone instead of UTC for token
expiration calculation.

Fixed by:
- Converting all times to UTC
- Adding unit tests for timezone handling
- Updating configuration documentation

Fixes #ABC-456
```

#### Documentation Example
```
docs: update installation instructions

Added steps for Docker installation and configuration.
Clarified system requirements.

Closes #ABC-789
```

#### Refactoring Example
```
refactor(payments): extract payment validation logic

Move payment validation into separate PaymentValidator class
following Single Responsibility Principle.

Improves testability and reusability of validation logic.
```

## Pull Request Best Practices

### PR Title
Follow the same format as commits:
```
feat(orders): add ability to cancel orders
fix(auth): resolve token expiration issue
```

### PR Size Guidelines

| Size | Status | Action |
|------|--------|--------|
| < 400 lines | ✅ Ideal | Merge with standard review |
| 400-800 lines | ⚠️ Large | Acceptable with extra review |
| > 800 lines | ❌ Too Large | Split into smaller PRs |

### Using the PR Template

When you create a PR, our template will appear automatically. Fill it out completely:

```markdown
## Description
Brief description of what this PR accomplishes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Related Issues
Closes #123

## Changes Made
- Detailed bullet points of what changed
- Explain key decisions
- Note any workarounds

## Testing
- [ ] Unit tests added/updated
- [ ] Integration tests added/updated
- [ ] Manual testing completed
- [ ] All tests passing

## Screenshots (if applicable)
Add screenshots for UI changes

## Checklist
- [ ] Code follows style guidelines
- [ ] Self-review completed
- [ ] Comments added for complex logic
- [ ] Documentation updated
- [ ] No new warnings generated
- [ ] Tests added
- [ ] All tests pass locally
```

### Before Creating a PR

1. **Self-review your code**
   - Does it do what you intended?
   - Are there any obvious bugs or improvements?
   - Is the code readable and well-documented?

2. **Run tests locally**
   ```bash
   dotnet test
   ```

3. **Check for linting issues** (if applicable)

4. **Update documentation**
   - XML comments for new public methods
   - README.md if user-facing features changed
   - CONTRIBUTING.md if process changed

5. **Verify branch is up to date**
   ```bash
   git fetch origin
   git rebase origin/develop
   ```

### Creating the PR

1. Push your branch to GitHub
   ```bash
   git push origin feature/ABC-123-my-feature
   ```

2. Click "Create Pull Request" on GitHub

3. Fill out the PR template completely

4. Tag reviewers (at least 2 for main/develop changes)

5. Add labels (e.g., `bug`, `feature`, `documentation`)

6. Link related issues

## Code Review Process

### Review Timeline

| Priority | Timeline | Guideline |
|----------|----------|-----------|
| Critical | 4 hours | Blocks deployment |
| Normal | 24 hours | Standard feature work |
| Low | 48 hours | Chore/documentation |

### What Reviewers Check

✅ **Functionality** - Code works as intended
✅ **Code Quality** - Follows standards and best practices
✅ **Architecture** - Maintains system design
✅ **Security** - No vulnerabilities introduced
✅ **Performance** - No degradation
✅ **Testing** - Adequate test coverage

See [CODE_REVIEW_GUIDELINES.md](CODE_REVIEW_GUIDELINES.md) for detailed checklist.

### How to Request Changes

As a reviewer:

**Bad:** "This is wrong" or "Change this"

**Good:** 
```
"Consider using dependency injection here instead of 'new'. 
This will make the code more testable and follow SOLID 
principles."
```

### How to Respond to Feedback

1. **Acknowledge** the reviewer's concern
2. **Discuss** if you disagree respectfully
3. **Implement** agreed changes
4. **Re-request** review when ready
5. **Thank** reviewers for their time

## Coding Standards

### C# Style

```csharp
// Use PascalCase for class names and methods
public class OrderService
{
    // Use camelCase for parameters and local variables
    public async Task<OrderResult> ProcessOrderAsync(
        int orderId, 
        CancellationToken cancellationToken = default)
    {
        // Use meaningful names
        var order = await _orderRepository.GetAsync(orderId);
        
        // Keep methods focused and small (< 20 lines)
        // Use async/await for I/O operations
        // Add XML documentation comments
        
        return order;
    }
}
```

### XML Documentation

```csharp
/// <summary>
/// Processes a customer order and handles payment.
/// </summary>
/// <param name="orderId">The unique identifier of the order.</param>
/// <param name="cancellationToken">Token to cancel the operation.</param>
/// <returns>The result of the order processing.</returns>
/// <exception cref="ArgumentException">
/// Thrown when orderId is less than or equal to zero.
/// </exception>
public async Task<OrderResult> ProcessOrderAsync(
    int orderId, 
    CancellationToken cancellationToken = default)
{
    // Implementation
}
```

### SOLID Principles

- **S**ingle Responsibility - One reason to change
- **O**pen/Closed - Open for extension, closed for modification
- **L**iskov Substitution - Derived classes should be substitutable
- **I**nterface Segregation - Clients shouldn't depend on unused interfaces
- **D**ependency Inversion - Depend on abstractions, not concretions

## Testing Requirements

### Unit Tests
```csharp
[Fact]
public async Task ProcessOrderAsync_WithValidOrder_ReturnsSuccess()
{
    // Arrange
    var orderId = 123;
    
    // Act
    var result = await _orderService.ProcessOrderAsync(orderId);
    
    // Assert
    Assert.True(result.IsSuccess);
}
```

### Test Coverage Goals
- Minimum 80% coverage for new code
- 100% coverage for critical business logic
- All edge cases tested
- Error paths covered

## Documentation Requirements

✅ Public APIs must have XML documentation
✅ Complex logic should have explanatory comments
✅ Non-obvious decisions should be documented
✅ README files for each project folder
✅ Changelog entries for releases

## Deployment Process

### Development Flow
```
Feature Branch → Create PR → Code Review → Merge to develop
```

### Release Flow
```
Release Branch (from develop) → Test → Merge to main → Tag Version
```

### Hotfix Flow
```
Hotfix Branch (from main) → Test → Merge to main and develop → Tag
```

## Common Workflows

### Update Your Feature Branch
```bash
# Update from remote
git fetch origin

# Rebase onto latest develop
git rebase origin/develop

# If conflicts exist, resolve them
git add .
git rebase --continue

# Force push (only on your own branch!)
git push origin feature/ABC-123-my-feature --force-with-lease
```

### Keep Local Fork Updated
```bash
# Add upstream remote
git remote add upstream https://github.com/yourorg/git-best-practices.git

# Fetch latest changes
git fetch upstream

# Update main branch
git checkout main
git rebase upstream/main
git push origin main
```

### Cherry-pick a Commit
```bash
# Find commit hash
git log

# Cherry-pick to current branch
git cherry-pick abc123def456
```

## Getting Help

- **Questions about git?** See [git documentation](https://git-scm.com/doc)
- **Questions about GitHub?** See [GitHub help](https://help.github.com)
- **Questions about the project?** Open an issue or contact the team
- **Found a bug?** Create an issue with detailed steps to reproduce

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

Thank you for contributing to Git Best Practices! 🎉
