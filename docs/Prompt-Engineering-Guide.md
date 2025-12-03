# Prompt Engineering Guide

A comprehensive guide to effective prompt engineering techniques and strategies for working with AI assistants.

---

## Table of Contents

1. [Effective Prompts](#effective-prompts)
2. [Prompt Strategies](#prompt-strategies)
3. [Advanced Techniques](#advanced-techniques)
4. [Advanced Tips](#advanced-tips)
5. [Troubleshooting](#troubleshooting)

---

## Effective Prompts

The foundation of successful AI interaction lies in crafting effective prompts. Three core principles guide this process:

```mermaid
graph LR
    A[Effective Prompt] --> B[Clear & Precise]
    A --> C[Provides Context]
    A --> D[Iterate & Refine]
    
    B --> B1[Use specific language]
    B --> B2[Avoid ambiguity]
    
    C --> C1[Background information]
    C --> C2[Domain context]
    C --> C3[Constraints]
    
    D --> D1[Test prompt]
    D --> D2[Analyze results]
    D --> D3[Improve prompt]
    D3 --> D1
```

### Clear and Precise

- Use specific, unambiguous language
- Define technical terms when necessary
- State exactly what you want as output
- Avoid vague descriptors like "good" or "better"

**Example:**
- ❌ Bad: "Make this code better"
- ✅ Good: "Refactor this function to reduce time complexity from O(n²) to O(n log n) using a sorting approach"

### Provides Context

- Include relevant background information
- Specify the domain or field
- Mention constraints (time, resources, compatibility)
- Explain the broader goal or purpose

**Example:**
```
Context: Building a WPF application for disk space analysis
Task: Create a file size converter that displays sizes in human-readable format (KB, MB, GB)
Constraints: Must work with .NET 10, return formatted string with 2 decimal places
```

### Iterate and Refine

- Start with a basic prompt
- Evaluate the response quality
- Adjust and re-prompt with improvements
- Build on successful patterns

```mermaid
flowchart TD
    A[Initial Prompt] --> B[AI Response]
    B --> C{Satisfactory?}
    C -->|Yes| D[Task Complete]
    C -->|No| E[Analyze Issues]
    E --> F[Refine Prompt]
    F --> B
```

---

## Prompt Strategies

### Prompt Confusion

Understanding and avoiding common pitfalls:

```mermaid
mindmap
  root((Prompt Confusion))
    Multiple Questions
      Asking too many things at once
      Mixed topics
    Contradictions
      Conflicting requirements
      Unclear priorities
    Lack of Scope
      Too broad
      Too narrow
    Missing Context
      No background
      Assumed knowledge
```

**How to Avoid:**
- Ask one main question at a time
- Break complex requests into steps
- Clarify priorities explicitly
- Provide sufficient context

---

### Q&A Strategy

Ask the AI to ask YOU 3-5 clarifying questions before providing a solution. This ensures your prompt becomes more precise and cohesive.

```mermaid
sequenceDiagram
    participant User
    participant AI
    
    User->>AI: Initial Request + "Ask me 3-5 questions first"
    AI->>User: 3-5 Clarifying Questions
    User->>AI: Detailed Answers
    AI->>User: Precise, Targeted Solution
    User->>AI: Follow-up if needed
    AI->>User: Refined Solution
```

#### How It Works

Instead of jumping straight to implementation, prompt the AI to gather more information first:

**❌ Without Q&A Strategy:**
```
"Create a file size converter for my app"
```
Result: Generic solution that may not fit your needs.

**✅ With Q&A Strategy:**
```
"I need to create a file size converter for my app. 
Before you implement it, ask me 3-5 questions to understand 
my requirements better."
```

**AI Response:**
```
Before I implement the file size converter, I have 5 questions:

1. What technology/framework are you using? (e.g., WPF, WinForms, Web)
2. What format do you want for the output? (e.g., "1.5 MB", "1.50 MB", "1,536 KB")
3. What's the maximum file size you need to support? (KB, MB, GB, TB, PB?)
4. Should it handle negative numbers or only positive?
5. Do you need it as a method, a converter class, or a XAML value converter?
```

#### Real-World Examples

**Example 1: Building a Feature**
```
User: "I want to add an export feature to my disk scanner app. 
Ask me 5 questions to understand what I need."

AI: "Great! Here are 5 questions:
1. What file format(s) do you want to export to? (CSV, JSON, XML, Excel?)
2. Should users be able to choose what data to include in the export?
3. Do you need to handle very large datasets (100k+ items)?
4. Should the export happen synchronously or in the background?
5. Do you need to remember user's last export preferences?"

User: [Answers specifically]

AI: [Provides tailored solution based on answers]
```

**Example 2: Debugging Issue**
```
User: "My app is running slowly. Ask me 3 questions to help diagnose it."

AI: "To help diagnose the performance issue, please answer:
1. When does the slowness occur? (Startup, during specific operation, always?)
2. What's the approximate size of data you're processing?
3. Have you noticed any patterns? (Gets worse over time, specific files, etc.)"

User: 
"1. When scanning directories with many files
2. Around 50,000 files
3. UI freezes completely during scan"

AI: "Based on your answers, the issue is likely UI thread blocking. 
Here's a solution using async/await with progress reporting..."
```

**Example 3: Architecture Decision**
```
User: "I need to implement caching in my app. Ask 5 questions first."

AI: "Here are 5 questions about your caching requirements:
1. What data do you want to cache? (Scan results, file information, settings?)
2. How long should cached data remain valid?
3. What's your cache invalidation strategy? (Time-based, event-based, manual?)
4. Do you need persistent caching (survive app restart)?
5. What's the expected cache size? (MB, GB?)"

User: [Provides specific answers]

AI: [Recommends appropriate caching strategy]
```

#### Pros & Cons

| Pros | Cons |
|------|------|
| ✅ Ensures mutual understanding | ❌ Takes more time initially |
| ✅ Reduces misunderstandings | ❌ Requires multiple exchanges |
| ✅ Better targeted solutions | ❌ May feel tedious for simple tasks |
| ✅ Builds comprehensive context | ❌ Can break flow for urgent issues |
| ✅ Discovers edge cases early | ❌ Requires you to think through requirements |
| ✅ Prevents unnecessary rework | |
| ✅ AI solution fits your exact needs | |

#### Tips for Using Q&A Strategy

1. **Specify the number of questions**: "Ask me 3 questions" or "Ask me 5 questions"
2. **Request prioritized questions**: "Ask the 3 most important questions"
3. **Use for complex tasks**: Best when requirements aren't fully clear
4. **Skip for simple tasks**: "Add a comment here" doesn't need questions
5. **Combine with other strategies**: Use Q&A before Chain of Thought

**Best Use Cases:**
- Complex, multi-faceted problems
- When requirements are unclear
- For critical production code
- When exploring new domains
- Before major refactoring
- When choosing between multiple approaches

---

### Chain of Thought / Stepwise Reasoning

Break down complex problems into logical steps.

```mermaid
graph TD
    A[Complex Problem] --> B[Step 1: Understand Requirements]
    B --> C[Step 2: Identify Components]
    C --> D[Step 3: Design Solution]
    D --> E[Step 4: Implement Core Logic]
    E --> F[Step 5: Add Error Handling]
    F --> G[Step 6: Test & Validate]
    G --> H[Step 7: Optimize]
    
    style A fill:#ffcccc
    style H fill:#ccffcc
```

**Example Prompt:**
```
Let's solve this step by step:

1. First, analyze the current code structure
2. Identify performance bottlenecks
3. Propose optimization strategies
4. Implement the most impactful optimization
5. Measure the improvement
6. Iterate if needed

Start with step 1.
```

---

### Roleplay

Assign the AI a specific role or persona to shape responses.

```mermaid
graph LR
    A[Roleplay Prompting] --> B[Technical Expert]
    A --> C[Code Reviewer]
    A --> D[Security Auditor]
    A --> E[UX Designer]
    A --> F[Junior Developer]
    
    B --> B1[Deep technical insights]
    C --> C1[Best practices focus]
    D --> D1[Security vulnerabilities]
    E --> E1[User-centric view]
    F --> F1[Learning perspective]
```

**Example Prompts:**
- "Act as a senior C# architect reviewing this code"
- "You are a security expert auditing for vulnerabilities"
- "As a UX designer, evaluate this interface design"
- "Pretend you're teaching this to a junior developer"

---

### Move Step by Step

Guide the AI through incremental progress.

```mermaid
flowchart LR
    A[Start] --> B[Step 1]
    B --> C{Complete?}
    C -->|Yes| D[Step 2]
    C -->|No| E[Refine Step 1]
    E --> B
    D --> F{Complete?}
    F -->|Yes| G[Step 3]
    F -->|No| H[Refine Step 2]
    H --> D
    G --> I[...]
    I --> J[Finish]
```

**Benefits:**
- Maintains focus on current task
- Allows course correction early
- Builds confidence incrementally
- Easier to debug issues

**Example:**
```
"First, create just the data model class.
Once that's working, we'll add the service layer.
After that, we'll build the UI components."
```

---

### Style Mirroring

Match communication style with the domain or audience.

```mermaid
graph TB
    A[Style Mirroring] --> B[Formal Technical]
    A --> C[Casual Conversational]
    A --> D[Academic]
    A --> E[Tutorial Style]
    
    B --> B1[Enterprise code]
    B --> B2[Official documentation]
    
    C --> C1[Quick scripts]
    C --> C2[Personal projects]
    
    D --> D1[Research papers]
    D --> D2[Theoretical concepts]
    
    E --> E1[Learning materials]
    E --> E2[Explanatory docs]
```

**Example:**
```
"Explain async/await in C# like you're writing a tutorial for intermediate developers. 
Use casual language, practical examples, and relate it to real-world scenarios."
```

---

### Show Complete Thought Process

Request the AI to expose its reasoning.

```mermaid
flowchart TD
    A[Problem] --> B[Show Thought Process]
    B --> C[Analysis Phase]
    C --> D[Consideration of Options]
    D --> E[Decision Making]
    E --> F[Implementation]
    F --> G[Validation]
    
    C --> C1[List assumptions]
    C --> C2[Identify constraints]
    
    D --> D1[Option A: Pros/Cons]
    D --> D2[Option B: Pros/Cons]
    D --> D3[Option C: Pros/Cons]
    
    E --> E1[Why chosen approach?]
    E --> E2[Trade-offs made]
```

**Example Prompt:**
```
"Explain your complete thought process when designing this algorithm:
1. What are you considering?
2. What alternatives did you evaluate?
3. Why did you choose this approach?
4. What trade-offs are you making?"
```

---

### Nested Levels of Understanding

Structure information in hierarchical layers.

```mermaid
graph TD
    A[Concept: Async Programming] --> B[Level 1: High-Level Overview]
    B --> C[Level 2: Core Concepts]
    C --> D[Level 3: Implementation Details]
    D --> E[Level 4: Advanced Patterns]
    E --> F[Level 5: Edge Cases & Optimization]
    
    B --> B1[What & Why]
    C --> C1[Key mechanisms]
    D --> D1[Code examples]
    E --> E1[Complex scenarios]
    F --> F1[Production concerns]
    
    style A fill:#e1f5ff
    style B fill:#b3e0ff
    style C fill:#80ccff
    style D fill:#4db8ff
    style E fill:#1a94ff
    style F fill:#0066cc
```

**Example:**
```
"Explain dependency injection in C# at three nested levels:
- Level 1: Basic concept for beginners
- Level 2: Implementation in .NET
- Level 3: Advanced patterns and best practices"
```

---

### Different Perspectives

Examine problems from multiple viewpoints.

```mermaid
mindmap
  root((Feature: File Scanner))
    Developer Perspective
      Code maintainability
      Performance optimization
      Testing strategy
    User Perspective
      Ease of use
      Speed
      Clarity of results
    Security Perspective
      Permission handling
      Input validation
      Data protection
    Business Perspective
      Time to market
      Cost effectiveness
      Competitive advantage
    Operations Perspective
      Monitoring
      Error handling
      Resource usage
```

**Example Prompt:**
```
"Evaluate this disk scanning feature from three perspectives:
1. End-user: Is it intuitive and fast?
2. Developer: Is the code maintainable?
3. Security: Are there any vulnerabilities?"
```

---

## Advanced Tips

### Architecture for AI-Assisted Development

```mermaid
flowchart TD
    A[Project Start] --> B[Specify Tech Stack]
    B --> C[Design Solution Architecture]
    C --> D[Break Down into Components]
    D --> E[Create TODO List]
    E --> F[Define Task Scope]
    F --> G[Use AI for Implementation]
    
    G --> H[Provide Examples]
    G --> I[Write Tests]
    G --> J[Generate Docs]
    
    H --> K[Iterate]
    I --> K
    J --> K
    
    K --> L{More Tasks?}
    L -->|Yes| E
    L -->|No| M[Complete]
    
    style B fill:#ffe6e6
    style C fill:#fff0e6
    style G fill:#e6ffe6
```

---

### 1. Specify Tech Stack

Always define your technology stack upfront to get contextually appropriate solutions.

**Example:**
```
Tech Stack:
- Framework: WPF with .NET 10
- Language: C# 13
- Architecture: MVVM pattern
- UI: XAML with Material Design
- Testing: xUnit

Now, implement a file size converter...
```

**Benefits:**
- Prevents outdated or incompatible suggestions
- Gets idiomatic code for your platform
- Ensures proper naming conventions
- Aligns with ecosystem best practices

---

### 2. Design the Solution, Then Use AI to Implement

```mermaid
sequenceDiagram
    participant You
    participant Design
    participant AI
    participant Implementation
    
    You->>Design: Create architecture
    Design->>Design: Plan components
    Design->>Design: Define interfaces
    Design->>AI: Here's the design
    AI->>Implementation: Generate code
    Implementation->>You: Review & integrate
```

**Workflow:**
1. **You design:** Architecture, component boundaries, data flow
2. **AI implements:** Boilerplate, repetitive code, standard patterns
3. **You integrate:** Connect components, handle edge cases

**Example:**
```
I've designed this architecture:
- Service: DiskScannerService (scans directories)
- Model: FileSystemItem (represents files/folders)
- ViewModel: MainViewModel (manages UI state)
- View: MainWindow (displays results)

Please implement the DiskScannerService based on this design.
```

---

### 3. Break Things Down and Give AI a TODO List

Structure complex tasks as actionable items.

**Example TODO List:**
```markdown
TODO for File Scanner Feature:
- [ ] Create FileSystemItem model with properties: Name, Path, Size, Children
- [ ] Implement recursive directory scanning algorithm
- [ ] Add progress reporting with IProgress<T>
- [ ] Handle access denied exceptions gracefully
- [ ] Calculate sizes asynchronously
- [ ] Implement cancellation token support
- [ ] Add unit tests for edge cases

Start with task 1.
```

**Benefits:**
- Clear scope for each interaction
- Easy to track progress
- Can pause and resume work
- Facilitates incremental testing

---

### 4. Find the Right Scope of Task

Balance between too broad and too narrow.

```mermaid
graph LR
    A[Task Scope] --> B[Too Broad]
    A --> C[Just Right]
    A --> D[Too Narrow]
    
    B --> B1["Build entire app"]
    B --> B2[Overwhelming]
    B --> B3[Loses focus]
    
    C --> C1["Implement authentication module"]
    C --> C2[Manageable]
    C --> C3[Clear deliverable]
    
    D --> D1["Add semicolon to line 45"]
    D --> D2[Too trivial]
    D --> D3[Inefficient]
    
    style B fill:#ffcccc
    style C fill:#ccffcc
    style D fill:#ffffcc
```

**Guidelines:**
- ❌ Too Broad: "Build a disk analyzer app"
- ✅ Right Scope: "Create the file scanning service with async progress reporting"
- ❌ Too Narrow: "Add a property called Name to this class"

---

### 5. Use Examples in Your Prompts

Concrete examples dramatically improve output quality.

**Example Prompt:**
```
Create a file size converter that works like this:

Input: 1024 bytes → Output: "1.00 KB"
Input: 1536 bytes → Output: "1.50 KB"
Input: 2097152 bytes → Output: "2.00 MB"
Input: 0 bytes → Output: "0 bytes"

Handle values up to TB range.
```

**Why Examples Work:**
- Shows exact expected format
- Clarifies edge cases
- Demonstrates style preferences
- Reduces ambiguity

---

### 6. Ask AI to Write Tests

Let AI generate comprehensive test coverage.

```mermaid
flowchart LR
    A[Implementation] --> B[Ask AI for Tests]
    B --> C[Unit Tests]
    B --> D[Edge Cases]
    B --> E[Integration Tests]
    
    C --> F[Run Tests]
    D --> F
    E --> F
    
    F --> G{Pass?}
    G -->|No| H[Fix Issues]
    G -->|Yes| I[Done]
    H --> A
```

**Example Prompt:**
```
"Write comprehensive xUnit tests for the FileSizeConverter class. Include:
- Normal cases (bytes, KB, MB, GB, TB)
- Edge cases (0, 1, boundary values)
- Negative numbers
- Very large numbers
- Null/exception scenarios"
```

---

### 7. Use AI to Write Documentation

Generate documentation that stays in sync with code.

**Example Prompt:**
```
"Generate XML documentation comments for this class.
Include:
- Summary for class and all public members
- Parameter descriptions
- Return value descriptions
- Exception documentation
- Usage examples in <example> tags"
```

**Document Types to Generate:**
- XML code comments
- README files
- API documentation
- Architecture diagrams (Mermaid)
- User guides

---

### 8. Use Proper Names

Help AI understand context through meaningful naming.

```mermaid
graph TD
    A[Code with Proper Names] --> B[AI Understands Intent]
    B --> C[Better Suggestions]
    B --> D[Fewer Clarifications]
    B --> E[Contextual Solutions]
    
    F[Code with Poor Names] --> G[AI Confused]
    G --> H[Generic Solutions]
    G --> I[More Questions]
    G --> J[Misaligned Results]
    
    style A fill:#ccffcc
    style F fill:#ffcccc
```

**Examples:**
- ✅ `DiskScannerService.ScanDirectoryAsync()`
- ❌ `Service1.DoStuff()`

- ✅ `FileSystemItem.CalculateTotalSize()`
- ❌ `Item.Calculate()`

---

### 9. Tell AI What Worked and What Didn't

Provide feedback to guide iteration.

**Example:**
```
"That implementation works well for small directories, but it's too slow for 
large file systems. The recursive approach causes stack overflow on deep hierarchies.

What worked:
✅ Progress reporting is clear
✅ Cancellation token integration is good

What didn't work:
❌ Synchronous I/O is blocking
❌ Recursive calls overflow stack
❌ Memory usage is too high

Please refactor to use an iterative approach with async I/O."
```

---

### 10. Ask AI for Edge Cases

Identify scenarios you might have missed.

**Example Prompt:**
```
"I've implemented a disk scanner. What edge cases should I test for?
Consider:
- File system quirks
- Permissions
- Symbolic links
- Network drives
- Large files
- Special characters in names"
```

**Response Format:**
```mermaid
graph TD
    A[Edge Cases] --> B[Permissions]
    A --> C[Special Files]
    A --> D[File System Limits]
    A --> E[Concurrency]
    
    B --> B1[Access Denied]
    B --> B2[Elevated Privileges]
    
    C --> C1[Symbolic Links]
    C --> C2[Hidden Files]
    C --> C3[System Files]
    
    D --> D1[Path Length Limits]
    D --> D2[File Size Limits]
    
    E --> E1[Files Being Modified]
    E --> E2[Files Being Deleted]
```

---

### 11. Ask AI to Review the Code

Get structured code reviews.

**Example Prompt:**
```
"Review this code for:

1. **Performance:** Any bottlenecks or inefficiencies?
2. **Security:** Vulnerabilities or unsafe operations?
3. **Maintainability:** Is it clean and readable?
4. **Best Practices:** Following C# conventions?
5. **Error Handling:** Are exceptions handled properly?
6. **Testing:** What should be tested?

[paste code here]
```

**Review Format:**
```mermaid
flowchart TD
    A[Code Review Request] --> B[Analyze Code]
    B --> C[Check Performance]
    B --> D[Check Security]
    B --> E[Check Maintainability]
    B --> F[Check Best Practices]
    
    C --> G[Generate Report]
    D --> G
    E --> G
    F --> G
    
    G --> H[Prioritized Issues]
    G --> I[Suggestions]
    G --> J[Refactoring Ideas]
```

---

## Troubleshooting

When things go wrong, systematic troubleshooting helps identify root causes.

### Troubleshooting Workflow

```mermaid
flowchart TD
    A[Issue Occurs] --> B{Can Share Screenshot?}
    B -->|Yes| C[Share Screenshot]
    B -->|No| D[Describe Visually]
    
    C --> E[AI Analyzes Visual]
    D --> E
    
    E --> F{Need More Info?}
    F -->|Yes| G[AI Writes Logging Code]
    F -->|No| H[AI Proposes Solution]
    
    G --> I[Run with Logs]
    I --> J[Share Log Output]
    J --> H
    
    H --> K{Solution Works?}
    K -->|Yes| L[Done]
    K -->|No| M{Tried Multiple Approaches?}
    
    M -->|No| N[Try Different Approach]
    M -->|Yes| O{Should Continue?}
    
    N --> H
    
    O -->|Yes| P[Ask AI for Radically Different Approach]
    O -->|No| Q[Pause - Manual Debug]
    
    P --> H
```

---

### 1. Share Screenshots

Visual information provides immediate context.

**When to Use:**
- UI layout issues
- Visual rendering problems
- Error dialogs
- Unexpected behavior that's visible
- Design inconsistencies

**Example Prompt:**
```
"I'm seeing this layout issue [screenshot attached]. 
The TreeView items are not aligned properly. 
Expected: Items should be left-aligned with proper indentation
Actual: Items are center-aligned and indentation is broken"
```

---

### 2. Use AI to Write Logs

Add strategic logging to understand runtime behavior.

```mermaid
sequenceDiagram
    participant You
    participant AI
    participant Code
    participant Logs
    
    You->>AI: Issue: Method returns null unexpectedly
    AI->>You: Add these logging statements
    You->>Code: Insert logs
    Code->>Logs: Execution trace
    Logs->>AI: Here's the output
    AI->>You: Root cause: X happens at line Y
```

**Example:**
```
"Add logging to track why CalculateTotalSize() returns 0. 
Log:
- Input parameters
- Number of files found
- Size of each file processed
- Any exceptions caught
- Final calculated value"
```

**AI Response:**
```csharp
// AI adds strategic logging
_logger.LogDebug("CalculateTotalSize called for {Path}", rootPath);
_logger.LogDebug("Found {Count} files", files.Count);
foreach (var file in files)
{
    _logger.LogTrace("Processing {File}, Size: {Size}", file.Name, file.Size);
}
_logger.LogDebug("Total size calculated: {TotalSize}", totalSize);
```

---

### 3. Explain the Code

Have AI walk through code execution step-by-step.

**Example Prompt:**
```
"Explain what happens when this code runs with input path 'C:\temp':

[paste code]

Walk through:
1. Initial state
2. Each major operation
3. Data transformations
4. Final result
5. Where the bug might be"
```

**Benefit:** Often reveals logic errors or misunderstandings.

---

### 4. Ask AI to Use Radically Different Approach

When stuck, try a completely different strategy.

```mermaid
graph TD
    A[Current Approach Not Working] --> B{Simple Fix Possible?}
    B -->|Yes| C[Iterate on Current]
    B -->|No| D[Try Radically Different]
    
    C --> E{Fixed?}
    E -->|No| D
    E -->|Yes| F[Done]
    
    D --> G[Different Algorithm]
    D --> H[Different Architecture]
    D --> I[Different Library/Tool]
    
    G --> J[Implement]
    H --> J
    I --> J
    
    J --> F
```

**Example:**
```
"The recursive tree scanning approach isn't working well. 
Can you suggest a completely different approach? 

Consider:
- Iterative with stack/queue
- Using FileSystemWatcher
- Background worker with batching
- Third-party library

What would be a radically different way to solve this?"
```

---

### 5. Know When to Pause vs. When to Use AI

Decision framework for AI assistance.

```mermaid
flowchart TD
    A[Encounter Problem] --> B{Is it Well-Defined?}
    B -->|Yes| C{Is it Code-Related?}
    B -->|No| D[Pause: Clarify Requirements]
    
    C -->|Yes| E{Time Sensitive?}
    C -->|No| F[Pause: Need Domain Expertise]
    
    E -->|Yes| G{AI Can Help Quickly?}
    E -->|No| H[Use AI: Iterate Carefully]
    
    G -->|Yes| I[Use AI: Fast Solution]
    G -->|No| J[Pause: Manual Fix]
    
    style D fill:#ffcccc
    style F fill:#ffcccc
    style J fill:#ffcccc
    style I fill:#ccffcc
    style H fill:#ccffcc
```

**Use AI When:**
- Writing boilerplate code
- Generating tests
- Refactoring standard patterns
- Researching solutions
- Debugging with good error messages
- Writing documentation

**Pause and Do Manually When:**
- Architectural decisions needed
- Security-critical code
- Complex business logic requiring domain expertise
- Debugging intermittent issues
- Performance profiling needed
- Third-party API integration (without docs)

---

## Summary: Prompt Engineering Best Practices

```mermaid
mindmap
  root((Prompt Engineering))
    Fundamentals
      Be Clear & Precise
      Provide Context
      Iterate & Refine
    Strategies
      Chain of Thought
      Roleplay
      Q&A Approach
      Multiple Perspectives
    Advanced Tips
      Specify Tech Stack
      Design First, Implement Second
      Use TODO Lists
      Right Scope
      Provide Examples
      Request Tests & Docs
      Give Feedback
      Ask for Edge Cases
    Troubleshooting
      Share Screenshots
      Add Logging
      Explain Code
      Try Different Approach
      Know When to Pause
```

---

## Practical Examples

### Example 1: Full Workflow for New Feature

```
Step 1 - Design:
"I need to add a feature to export scan results to CSV. Here's my tech stack:
- WPF .NET 10, C# 13, MVVM pattern
- Current architecture: DiskScannerService → MainViewModel → MainWindow

How should I design this feature? Please suggest:
1. Component architecture
2. Where it fits in existing design
3. Public interfaces needed"

Step 2 - TODO:
"Great design! Break it down into a TODO list with appropriate task scope."

Step 3 - Implement:
"Implement TODO item 1: Create IExportService interface with example usage."

Step 4 - Test:
"Write xUnit tests for the CsvExportService. Include edge cases."

Step 5 - Review:
"Review the CsvExportService for performance and security issues."

Step 6 - Document:
"Generate XML documentation for all public members of CsvExportService."
```

---

### Example 2: Debugging Complex Issue

```
"I have a performance issue in my disk scanner.

Context:
- Scanning large directories (100k+ files) causes UI freeze
- Current implementation uses recursive Task-based scanning
- Progress updates every 100 files

Screenshot: [showing frozen UI]

Please:
1. Explain why this freezes
2. Suggest logging to verify hypothesis
3. Propose a different approach
4. Show implementation with examples"
```

---

## Conclusion

Effective prompt engineering is both an art and a science. By mastering these techniques, you can:

- **Communicate more effectively** with AI assistants
- **Get higher quality outputs** on the first try
- **Solve complex problems** systematically
- **Save time** through better iteration
- **Build better software** with AI as a collaborator

Remember: The goal is not to replace human thinking but to **amplify your capabilities** through effective human-AI collaboration.

---

## Additional Resources

- [CRISPE Prompting Framework](./CRISPE-Prompting-Framework.md) - Structured approach to prompt creation
- [Project Architecture](../ARCHITECTURE.md) - See prompt engineering in practice
- [Implementation Summary](../IMPLEMENTATION_SUMMARY.md) - Real-world examples

---

**Document Version:** 1.0  
**Last Updated:** December 3, 2025  
**Related Documents:** CRISPE-Prompting-Framework.md

