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
    A[Cursor Features] --> B[AI Chat]
    A --> C[Inline Editing]
    A --> D[Codebase Context]
    A --> E[Multi-file Operations]
    
    B --> B1[Natural language queries]
    B --> B2[Code generation]
    
    C --> C1[CMD+K inline edits]
    C --> C2[Real-time suggestions]
    
    D --> D1[File mentions]
    D --> D2[Semantic search]
    
    E --> E1[Batch operations]
    E --> E2[Refactoring]
```

### Core Capabilities

- **AI-Powered Editing**: Edit code using natural language instructions
- **Intelligent Chat**: Ask questions about your codebase and get contextual answers
- **Context-Aware**: Automatically understands your project structure and dependencies
- **Multi-Modal**: Works with code, documentation, images, and more
- **VS Code Compatible**: Supports all VS Code extensions and settings

---

## Cursor Modes

Cursor provides multiple modes of interaction to suit different workflows.

### 1. Chat Mode (CMD/CTRL + L)

The primary interface for conversing with AI about your code.

**When to Use:**
- Asking questions about code
- Planning implementations
- Getting explanations
- Debugging issues
- Code reviews

**Features:**
```
- Context-aware conversations
- File attachments via @ mentions
- Multi-turn dialogue
- Code generation with citations
- Image and documentation support
```

**Example Usage:**
```
❌ Bad: "fix this"
✅ Good: "I'm getting a null pointer exception in @UserService.ts at line 45. 
         Can you help identify the cause and suggest a fix?"
```

### 2. Inline Edit Mode (CMD/CTRL + K)

Quick edits directly in your code without switching contexts.

**When to Use:**
- Quick refactoring
- Adding comments/documentation
- Fixing specific issues
- Implementing small features
- Renaming/reorganizing code

**Features:**
```
- In-place editing
- Multi-line selections
- Accept/reject changes
- Real-time previews
- Undo/redo support
```

**Pro Tips:**
- Select relevant code before invoking
- Be specific about what to change
- Use for surgical edits, not major rewrites
- Review changes before accepting

**Example:**
```python
# Select function and press CMD+K
# Prompt: "Add type hints and docstring"

def calculate(a, b):  # Before
    return a + b

def calculate(a: float, b: float) -> float:  # After
    """Calculate the sum of two numbers."""
    return a + b
```

### 3. Composer Mode (CMD/CTRL + I)

Advanced mode for multi-file operations and complex tasks.

**When to Use:**
- Creating new features across multiple files
- Large-scale refactoring
- Building components from scratch
- Architectural changes
- Migration tasks

**Features:**
```
- Multi-file awareness
- Batch operations
- Planning capabilities
- Progress tracking
- Rollback support
```

**Best Practices:**
- Break large tasks into steps
- Review each file change
- Test incrementally
- Use version control
- Provide clear requirements

### 4. Tab Autocomplete

AI-powered code completion as you type.

**Configuration:**
```json
{
  "cursor.ai.suggestions": true,
  "cursor.ai.suggestionsDelay": 200,
  "cursor.ai.partialAccept": true
}
```

**Keyboard Shortcuts:**
- `TAB` - Accept suggestion
- `ESC` - Reject suggestion
- `CMD/CTRL + →` - Accept word-by-word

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
# Language: TypeScript/React

## Code Style
- Use functional components with TypeScript
- Prefer arrow functions
- Use const for immutable values
- Follow ESLint configuration

## Naming Conventions
- Components: PascalCase (e.g., UserProfile)
- Functions: camelCase (e.g., fetchUserData)
- Constants: UPPER_SNAKE_CASE (e.g., MAX_RETRY_COUNT)
- Files: kebab-case (e.g., user-profile.tsx)

## Architecture
- Follow feature-based folder structure
- Keep components under 200 lines
- Separate business logic from UI
- Use custom hooks for reusable logic

## Testing
- Write tests for all utilities
- Use React Testing Library
- Aim for 80%+ coverage
- Test user interactions, not implementation

## Documentation
- Add JSDoc comments to public APIs
- Include usage examples
- Document complex algorithms
- Keep README up to date

## AI Instructions
- Always use TypeScript with strict mode
- Prefer composition over inheritance
- Use absolute imports with @ prefix
- Follow React best practices and hooks rules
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
## React Specific
- Use hooks instead of class components
- Memoize expensive computations
- Avoid inline function definitions in JSX
- Use React.memo for pure components
- Handle loading and error states

## Node.js Specific
- Use async/await over callbacks
- Handle errors with try-catch
- Use environment variables for config
- Log errors with proper context
- Implement graceful shutdown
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
    
    A --> A1[~/.cursorrules]
    B --> B1[.cursorrules]
    C --> C1[src/.cursorrules]
    D --> D1[@ mentions in chat]
```

