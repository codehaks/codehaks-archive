# Cursor Complete Guide

A comprehensive guide to Cursor - the AI-powered code editor that enhances your development workflow with intelligent assistance.

---

## Table of Contents

1. [What is Cursor?](#what-is-cursor)
2. [Cursor Modes](#cursor-modes)
3. [Cursor Rules](#cursor-rules)
4. [AI Models](#ai-models)
5. [Tips & Tricks](#tips--tricks)
6. [Advanced Topics](#advanced-topics)
7. [Best Practices](#best-practices)
8. [Troubleshooting](#troubleshooting)

---

## What is Cursor?

Cursor is an AI-powered code editor built on VS Code, designed to enhance developer productivity through intelligent AI assistance. It combines the familiar VS Code experience with advanced AI capabilities.

### Key Features

```mermaid
graph TB
    A[Cursor Modes] --> B[Ask Mode]
    A --> C[Plan Mode]
    A --> D[Agent Mode]
    
    B --> B1[Questions & Understanding]
    B --> B2[Code explanations]
    
    C --> C1[Architecture planning]
    C --> C2[Strategic design]
    
    D --> D1[Code implementation]
    D --> D2[Multi-file changes]
    
    E[Features] --> F[Context Management]
    E --> G[AI Models]
    E --> H[Auto-completion]
    
    F --> F1[File mentions with @]
    G --> G1[GPT-4o, Claude Sonnet]
    H --> H1[Real-time suggestions]
```

### Core Capabilities

- **Three Modes**: Ask (questions), Plan (strategy), Agent (implementation)
- **AI-Powered Editing**: Edit C# code using natural language instructions
- **Intelligent Understanding**: Get contextual answers about your .NET codebase
- **Context-Aware**: Automatically understands your solution structure and dependencies
- **Multi-Model Support**: Choose between GPT-4o, Claude Sonnet, and more
- **VS Code Compatible**: Supports all VS Code extensions (C# DevKit, ReSharper, etc.)

---

## Cursor Modes

Cursor provides three main modes of interaction to suit different workflows.

### 1. Ask Mode

Quick questions and focused assistance without making changes.

**When to Use:**
- Asking questions about your codebase
- Understanding how code works
- Getting explanations and clarifications
- Learning about patterns and best practices
- Debugging issues (diagnosis only)
- Code reviews and suggestions

**Features:**
```
- Context-aware conversations
- File attachments via @ mentions
- Multi-turn dialogue
- Code explanations with citations
- Documentation and image support
- No code modifications
```

**Example Usage (C#/.NET):**
```
❌ Bad: "fix this"
✅ Good: "I'm getting a NullReferenceException in @UserService.cs at line 45. 
         Can you explain what might be causing this?"

❌ Bad: "help"
✅ Good: "How does the dependency injection work in @Startup.cs? 
         Explain the service lifetime differences."
```

**Best Practices:**
- Use Ask mode for exploration and understanding
- Attach relevant files with @
- Ask specific questions
- Use when you want to learn before making changes

### 2. Plan Mode

Strategic planning for complex features and multi-file changes.

**When to Use:**
- Planning new features across multiple files
- Architectural decisions and design
- Breaking down complex tasks into steps
- Analyzing refactoring approaches
- Migration strategies
- System design discussions

**Features:**
```
- Multi-file awareness
- Step-by-step planning
- Architectural analysis
- Dependency mapping
- Risk assessment
- Implementation roadmap
```

**Example Usage (C#/.NET):**
```csharp
✅ "I need to add authentication to my ASP.NET Core API.
    Files involved: @Startup.cs @appsettings.json
    Requirements:
    - JWT token authentication
    - Role-based authorization
    - Token refresh mechanism
    - Integration with existing User entity
    
    Please create a detailed implementation plan."

✅ "Plan a migration from Entity Framework to Dapper for @ProductRepository.cs
    while maintaining the same interface. Consider:
    - Performance implications
    - Testing strategy
    - Rollback plan"
```

**Best Practices:**
- Use Plan mode before starting complex work
- Provide clear requirements and constraints
- Review the plan thoroughly before execution
- Reference all relevant files
- Consider breaking large plans into phases

### 3. Agent Mode

Autonomous implementation that executes changes across your codebase.

**When to Use:**
- Implementing planned features
- Making code changes and modifications
- Refactoring existing code
- Creating new files and components
- Fixing bugs with code changes
- Applying patterns across multiple files

**Features:**
```
- Direct code modifications
- Multi-file operations
- Automatic file creation
- Batch operations
- Real-time change preview
- Undo/rollback support
```

**Example Usage (C#/.NET):**
```csharp
✅ "Implement the authentication plan we discussed.
    Start with JWT configuration in @Startup.cs"

✅ "Refactor @ProductService.cs to use async/await pattern
    throughout and add proper error handling"

✅ "Create a new repository pattern implementation for User entity:
    - Interface: IUserRepository
    - Implementation: UserRepository
    - Include: CRUD operations
    - Add: Unit of Work pattern
    - Follow: @ProductRepository.cs as reference"
```

**Pro Tips:**
- Let Agent mode make changes after you've planned
- Review changes before accepting
- Use version control (commit before major changes)
- Be specific about what to implement
- Reference examples when applicable

### Tab Autocomplete

AI-powered code completion as you type.

**Configuration:**
```json
{
  "cursor.ai.suggestions": true,
  "cursor.ai.suggestionsDelay": 200,
  "cursor.ai.partialAccept": true
}
```

**Usage:**
- `TAB` - Accept suggestion
- `ESC` - Reject suggestion

---

## Cursor Rules

Cursor Rules allow you to customize AI behavior for your project. Rules are defined in `.cursorrules` files.

### Creating Cursor Rules

Create a `.cursorrules` file in your project root:

```bash
touch .cursorrules
```

### Rule Structure

```plaintext
# Project: MyApp
# Language: C# / ASP.NET Core

## Code Style
- Use C# 12 features and nullable reference types
- Follow Microsoft coding conventions
- Use async/await for I/O operations
- Enable all recommended analyzers

## Naming Conventions
- Classes: PascalCase (e.g., UserService)
- Methods: PascalCase (e.g., GetUserData)
- Private fields: _camelCase (e.g., _userRepository)
- Interfaces: IPascalCase (e.g., IUserRepository)
- Constants: PascalCase (e.g., MaxRetryCount)

## Architecture
- Follow Clean Architecture principles
- Use Repository pattern for data access
- Implement dependency injection
- Separate concerns: Controllers, Services, Repositories
- Keep classes under 300 lines

## Testing
- Write unit tests for all services
- Use xUnit for testing framework
- Use Moq for mocking
- Aim for 80%+ code coverage
- Follow AAA pattern (Arrange, Act, Assert)

## Documentation
- Add XML documentation comments to public APIs
- Include usage examples in comments
- Document complex algorithms and business logic
- Keep README and API documentation up to date

## AI Instructions
- Always use nullable reference types
- Implement proper exception handling
- Use ILogger for logging
- Follow SOLID principles
- Use Entity Framework Core for data access
- Apply validation using FluentValidation
```

### Rule Categories

#### 1. Code Style Rules

```plaintext
## Code Style
- Indentation: 2 spaces
- Max line length: 100 characters
- Semicolons: required
- Quotes: single quotes for strings
- Trailing commas: in multiline
```

#### 2. Framework-Specific Rules

```plaintext
## ASP.NET Core Web API
- Use minimal APIs for simple endpoints
- Use controllers for complex scenarios
- Implement proper HTTP status codes
- Use ActionResult<T> for controller actions
- Apply model validation attributes
- Use API versioning

## Entity Framework Core
- Use async methods for database operations
- Implement proper DbContext lifecycle
- Use migrations for schema changes
- Apply eager/explicit loading appropriately
- Implement repository pattern
- Use value converters for complex types

## Blazor
- Use component lifecycle methods properly
- Implement proper state management
- Use cascading parameters appropriately
- Apply proper event handling
- Minimize JavaScript interop
- Use SignalR for real-time features
```

#### 3. Security Rules

```plaintext
## Security
- Never commit secrets or API keys
- Sanitize user input
- Use prepared statements for SQL
- Implement rate limiting
- Validate all external data
- Use HTTPS for all API calls
```

#### 4. Performance Rules

```plaintext
## Performance
- Lazy load components and routes
- Optimize images and assets
- Minimize bundle size
- Use code splitting
- Implement caching strategies
- Monitor Core Web Vitals
```

### Rule Scope

Rules can be defined at multiple levels:

```mermaid
graph TD
    A[Global Rules] --> B[Project Rules]
    B --> C[Directory Rules]
    C --> D[File-Specific Rules]
    
    A --> A1[Global cursorrules]
    B --> B1[Project cursorrules]
    C --> C1[Directory cursorrules]
    D --> D1[Context in chat]
```

### Example: Multi-Project .NET Solution

```plaintext
# Root .cursorrules (Solution level)
- Follow conventional commits
- Write clear commit messages
- Update CHANGELOG.md
- Run all tests before commits
- Use semantic versioning

# MyApp.API/.cursorrules
- ASP.NET Core Web API
- Use minimal APIs for simple endpoints
- Implement proper error handling middleware
- Use FluentValidation for input validation
- Apply proper logging with ILogger
- Follow RESTful conventions

# MyApp.Core/.cursorrules
- Class library with business logic
- No external dependencies
- Pure C# with interfaces
- Follow SOLID principles
- Use Result pattern for error handling

# MyApp.Infrastructure/.cursorrules
- Entity Framework Core for data access
- Repository pattern implementation
- Use async methods throughout
- Implement proper connection management
- Apply database migrations
```

---

## AI Models

Cursor supports multiple AI models for different use cases.

### Available Models

| Model | Speed | Intelligence | Use Case | Cost |
|-------|-------|--------------|----------|------|
| **GPT-4o** | Fast | High | General coding | Medium |
| **GPT-4** | Medium | Very High | Complex tasks | High |
| **Claude 3.5 Sonnet** | Fast | Very High | Code understanding | Medium |
| **Claude 3.5 Opus** | Slow | Highest | Advanced reasoning | Highest |
| **GPT-3.5 Turbo** | Very Fast | Medium | Simple tasks | Low |

### Model Selection Strategy

```mermaid
graph TD
    A{Task Type?} --> B[Simple/Quick]
    A --> C[Standard Coding]
    A --> D[Complex/Novel]
    
    B --> B1[GPT-3.5 Turbo]
    C --> C1[GPT-4o or Claude Sonnet]
    D --> D1[Claude Opus or GPT-4]
    
    B1 --> B2[Fast, cost-effective]
    C1 --> C2[Balanced performance]
    D1 --> D2[Best quality]
```

### When to Use Each Model

#### GPT-4o (Recommended Default)
```
✅ Best for:
- General code editing
- Standard implementations
- Documentation
- Refactoring
- Bug fixes

⚠️ Limitations:
- Newer model, still learning
- May struggle with very complex logic
```

#### Claude 3.5 Sonnet (Best for Understanding)
```
✅ Best for:
- Understanding large codebases
- Code reviews
- Explaining complex code
- Architectural discussions
- Multi-file reasoning

⚠️ Limitations:
- Can be verbose
- May overcomplicate simple tasks
```

#### Claude 3.5 Opus (Premium)
```
✅ Best for:
- Novel algorithms
- Complex system design
- Performance optimization
- Advanced debugging
- Research-level problems

⚠️ Limitations:
- Slower response time
- Higher cost
- Overkill for simple tasks
```

#### GPT-3.5 Turbo (Fast & Cheap)
```
✅ Best for:
- Simple completions
- Basic questions
- Quick formatting
- Simple refactoring
- Draft generation

⚠️ Limitations:
- Limited context understanding
- May miss nuances
- Not suitable for complex tasks
```

### Changing Models

**In Chat:**
1. Click model selector at bottom
2. Choose from available models
3. Model persists for session

**In Settings:**
```json
{
  "cursor.ai.model": "gpt-4o",
  "cursor.ai.fallbackModel": "gpt-3.5-turbo",
  "cursor.ai.useModelForCompletion": "gpt-4o"
}
```

---

## Tips & Tricks

### Context Management

#### 1. Use @ Mentions Effectively

```plaintext
@file - Include specific file
@folder - Include entire directory
@code - Reference code symbols
@docs - Include documentation
@web - Search web (with web search enabled)
@git - Reference git history/diffs
```

**Examples (C#/.NET):**
```
✅ "Review @UserService.cs and suggest improvements"
✅ "How does authentication work in @Auth folder?"
✅ "Implement login endpoint following pattern in @AuthController.cs"
```

#### 2. Selective Context Loading

```plaintext
❌ Bad: "Fix all bugs in @src"
✅ Good: "Fix NullReferenceException in @UserService.cs line 45"

❌ Bad: Attach entire solution
✅ Good: Attach only relevant files and interfaces
```

#### 3. Context Pruning

```plaintext
# Too much context slows down responses
# Keep conversations focused

🔄 Start new chat for new topics
🎯 Reference only necessary files
📦 Use .cursorignore to exclude files
```

### Effective Prompting

#### Be Specific

```plaintext
❌ "Make this better"
✅ "Refactor this method to reduce cyclomatic complexity 
    and add proper exception handling with try-catch blocks"

❌ "Add tests"
✅ "Add xUnit tests for the CalculateTotalAsync method,
    covering positive decimal values, zero, null inputs, and edge cases"
```

#### Provide Context (C#/.NET)

```plaintext
✅ "I'm building an ASP.NET Core e-commerce API using Entity Framework Core
    and Clean Architecture. I need a shopping cart service that..."

✅ "This method processes user payments in @PaymentService.cs. It should:
    1. Validate payment method using FluentValidation
    2. Check user balance from database
    3. Process transaction with external payment gateway
    4. Update database using Entity Framework Core
    5. Send confirmation email using IEmailService"
```

#### Iterate and Refine

```plaintext
Step 1: "Create a basic user authentication system"
Step 2: "Add email verification to the auth system"
Step 3: "Implement password reset functionality"
Step 4: "Add rate limiting to prevent brute force attacks"
```

### Performance Optimization

#### 1. Configure .cursorignore

```plaintext
# .cursorignore for .NET projects
bin/
obj/
.vs/
.vscode/
*.user
*.suo
packages/
.git/
*.log
TestResults/
.editorconfig
*.DotSettings
```

#### 2. Limit Context Window

```json
{
  "cursor.ai.maxTokens": 8000,
  "cursor.ai.includeOpenTabs": false,
  "cursor.ai.autoIndexing": "smart"
}
```

#### 3. Use Caching

```json
{
  "cursor.ai.cacheResponses": true,
  "cursor.ai.cacheDuration": 3600
}
```

### Workflow Optimization

#### 1. Test-Driven Development (C#/.NET)

```plaintext
1. Write test: "Create xUnit test for UserService.AuthenticateAsync() 
   using Moq for IUserRepository"
2. Generate implementation: "Implement AuthenticateAsync to pass these tests"
3. Refactor: "Refactor AuthenticateAsync to reduce cyclomatic complexity"
4. Review: "Review this implementation for security vulnerabilities"
```

#### 2. Incremental Development (C#/.NET)

```plaintext
❌ Bad: "Build a complete e-commerce platform"
✅ Good:
  1. "Create Product entity with EF Core configuration"
  2. "Implement IProductRepository interface and repository"
  3. "Create ProductService with business logic"
  4. "Add ProductController with CRUD endpoints"
  5. "Implement input validation using FluentValidation"
  6. "Add unit tests for ProductService"
```

#### 3. Code Review Workflow

```plaintext
# Before committing
1. "@currentFile review this code for issues"
2. "Check for potential bugs and edge cases"
3. "Suggest performance improvements"
4. "Verify error handling is comprehensive"
```

---

## Advanced Topics

### 1. .NET-Specific Best Practices

**Leveraging Cursor for C# Development:**

```plaintext
# Effective Context for .NET Projects
✅ Reference solution structure: @MySolution.sln
✅ Include project file: @MyApp.csproj
✅ Reference startup: @Program.cs @Startup.cs
✅ Include configuration: @appsettings.json
✅ Reference models and DTOs: @Models folder

# Common .NET Patterns with Cursor
1. Repository Pattern
   "Implement repository pattern for @User.cs entity:
   - Create IUserRepository interface
   - Implement UserRepository with EF Core
   - Add async CRUD methods
   - Include specification pattern
   - Follow @ProductRepository.cs example"

2. Service Layer
   "Create service layer for User management:
   - IUserService interface
   - UserService implementation
   - Dependency injection registration
   - Async operations
   - Error handling with Result pattern
   - Logging with ILogger<UserService>"

3. API Controllers
   "Create RESTful controller for User:
   - UserController with base ApiController
   - CRUD endpoints (GET, POST, PUT, DELETE)
   - Async action methods
   - DTOs for request/response
   - FluentValidation integration
   - Proper status codes and responses
   - API versioning support"

4. Clean Architecture
   "Set up Clean Architecture solution:
   - Domain layer (entities, interfaces, value objects)
   - Application layer (DTOs, interfaces, use cases)
   - Infrastructure layer (repositories, EF DbContext)
   - Presentation layer (API controllers, middleware)
   - Follow dependency rules"

# .NET-Specific Prompts
✅ "Add nullable reference type annotations to @UserService.cs"
✅ "Refactor to use pattern matching and switch expressions"
✅ "Convert synchronous methods to async/await pattern"
✅ "Add ILogger dependency and structured logging"
✅ "Implement health checks for @Startup.cs"
✅ "Add Swagger documentation with XML comments"
✅ "Create extension methods for service registration"
✅ "Implement middleware for exception handling"
```

**Entity Framework Core Optimization:**

```plaintext
# Performance Queries
"Optimize this EF Core query in @UserRepository.cs:
- Add AsNoTracking() for read-only
- Use projection with Select()
- Implement Include() properly
- Avoid N+1 queries
- Add pagination
- Consider compiled queries"

# Migration Management
"Create EF Core migration for User entity changes:
- Generate migration with descriptive name
- Review migration Up/Down methods
- Add data seeding if needed
- Test migration on dev database"

# DbContext Configuration
"Configure DbContext for @MyDbContext.cs:
- Connection string from configuration
- Entity configurations in OnModelCreating
- Global query filters
- Connection pooling
- Retry policy for transient failures"
```

**ASP.NET Core Middleware:**

```plaintext
"Create custom middleware for request logging:
- Implement IMiddleware interface
- Log request/response details
- Measure execution time
- Handle exceptions gracefully
- Register in pipeline with UseMiddleware"

"Add authentication middleware:
- JWT bearer authentication
- Configure in Startup.cs
- Add [Authorize] attributes
- Implement policy-based authorization
- Add custom claims"
```

**Dependency Injection:**

```plaintext
"Configure dependency injection in @Program.cs:
- Register services with appropriate lifetime:
  * Singleton for stateless services
  * Scoped for per-request services (DbContext)
  * Transient for lightweight services
- Use extension methods for organization
- Register generic repositories
- Configure options pattern"
```

### 2. Custom Commands (.NET-Focused)

Create reusable AI commands for common .NET development tasks.

**Settings:**
```json
{
  "cursor.ai.commands": [
    {
      "name": "Add xUnit Tests",
      "prompt": "Generate comprehensive xUnit tests for this C# code including:\n- Arrange-Act-Assert pattern\n- Happy path scenarios\n- Edge cases and boundary values\n- Exception scenarios\n- Moq for mocking dependencies\n- FluentAssertions for readable assertions\n- [Theory] with [InlineData] for parameterized tests"
    },
    {
      "name": ".NET Security Review",
      "prompt": "Review this C# code for security vulnerabilities:\n- SQL injection (Entity Framework misuse)\n- Authentication/Authorization issues\n- Input validation gaps\n- Sensitive data exposure\n- Insecure deserialization\n- Missing security headers\n- Proper use of SecureString\n- CORS configuration issues"
    },
    {
      "name": ".NET Performance Audit",
      "prompt": "Analyze this C# code for performance issues:\n- Async/await misuse (blocking calls)\n- N+1 EF Core queries\n- Missing AsNoTracking()\n- Boxing/unboxing operations\n- String concatenation in loops\n- Unnecessary allocations\n- Missing caching opportunities\n- Database query optimization\n- Memory leaks (event handlers)"
    },
    {
      "name": "Add XML Documentation",
      "prompt": "Add comprehensive XML documentation to this C# code:\n- <summary> for all public members\n- <param> for all parameters\n- <returns> describing return values\n- <exception> for thrown exceptions\n- <remarks> for implementation details\n- <example> showing usage\n- Include null handling documentation"
    },
    {
      "name": "Apply SOLID Principles",
      "prompt": "Refactor this C# code to follow SOLID principles:\n- Single Responsibility: Each class has one reason to change\n- Open/Closed: Open for extension, closed for modification\n- Liskov Substitution: Subtypes must be substitutable\n- Interface Segregation: No fat interfaces\n- Dependency Inversion: Depend on abstractions\nProvide before/after comparison"
    }
  ]
}
```

### 2. Multi-File Refactoring (C#/.NET)

**Strategy:**
```plaintext
1. Plan the refactoring
   "I want to refactor @Services folder to implement CQRS pattern with MediatR.
    Current structure uses direct service calls. Analyze @UserService.cs,
    @ProductService.cs and propose a detailed migration plan."

2. Review the plan
   Check if approach makes sense for your architecture

3. Execute incrementally
   "Let's start with @UserService.cs:
   - Create commands (CreateUserCommand, UpdateUserCommand)
   - Create queries (GetUserQuery, GetUsersQuery)
   - Create handlers (CreateUserCommandHandler, etc.)
   - Update controller to use MediatR"

4. Test after each change
   "Generate xUnit tests for the new handlers and verify functionality"

5. Continue systematically
   Move to next service only after all tests pass
```

### 3. Codebase Documentation (C#/.NET)

**Automated Documentation:**
```plaintext
# Generate README
"Create a comprehensive README for @MyApp.API including:
- Project overview
- Prerequisites (.NET 8 SDK, SQL Server)
- Setup instructions
- Configuration (appsettings.json)
- Running migrations
- API documentation link (Swagger)
- Authentication flow (JWT)"

# Generate XML documentation
"Add XML documentation comments to all public methods in @IUserService.cs:
- <summary> with clear description
- <param> for each parameter
- <returns> describing return value
- <exception> for thrown exceptions
- <example> showing usage"

# Generate API documentation
"Document all endpoints in @ProductController.cs with:
- [Summary] and [Description] attributes
- Parameter descriptions
- Response types (ProducesResponseType)
- Status codes (200, 400, 404, 500)
- Example request/response bodies"
```

### 4. Migration Tasks (C#/.NET)

**Pattern for Complex Migrations:**
```plaintext
Phase 1: Analysis
"Analyze @Repositories folder and identify all direct DbContext usage"

Phase 2: Planning
"Create a migration plan to implement Unit of Work pattern 
 while maintaining existing interfaces"

Phase 3: Execution
"Migrate @UserRepository.cs to use IUnitOfWork pattern"

Phase 4: Testing
"Generate unit tests to verify repository behavior is unchanged"

Phase 5: Verification
"Review changes and verify all database operations work correctly"
```

### 5. AI-Assisted Debugging (C#/.NET)

**Systematic Debugging Approach:**
```plaintext
1. Describe the issue
   "I'm getting System.NullReferenceException when calling GetUserAsync(). 
    Stack trace:
    at UserService.GetUserAsync(Int32 userId) in UserService.cs:line 45
    at UserController.GetUser(Int32 id) in UserController.cs:line 23"

2. Share relevant context
   @UserService.cs @UserRepository.cs @IUserRepository.cs

3. Request analysis
   "What could be causing this NullReferenceException? 
    Check for:
    - Null repository injection
    - Null database results
    - Missing null checks
    - Async/await issues"

4. Implement fix
   "Apply the suggested fix with proper null checks and guard clauses"

5. Add preventive measures
   "Add:
   - Nullable reference type annotations
   - ArgumentNullException guards
   - Result pattern to avoid nulls
   - Unit tests for null scenarios"
```

### 6. Architecture Design (C#/.NET)

**Collaborative Architecture Planning:**
```plaintext
# System Design
"I need to design a real-time notification system for ASP.NET Core. Requirements:
- 10,000 concurrent users
- SignalR for real-time communication
- Message persistence with Entity Framework Core
- Notification hub with connection management
- Background processing with IHostedService

Suggest an architecture using Clean Architecture principles."

# Microservices Design
"Design a microservices architecture for an e-commerce platform:
- Product Service (ASP.NET Core API)
- Order Service (ASP.NET Core API)
- Payment Service (ASP.NET Core API)
- API Gateway (Ocelot)
- Event-driven communication (RabbitMQ or Azure Service Bus)
- Shared authentication (IdentityServer4 or Azure AD B2C)"
```

### 7. Performance Profiling (C#/.NET)

```plaintext
# Identify Bottlenecks
"Profile @DataProcessor.cs and identify performance bottlenecks.
Look for:
- N+1 query problems in Entity Framework
- Synchronous I/O operations (missing async/await)
- Inefficient LINQ queries
- Unnecessary database round trips
- Memory allocations and boxing"

# Optimize
"Optimize the identified bottlenecks:
- Add AsNoTracking() for read-only queries
- Use compiled queries for frequent operations
- Implement projection with Select()
- Add proper indexes to database"

# Benchmark
"Create BenchmarkDotNet tests to measure improvements"
```

### 8. Advanced Context Patterns (C#/.NET)

#### Pattern 1: Layered Context
```plaintext
# Layer 1: High-level context
"I'm working on a Clean Architecture ASP.NET Core solution"

# Layer 2: Layer context
"Focusing on the Application layer service in @Services folder"

# Layer 3: Specific implementation
"Implementing JWT token refresh in @TokenService.cs using ITokenProvider"
```

#### Pattern 2: Cross-Reference Pattern
```plaintext
"Implement ProductRepository in @ProductRepository.cs following the same pattern
as UserRepository in @UserRepository.cs, including:
- IRepository<T> interface implementation
- Async methods
- Specification pattern
- Unit of Work integration"
```

#### Pattern 3: Constraint-Based Pattern
```plaintext
"Refactor @LegacyOrderService.cs with these constraints:
- Must maintain backward compatibility with existing controllers
- Cannot change IOrderService interface
- Must pass all existing xUnit tests in @OrderServiceTests.cs
- Should improve query performance by at least 30%
- Must not break existing API contracts"
```

---

## Best Practices

### 1. Start Conversations Correctly

```plaintext
✅ Good Opening Messages:
- "I'm working on [feature] in [context]. I need help with [specific task]"
- "Review @file and suggest improvements for [specific aspect]"
- "Explain how [feature] works in @folder"

❌ Poor Opening Messages:
- "Help"
- "Fix this"
- "What's wrong?"
```

### 2. Maintain Clean Conversations

```plaintext
🔄 Start new chat when:
- Switching to unrelated topic
- Chat becomes too long (>20 messages)
- Context becomes cluttered
- Starting a new feature

🔗 Continue chat when:
- Iterating on same feature
- Related questions
- Building on previous context
```

### 3. Version Control Integration

```plaintext
# Before major AI-assisted changes
git checkout -b feature/ai-assisted-refactor
git add .
git commit -m "Checkpoint before refactor"

# After AI changes
git diff  # Review all changes
git add -p  # Stage selectively
git commit -m "Descriptive commit message"

# If something breaks
git checkout -- .  # Rollback
```

### 4. Code Review with AI

```plaintext
# Self-review checklist
1. "Does this code handle all edge cases?"
2. "Are there any security vulnerabilities?"
3. "Is error handling comprehensive?"
4. "Are there performance issues?"
5. "Is the code well-documented?"
6. "Does it follow project conventions?"
```

### 5. Testing Strategy (C#/.NET)

```plaintext
# Test coverage with AI
1. "Generate xUnit unit tests for @UserService.cs using Moq for dependencies"
2. "Add integration tests for @UserController.cs using WebApplicationFactory"
3. "Create E2E test scenarios for authentication flow using xUnit"
4. "Generate test data using Bogus library for realistic fixtures"
5. "Add edge case tests covering null inputs, empty collections, and boundary values"
6. "Create parameterized tests using [Theory] and [InlineData] attributes"
```

### 6. Documentation Workflow (C#/.NET)

```plaintext
# Progressive documentation
1. Code → "Add inline comments explaining complex business logic and algorithms"
2. Method → "Generate XML documentation (<summary>, <param>, <returns>) for public methods"
3. Class → "Add class-level XML documentation with usage examples"
4. Project → "Update README.md with new features, setup instructions, and dependencies"
5. API → "Configure Swagger/OpenAPI with detailed descriptions and examples"
6. Architecture → "Document architecture decisions in ADR (Architecture Decision Records)"
```

### 7. Security Considerations

```plaintext
⚠️ Never share:
- Production API keys
- Passwords or secrets
- Personal user data
- Proprietary algorithms
- Sensitive business logic

✅ Safe to share:
- Code structure
- Implementation patterns
- Test data (anonymized)
- Public APIs
- Open-source code
```

### 8. Cost Management

```plaintext
# Reduce costs
- Use GPT-3.5 for simple tasks
- Keep context minimal
- Use .cursorignore aggressively
- Cache responses when possible
- Start fresh chats regularly

# When to spend more
- Complex algorithms
- Critical bugs
- Architecture decisions
- Security reviews
- Performance optimization
```

---

## Troubleshooting

### Common Issues

#### 1. Slow Responses

**Causes:**
- Too much context loaded
- Large files included
- Many open tabs
- No .cursorignore

**Solutions:**
```plaintext
✅ Create/update .cursorignore
✅ Close unnecessary tabs
✅ Reference specific files only
✅ Start fresh conversation
✅ Reduce context window in settings
```

#### 2. Irrelevant Responses

**Causes:**
- Unclear prompts
- Missing context
- Wrong model selected
- Conversation too long

**Solutions:**
```plaintext
✅ Be more specific in prompts
✅ Include relevant files with @
✅ Switch to more capable model
✅ Start new focused conversation
✅ Provide examples of desired output
```

#### 3. Code Not Following Project Standards

**Causes:**
- No .cursorrules file
- Rules not specific enough
- AI not seeing rules

**Solutions:**
```plaintext
✅ Create detailed .cursorrules
✅ Include style guide references
✅ Provide examples in rules
✅ Remind AI of rules in prompt
✅ Use linter configuration
```

#### 4. Context Not Found

**Causes:**
- File path incorrect
- File in .cursorignore
- Indexing not complete

**Solutions:**
```plaintext
✅ Verify file path is correct
✅ Check .cursorignore
✅ Wait for indexing to complete
✅ Use absolute path if needed
✅ Manually paste code if urgent
```

#### 5. Suggestions Not Appearing

**Causes:**
- Autocomplete disabled
- Model not selected
- Network issues
- Rate limiting

**Solutions:**
```plaintext
✅ Check settings: cursor.ai.suggestions
✅ Select a model in settings
✅ Check internet connection
✅ Wait a moment and retry
✅ Restart Cursor
```

### Error Messages

#### "Context limit exceeded"
```plaintext
Solution:
- Remove some @ mentions
- Use more specific file references
- Start new conversation
- Increase limit in settings (if available)
```

#### "Rate limit reached"
```plaintext
Solution:
- Wait for cooldown period
- Switch to lower-tier model
- Reduce request frequency
- Check subscription status
```

#### "Model unavailable"
```plaintext
Solution:
- Switch to fallback model
- Check server status
- Wait and retry
- Contact support if persistent
```

### Performance Tips

```plaintext
# If Cursor feels slow:
1. Restart Cursor
2. Clear chat history
3. Update .cursorignore
4. Close unused chat tabs
5. Disable extensions temporarily
6. Check system resources
7. Update Cursor to latest version
```

---

## Quick Reference

### Essential Commands (.NET Projects)

```bash
# Project Setup
create .cursorrules              # Define project rules (coding standards, architecture)
create .cursorignore            # Exclude files (bin/, obj/, .vs/)

# Context Management
@file                           # Reference specific file (e.g., @UserService.cs)
@folder                         # Reference folder (e.g., @Controllers)
@code                           # Reference code symbol (e.g., @IUserService)

# .NET Specific Context
@solution                       # Reference entire solution structure
@project                        # Reference specific project in solution
@namespace                      # Reference specific namespace
```

### Decision Trees

#### When to Use Which Mode?
```mermaid
graph TD
    A{What do you need?} --> B[Understanding/Questions]
    A --> C[Planning/Strategy]
    A --> D[Implementation/Changes]
    
    B --> B1[Ask Mode<br/>Questions & Learning]
    C --> C1[Plan Mode<br/>Architecture & Design]
    D --> D1[Agent Mode<br/>Code Changes]
```

#### Which Model to Choose?
```mermaid
graph TD
    A{Task Complexity?} --> B[Simple]
    A --> C[Medium]
    A --> D[Complex]
    
    B --> B1[GPT-3.5 Turbo]
    C --> C1[GPT-4o]
    D --> D1[Claude Sonnet/Opus]
    
    B1 --> B2[Fast & Cheap]
    C1 --> C2[Balanced]
    D1 --> D2[Best Quality]
```

---

## Resources

### Official Documentation
- [Cursor Documentation](https://cursor.sh/docs)
- [VS Code Documentation](https://code.visualstudio.com/docs)
- [Model Documentation](https://cursor.sh/models)

### Community
- [Cursor Discord](https://discord.gg/cursor)
- [Cursor Forum](https://forum.cursor.sh)
- [GitHub Discussions](https://github.com/getcursor/cursor/discussions)

### Learning Resources
- Cursor YouTube Channel
- Community tutorials
- Best practices blog
- Example .cursorrules repository

---

## Conclusion

Cursor is a powerful AI-assisted development tool that can significantly enhance your .NET development productivity when used effectively. Key takeaways:

1. **Choose the right mode** for your task (Ask, Plan, Agent)
   - Ask: Understanding and learning
   - Plan: Architecture and strategy
   - Agent: Implementation and changes

2. **Define clear rules** in .cursorrules for consistent C# coding standards

3. **Select appropriate models** based on task complexity
   - GPT-3.5: Quick, simple tasks
   - GPT-4o: Balanced general coding
   - Claude Sonnet/Opus: Complex architecture

4. **Manage context carefully** using @ mentions and .cursorignore

5. **Focus on .NET best practices**:
   - Async/await patterns
   - Dependency injection
   - Repository pattern
   - Clean Architecture
   - SOLID principles

6. **Review AI suggestions** critically before accepting

7. **Use version control** to track and rollback changes

8. **Test thoroughly** with xUnit and proper mocking

Remember: Cursor is a tool to augment your capabilities, not replace your judgment. Always review and understand the code it generates, especially for production applications.

---

**Last Updated:** December 2025
**Version:** 1.0

