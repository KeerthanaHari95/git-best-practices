# Code Review Guidelines

This document provides a comprehensive checklist and best practices for conducting effective code reviews.

## Code Review Checklist

### 1. Functionality ✓

- [ ] Code works as intended and fulfills requirements
- [ ] Edge cases are handled properly
- [ ] Error handling is appropriate and complete
- [ ] No obvious bugs or logical errors
- [ ] Return values are handled correctly
- [ ] Null/empty checks are in place where needed
- [ ] Boundary conditions are tested (empty arrays, zero values, etc.)

**Questions to Ask:**
- Does this code do what the PR description says?
- What could go wrong? Has it been handled?
- Are there any edge cases missed?
- How does this behave with invalid inputs?

### 2. Code Quality ✓

- [ ] Follows C# coding standards and conventions
- [ ] Code is readable and understandable
- [ ] Variable and method names are meaningful
- [ ] No magic numbers or magic strings (use constants)
- [ ] Code is DRY (Don't Repeat Yourself)
- [ ] No unnecessary complexity
- [ ] Comments explain "why" not "what"
- [ ] No commented-out code left behind

**Code Quality Indicators:**

**Bad:**
```csharp
// This is confusing
int x = y * 5 + z;
if (a > 10 && b < 20 && c != 0) { /* do something */ }
```

**Good:**
```csharp
// Clear and self-documenting
int discountedPrice = basePrice * DISCOUNT_MULTIPLIER + tax;
if (IsValidPrice(price) && IsInStockRange(quantity) && HasValidItem(item)) { /* do something */ }
```

### 3. SOLID Principles ✓

- [ ] **Single Responsibility** - Each class/method has one reason to change
- [ ] **Open/Closed** - Open for extension, closed for modification
- [ ] **Liskov Substitution** - Derived classes can substitute base classes
- [ ] **Interface Segregation** - Clients don't depend on unused interfaces
- [ ] **Dependency Inversion** - Depends on abstractions, not concretions

**Red Flags:**
- Classes doing too many things
- Methods with too many parameters (> 3-4)
- Classes tightly coupled to concrete implementations
- Large if/switch statements that should be polymorphism

### 4. Architecture ✓

- [ ] Proper separation of concerns maintained
- [ ] Dependencies are injected correctly
- [ ] Follows existing architecture patterns
- [ ] No circular dependencies
- [ ] Layering is respected (UI → Application → Domain → Infrastructure)
- [ ] Data flows logically through the application
- [ ] No business logic in controllers/UI layer

**Architecture Check:**
```
✓ API Layer: Request handling, routing, response formatting
✓ Application Layer: Business logic, DTOs, service interfaces
✓ Domain Layer: Core entities, business rules, value objects
✓ Infrastructure Layer: Database, external services, configurations
```

### 5. Security ✓

- [ ] Input validation is present and comprehensive
- [ ] No sensitive data in logs or exceptions
- [ ] Authentication/authorization checks are proper
- [ ] No SQL injection vulnerabilities
- [ ] No Cross-Site Scripting (XSS) vulnerabilities
- [ ] Secrets are not hardcoded
- [ ] HTTPS/TLS is enforced where needed
- [ ] CORS is configured securely
- [ ] No exposure of internal error details to users

**Security Questions:**
- Is user input validated before processing?
- Could this be exploited by malicious input?
- Are secrets stored securely?
- Is sensitive data protected?
- Are operations authorized?

### 6. Performance ✓

- [ ] No obvious performance issues
- [ ] Async/await is used correctly for I/O operations
- [ ] Database queries are optimized
- [ ] No N+1 query problems
- [ ] Caching is used appropriately
- [ ] No unnecessary loops or nested queries
- [ ] Memory usage is reasonable
- [ ] Large data structures are handled efficiently

**Performance Concerns:**
```csharp
// Bad: N+1 query problem
var orders = db.Orders.ToList();
foreach(var order in orders)
{
    var items = db.OrderItems.Where(x => x.OrderId == order.Id).ToList(); // Repeated queries!
}

// Good: Single query with include
var orders = db.Orders
    .Include(o => o.Items)
    .ToList();
```

### 7. Testing ✓

- [ ] Unit tests cover new functionality
- [ ] Integration tests validate workflows
- [ ] Tests are meaningful and not just for coverage
- [ ] All tests pass locally
- [ ] Edge cases are tested
- [ ] Error conditions are tested
- [ ] No flaky tests (tests that sometimes fail)
- [ ] Test names clearly describe what they test

**Test Coverage Guidelines:**
- **Minimum 80%** for new code
- **100%** for critical business logic
- **All edge cases** should be tested
- **Error paths** must be tested

**Good Test Example:**
```csharp
[Fact]
public async Task ProcessOrderAsync_WithValidOrder_ReturnsSuccess()
{
    // Arrange - Set up test data
    var orderId = 123;
    var mockRepository = new Mock<IOrderRepository>();
    mockRepository.Setup(x => x.GetAsync(orderId))
        .ReturnsAsync(new Order { Id = orderId });
    
    // Act - Execute the method
    var service = new OrderService(mockRepository.Object);
    var result = await service.ProcessOrderAsync(orderId);
    
    // Assert - Verify results
    Assert.True(result.IsSuccess);
    Assert.Equal(orderId, result.OrderId);
}

[Fact]
public async Task ProcessOrderAsync_WithInvalidOrderId_ThrowsException()
{
    // Test error handling
}
```

### 8. Documentation ✓

- [ ] XML comments for public APIs
- [ ] Complex logic has explanatory comments
- [ ] README updated if user-facing changes
- [ ] API documentation is current
- [ ] Non-obvious decisions are documented
- [ ] Breaking changes are clearly marked

**XML Documentation Example:**
```csharp
/// <summary>
/// Processes a customer order, validates inventory, and handles payment.
/// </summary>
/// <param name="orderId">The unique identifier of the order to process.</param>
/// <param name="cancellationToken">Token to cancel the operation.</param>
/// <returns>
/// A <see cref="Task{OrderResult}"/> representing the asynchronous operation,
/// containing the result of the order processing.
/// </returns>
/// <exception cref="ArgumentException">
/// Thrown when <paramref name="orderId"/> is less than or equal to zero.
/// </exception>
/// <remarks>
/// This method performs the following steps:
/// 1. Validates the order exists
/// 2. Checks inventory availability
/// 3. Processes payment
/// 4. Updates inventory
/// </remarks>
public async Task<OrderResult> ProcessOrderAsync(
    int orderId, 
    CancellationToken cancellationToken = default)
{
    // Implementation
}
```

## Review Process

### 1. Initial Review (5-10 minutes)
- Understand what the PR is trying to accomplish
- Check if the approach is reasonable
- Look for obvious issues

### 2. Detailed Review (15-30 minutes)
- Go through code line by line
- Check against the checklist above
- Verify tests are adequate
- Review documentation

### 3. Final Check (5 minutes)
- Does the code do what the PR claims?
- Any last concerns?
- Is this ready to merge?

## Giving Effective Feedback

### ❌ Bad Feedback Examples

```
"This is wrong."
"This code is terrible."
"Why did you do it this way?"
"Change this."
"This doesn't follow best practices."
```

### ✅ Good Feedback Examples

**Be Specific and Kind:**
```
"I noticed this method is doing several things - validation, 
payment processing, and inventory updates. Consider splitting 
it into smaller methods (ValidateOrder, ProcessPayment, 
UpdateInventory). This will make testing easier and follow 
the Single Responsibility Principle."
```

**Point to Exact Code:**
```
"On line 42, we're querying the database in a loop, which 
causes N+1 query problems. Consider using Include() to load 
related data in a single query. See how it's done in 
OrderService.cs line 15."
```

**Explain Your Reasoning:**
```
"This timeout value is hardcoded as 5000ms. In production, 
this might be too short for slow networks. Consider making it 
configurable via appsettings.json so it can be adjusted 
without redeploying."
```

**Suggest Solutions:**
```
"Instead of catching all exceptions here, consider catching 
specific exceptions and handling them differently:

try {
    // code
}
catch (ArgumentException) {
    // Log and return bad request
}
catch (OrderNotFoundException) {
    // Log and return not found
}
catch (Exception) {
    // Log and return internal error
}"
```

**Appreciate Good Work:**
```
"Great use of dependency injection here! This makes the 
class much more testable. I also appreciated the 
comprehensive XML documentation - it made understanding the 
code much easier."
```

**Ask Questions (Socratic Method):**
```
"This looks good, but I'm wondering - have you considered 
what happens if the payment service is down? How would the 
order be handled?"
```

## Feedback Guidelines

### Be Kind
- Assume good intent
- Remember the developer is learning
- Criticism is about code, not the person
- Everyone makes mistakes

### Be Specific
- Point to exact code or line numbers
- Give concrete examples
- Show what good looks like

### Explain Why
- Share your reasoning
- Link to principles or documentation
- Help them understand the value

### Suggest Solutions
- Don't just say something is wrong
- Offer alternatives
- Provide code examples when helpful

### Be Timely
- Respond within the SLA (4-48 hours)
- Don't leave feedback hanging
- Engage in discussion

### Celebrate Success
- Highlight great code
- Thank them for effort
- Acknowledge learning moments

## Common Review Scenarios

### Scenario 1: Junior Developer's First PR

**Approach:**
- Be extra patient and encouraging
- Provide detailed explanations
- Use this as a teaching opportunity
- Praise good decisions
- Point to documentation/examples

**Example:**
```
"Great work on this feature! I have some suggestions that 
will help you grow as a developer:

1. [Suggestion about architecture]
2. [Suggestion about error handling]
3. [Suggestion about tests]

Resources that will help:
- [Link to clean code principles]
- [Link to SOLID principles]
- [Link to similar code in codebase]

Please feel free to ask questions!"
```

### Scenario 2: Senior Developer Pushing Questionable Code

**Approach:**
- Focus on facts and principles
- Ask questions respectfully
- Don't assume they know the answer
- Be collaborative, not confrontational

**Example:**
```
"I have a question about this approach. The current codebase 
uses dependency injection for all services. Can we discuss 
why we're using 'new' here instead? Is there a specific reason, 
or should we follow the established pattern?"
```

### Scenario 3: Performance Issue

**Approach:**
- Show impact with data/analysis
- Suggest specific optimization
- Consider trade-offs
- Test before merging

**Example:**
```
"This looks good functionally, but I'm concerned about 
performance. The current approach loads all 100,000 items 
into memory, which could cause issues.

Consider paginating with Skip/Take:
```csharp
var items = db.Items
    .Skip(pageNumber * pageSize)
    .Take(pageSize)
    .ToList();
```

This way we only load what we need."
```

## Red Flags - When to Block a PR

Stop the merge if you see:

🚫 **Security Issues**
- Hardcoded secrets
- Input validation missing
- SQL injection vulnerability
- Authentication bypass

🚫 **Critical Architecture Problems**
- Breaks existing patterns
- Circular dependencies
- Business logic in UI layer
- Major design flaw

🚫 **Incomplete Work**
- Tests don't pass
- Code doesn't compile
- PR description incomplete
- Critical functionality missing

🚫 **No Tests for Risky Code**
- New database queries untested
- API endpoints untested
- Business logic changes untested
- Critical path covered

## Approval Criteria

Approve a PR when:

✅ All functionality works correctly
✅ Code follows standards
✅ Architecture is sound
✅ Tests are adequate
✅ Documentation is complete
✅ No security concerns
✅ Performance is acceptable
✅ Reviewers agree it's ready

## Using GitHub Copilot for Reviews

You can ask GitHub Copilot for help with reviews:

```
"Suggest improvements for this code"
"Are there any security issues here?"
"Can this be refactored for better performance?"
"Is this following SOLID principles?"
"Are there any test cases missing?"
```

Copilot can help identify issues but should never replace human review.

## Review Standards by Priority

### Priority 1 (Critical) - 4 Hour SLA
- Database migration changes
- Security-related changes
- Payment/financial changes
- Requires immediate merge

**Review Depth:** Full review, multiple reviewers

### Priority 2 (Normal) - 24 Hour SLA
- Standard feature development
- Bug fixes
- Most PRs fall here

**Review Depth:** Standard review, 1-2 reviewers

### Priority 3 (Low) - 48 Hour SLA
- Documentation updates
- Chore/maintenance
- Non-blocking changes

**Review Depth:** Lighter review, can be single reviewer

## Continuous Improvement

### For Reviewers:
- Track common issues and share with team
- Document patterns you see
- Suggest process improvements
- Learn from each other

### For PR Authors:
- Thank reviewers for their time
- Ask questions if feedback is unclear
- Share what you learned
- Improve based on feedback

### For Team:
- Regular retrospectives on code quality
- Share knowledge about domain/patterns
- Celebrate good reviews and code
- Continuously refine guidelines

---

**Remember:** Code review is about making code better AND helping each other grow as developers. Be patient, be kind, and focus on the code, not the person.

**Questions?** Ask the team lead or refer to this guide.