### Example: Multi-Language Project

```plaintext
# Root .cursorrules
- Follow conventional commits
- Write clear commit messages
- Update CHANGELOG.md
- Run tests before commits

# frontend/.cursorrules
- TypeScript React application
- Use Tailwind CSS for styling
- Component-based architecture
- Use React Query for data fetching

# backend/.cursorrules
- Python FastAPI application
- Use type hints everywhere
- Follow PEP 8 style guide
- Use Pydantic for validation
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

**Examples:**
```
✅ "Review @UserService.ts and suggest improvements"
✅ "How does authentication work in @src/auth?"
✅ "Implement login based on @LoginPage.tsx design"
```

#### 2. Selective Context Loading

```plaintext
❌ Bad: "Fix all bugs in @src"
✅ Good: "Fix null pointer error in @UserService.ts line 45"

❌ Bad: Attach entire codebase
✅ Good: Attach only relevant files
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
✅ "Refactor this function to reduce cyclomatic complexity 
    and add error handling for edge cases"

❌ "Add tests"
✅ "Add unit tests using Jest for the calculateTotal function,
    covering positive values, zero, and negative values"
```

#### Provide Context

```plaintext
✅ "I'm building a React e-commerce app using TypeScript
    and Redux Toolkit. I need a shopping cart component that..."

✅ "This function processes user payments. It should:
    1. Validate payment method
    2. Check user balance
    3. Process transaction
    4. Update database
    5. Send confirmation email"
