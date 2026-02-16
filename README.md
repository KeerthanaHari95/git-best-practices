# Git Best Practices - Demo Repository

## Overview

This repository is a comprehensive demonstration of Git and GitHub best practices for a development team. It showcases proper branch naming conventions, commit message formats, pull request workflows, code review standards, and documentation practices using a clean architecture example project.

## Purpose

This project serves as a reference guide and training material for developers learning or reinforcing best practices in:
- Version control with Git
- GitHub workflow management
- Code review processes
- Documentation standards
- Team collaboration

## Key Concepts Demonstrated

### 1. Branch Naming Conventions
```
main/master       → Production-ready code
develop           → Integration branch

feature/ABC-123-user-authentication
bugfix/ABC-456-fix-login-error
hotfix/ABC-789-critical-payment-fix
release/v1.2.0
```

### 2. Commit Message Format
```
<type>(<scope>): <subject>

<body>

<footer>
```

**Types:** `feat`, `fix`, `docs`, `style`, `refactor`, `test`, `chore`

### 3. Pull Request Best Practices
- Ideal size: < 400 lines changed
- Maximum size: < 800 lines changed
- Comprehensive PR template included
- Clear review timeline expectations

### 4. Code Review Standards
- Functionality verification
- Code quality assessment
- Architecture review
- Security checks
- Performance evaluation
- Testing verification

## Project Structure

```
.
├── .github/
│   ├── PULL_REQUEST_TEMPLATE.md
│   └── workflows/
├── src/
│   ├── YourApp.Api/
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   └── Program.cs
│   ├── YourApp.Application/
│   │   ├── Services/
│   │   ├── Interfaces/
│   │   └── DTOs/
│   ├── YourApp.Domain/
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   └── Exceptions/
│   └── YourApp.Infrastructure/
│       ├── Persistence/
│       ├── Repositories/
│       └── Configurations/
├── tests/
│   ├── YourApp.Application.Tests/
│   ├── YourApp.Domain.Tests/
│   └── YourApp.Infrastructure.Tests/
├── README.md
├── CONTRIBUTING.md
├── CODE_REVIEW_GUIDELINES.md
└── .gitignore
```

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022, Rider, or VS Code
- Git 2.35.0 or later

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/yourorg/git-best-practices.git
cd git-best-practices
```

2. **Restore dependencies**
```bash
dotnet restore
```

3. **Build the solution**
```bash
dotnet build
```

4. **Run tests**
```bash
dotnet test
```

## Project Layers

### API Layer (`YourApp.Api`)
- REST endpoints
- Request/response handling
- Middleware configuration
- Dependency injection setup

### Application Layer (`YourApp.Application`)
- Business logic and workflows
- Service interfaces
- Data Transfer Objects (DTOs)
- Validation logic

### Domain Layer (`YourApp.Domain`)
- Core business entities
- Value objects
- Domain exceptions
- Business rules

### Infrastructure Layer (`YourApp.Infrastructure`)
- Database access
- Repository implementations
- External service integrations
- Configuration management

## Best Practices Included

### Documentation
✅ Comprehensive XML documentation for public APIs
✅ README files in each layer
✅ Example code with inline comments
✅ CONTRIBUTING.md with guidelines
✅ CODE_REVIEW_GUIDELINES.md with checklist

### Code Quality
✅ SOLID principles applied
✅ Dependency injection throughout
✅ Clear separation of concerns
✅ Small, focused methods
✅ Meaningful naming conventions

### Git Workflow
✅ Branch protection rules (recommended)
✅ PR template for consistency
✅ Commit message guidelines
✅ Review checklist included
✅ Release procedures documented

## Example Files

The repository includes example implementations demonstrating:

1. **OrderService** - Complex business logic with proper documentation
2. **Order Entity** - Domain model with value objects
3. **OrderRepository** - Data access pattern
4. **OrderController** - API endpoint example

Each example includes:
- XML documentation comments
- Input validation
- Error handling
- Unit test examples
- Following SOLID principles

## Contributing

This is a reference repository for learning Git best practices. For contributions:

1. Read [CONTRIBUTING.md](CONTRIBUTING.md) for complete guidelines
2. Review [CODE_REVIEW_GUIDELINES.md](CODE_REVIEW_GUIDELINES.md)
3. Follow the commit message format exactly
4. Ensure all tests pass locally
5. Create PR from a properly named feature branch

## Workflow Example

### Creating a Feature

```bash
# Start from develop branch
git checkout develop
git pull origin develop

# Create feature branch
git checkout -b feature/ABC-123-user-authentication

# Make changes and commit
git commit -m "feat(auth): add JWT token validation

- Implement JWT token parser
- Add token expiration check
- Validate token signature

Closes #ABC-123"

# Create Pull Request
git push origin feature/ABC-123-user-authentication
# Open PR on GitHub with template
```

### Creating a Bugfix

```bash
git checkout develop
git pull origin develop

git checkout -b bugfix/ABC-456-fix-login-error

# Fix the bug and commit
git commit -m "fix(auth): resolve token expiration issue

Token was expiring 1 hour early due to timezone bug
Fixed by using UTC consistently

Fixes #ABC-456"

git push origin bugfix/ABC-456-fix-login-error
```

### Creating a Hotfix

```bash
git checkout main
git pull origin main

git checkout -b hotfix/ABC-789-critical-payment-fix

# Fix the critical issue
git commit -m "fix(payments): prevent duplicate charge on retry

Added idempotency key check before processing payment
Prevents multiple charges for same order

Closes #ABC-789"

git push origin hotfix/ABC-789-critical-payment-fix
# Create PR to main AND develop
```

## Review Timeline

- **Priority 1 (Critical):** Review within 4 hours
- **Priority 2 (Normal):** Review within 24 hours
- **Priority 3 (Low):** Review within 48 hours

## Resources

- [GitHub Flow](https://guides.github.com/introduction/flow/)
- [Conventional Commits](https://www.conventionalcommits.org/)
- [Keep a CHANGELOG](https://keepachangelog.com/)
- [Semantic Versioning](https://semver.org/)

## License

MIT License - See LICENSE file for details

## Support

For questions about this repository or Git best practices, please open an issue or contact the development team.

---

**Last Updated:** February 2026
**Version:** 1.0.0
**Maintainer:** Development Team