```

#### Iterate and Refine

```plaintext
Step 1: "Create a basic user authentication system"
Step 2: "Add email verification to the auth system"
Step 3: "Implement password reset functionality"
Step 4: "Add rate limiting to prevent brute force attacks"
```

### Keyboard Shortcuts

| Action | Windows/Linux | macOS |
|--------|---------------|-------|
| Open Chat | `Ctrl + L` | `Cmd + L` |
| Inline Edit | `Ctrl + K` | `Cmd + K` |
| Composer | `Ctrl + I` | `Cmd + I` |
| Accept Suggestion | `Tab` | `Tab` |
| Reject Suggestion | `Esc` | `Esc` |
| Next Suggestion | `Alt + ]` | `Option + ]` |
| Previous Suggestion | `Alt + [` | `Option + [` |

### Performance Optimization

#### 1. Configure .cursorignore

```plaintext
# .cursorignore
node_modules/
dist/
build/
.git/
*.log
*.lock
coverage/
.next/
.cache/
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

#### 1. Test-Driven Development

```plaintext
1. Write test in chat: "Create unit test for UserService.login()"
2. Generate implementation: "Implement the login method to pass these tests"
3. Refactor: "Refactor login method to reduce complexity"
4. Review: "Review this implementation for security issues"
```

#### 2. Incremental Development

```plaintext
❌ Bad: "Build a complete e-commerce platform"
✅ Good:
  1. "Create product model and schema"
  2. "Implement product CRUD API endpoints"
  3. "Add authentication middleware"
  4. "Create shopping cart functionality"
  5. "Implement checkout process"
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

### 1. Custom Commands

Create reusable AI commands for common tasks.

**Settings:**
```json
{
  "cursor.ai.commands": [
    {
      "name": "Add Comprehensive Tests",
      "prompt": "Generate comprehensive unit tests for this code including:\n- Happy path\n- Edge cases\n- Error cases\n- Mocking external dependencies"
    },
    {
      "name": "Security Review",
      "prompt": "Review this code for security vulnerabilities:\n- SQL injection\n- XSS\n- CSRF\n- Authentication/Authorization\n- Input validation\n- Data exposure"
    },
    {
      "name": "Performance Audit",
      "prompt": "Analyze this code for performance issues:\n- Time complexity\n- Space complexity\n- Unnecessary computations\n- Database query optimization\n- Caching opportunities"
    }
  ]
}
```

### 2. Multi-File Refactoring

**Strategy:**
```plaintext
1. Plan the refactoring
   "I want to refactor @src/services to use dependency injection.
    Please analyze current structure and propose a plan."

2. Review the plan
   Check if approach makes sense

3. Execute incrementally
   "Let's start with @UserService.ts"

4. Test after each change
   Verify functionality remains intact

5. Continue systematically
   Move to next file only after testing
```

### 3. Codebase Documentation

**Automated Documentation:**
```plaintext
# Generate README
"Create a comprehensive README for @src/api including:
- Overview
- Setup instructions
- API endpoints
- Authentication
- Examples
- Error codes"

# Generate API docs
"Document all endpoints in @api/routes with:
- Method and path
- Parameters
- Request body
- Response format
- Error cases
- Examples"

# Generate inline docs
"Add JSDoc comments to all functions in @utils with:
- Description
- Parameters
- Return value
- Examples
- Throws"
```

### 4. Migration Tasks

**Pattern for Complex Migrations:**
```plaintext
Phase 1: Analysis
"Analyze @src and identify all components using class-based syntax"

Phase 2: Planning
"Create a migration plan to convert to functional components with hooks"

Phase 3: Execution
"Convert @UserProfile.tsx to functional component"

Phase 4: Testing
"Generate tests to verify behavior is unchanged"

Phase 5: Verification
"Review changes and check for any issues"
```

### 5. AI-Assisted Debugging

**Systematic Debugging Approach:**
```plaintext
1. Describe the issue
   "I'm getting [ERROR] when [ACTION]. Here's the stack trace: ..."

2. Share relevant context
   @ErrorFile.ts @RelatedFile.ts

3. Request analysis
   "What could be causing this error?"

4. Implement fix
   "Apply the suggested fix"

5. Add preventive measures
   "Add error handling and validation to prevent this in the future"
```

### 6. Architecture Design

**Collaborative Architecture Planning:**
```plaintext
# System Design
"I need to design a real-time chat system. Requirements:
- 10,000 concurrent users
- Message persistence
- Typing indicators
- Read receipts
- File sharing

Suggest an architecture using modern technologies."

# Component Design
"Design a React component architecture for a dashboard with:
- Multiple widget types
- Drag-and-drop layout
- Real-time data updates
- Export capabilities
- Customizable themes"
```

### 7. Performance Profiling

```plaintext
# Identify Bottlenecks
"Profile @DataProcessor.ts and identify performance bottlenecks.
Look for:
- Nested loops
- Redundant operations
- Inefficient algorithms
- Memory leaks"

# Optimize
"Optimize the identified bottlenecks while maintaining functionality"

# Benchmark
"Suggest a benchmarking strategy to measure improvements"
```

### 8. Advanced Context Patterns

#### Pattern 1: Layered Context
```plaintext
# Layer 1: High-level context
"I'm working on a microservices architecture"

# Layer 2: Service context
"Focusing on the authentication service @src/auth"

# Layer 3: Specific implementation
"Implementing JWT token refresh mechanism in @TokenService.ts"
```

#### Pattern 2: Cross-Reference Pattern
```plaintext
"Implement feature X in @FeatureA.ts following the same pattern
as feature Y in @FeatureB.ts"
```

#### Pattern 3: Constraint-Based Pattern
```plaintext
"Refactor @LegacyService.ts with these constraints:
- Must maintain backward compatibility
- Cannot change public API
- Must pass all existing tests in @LegacyService.test.ts
- Should improve performance by at least 20%"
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

### 5. Testing Strategy

```plaintext
# Test coverage with AI
1. "Generate unit tests for @Component"
2. "Add integration tests for @API"
3. "Create E2E test scenarios for @Feature"
4. "Generate test data fixtures"
5. "Add edge case tests"
```

### 6. Documentation Workflow

```plaintext
# Progressive documentation
1. Code → "Add inline comments explaining complex logic"
2. Function → "Generate JSDoc for public functions"
3. Module → "Create module-level documentation"
4. Project → "Update README with new features"
5. API → "Generate API documentation"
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

### Essential Commands

```bash
# Project Setup
create .cursorrules              # Define project rules
create .cursorignore            # Exclude files from context

# Keyboard Shortcuts
Cmd/Ctrl + L                    # Open chat
Cmd/Ctrl + K                    # Inline edit
Cmd/Ctrl + I                    # Composer mode
Tab                             # Accept suggestion
Esc                             # Reject suggestion

# Context Management
@file                           # Reference file
@folder                         # Reference folder
@code                           # Reference symbol
```

### Decision Trees

#### When to Use Which Mode?
```mermaid
graph TD
    A{What do you need?} --> B[Answer/Explanation]
    A --> C[Small Change]
    A --> D[Large Feature]
    
    B --> B1[Chat Mode<br/>Cmd+L]
    C --> C1[Inline Edit<br/>Cmd+K]
    D --> D1[Composer<br/>Cmd+I]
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

Cursor is a powerful AI-assisted development tool that can significantly enhance your productivity when used effectively. Key takeaways:

1. **Choose the right mode** for your task (Chat, Inline, Composer)
2. **Define clear rules** in .cursorrules for consistent results
3. **Select appropriate models** based on task complexity
4. **Manage context carefully** using @ mentions and .cursorignore
5. **Iterate and refine** your prompts for better results
6. **Review AI suggestions** critically before accepting
7. **Use version control** to track and rollback changes
8. **Start fresh conversations** when context becomes cluttered

Remember: Cursor is a tool to augment your capabilities, not replace your judgment. Always review and understand the code it generates.

---

**Last Updated:** December 2025
**Version:** 1.0

