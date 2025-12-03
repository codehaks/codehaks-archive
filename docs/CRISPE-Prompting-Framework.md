# CRISPE Framework: Writing Effective Prompts

## Overview

The **CRISPE** framework is a systematic approach to crafting high-quality prompts for AI systems. By following this structured methodology, you can significantly improve the relevance, accuracy, and usefulness of AI responses.

```mermaid
graph TD
    A[CRISPE Framework] --> B[C - Context]
    A --> C[R - Role]
    A --> D[I - Instruction]
    A --> E[S - Specification]
    A --> F[P - Performance]
    A --> G[E - Example]
    
    B --> B1[Set the Scene]
    C --> C1[Assign Identity]
    D --> D1[Explain the Task]
    E --> E1[Define Format]
    F --> F1[Quality Standards]
    G --> G1[Show Good Examples]
    
    style A fill:#4CAF50,stroke:#2E7D32,color:#fff
    style B fill:#2196F3,stroke:#1565C0,color:#fff
    style C fill:#FF9800,stroke:#E65100,color:#fff
    style D fill:#9C27B0,stroke:#6A1B9A,color:#fff
    style E fill:#00BCD4,stroke:#006064,color:#fff
    style F fill:#F44336,stroke:#C62828,color:#fff
    style G fill:#FFEB3B,stroke:#F57F17,color:#000
```

---

## 📍 C - Context

**Set the scene. Tell the AI:**

- What you do
- What the situation is
- Your goals
- Who the audience is

### Why Context Matters

Context provides the foundation for understanding. Without proper context, AI responses may be generic, irrelevant, or miss the mark entirely.

```mermaid
mindmap
  root((Context))
    Your Role
      Job Title
      Industry
      Expertise Level
    Current Situation
      Problem to Solve
      Current Challenges
      Resources Available
    Goals
      Short-term
      Long-term
      KPIs
    Audience
      Demographics
      Knowledge Level
      Expectations
```

### Examples

❌ **Bad Context:**
> "I need help with marketing."

✅ **Good Context:**
> "I'm a marketing manager at a B2B SaaS startup with 50 employees. We're launching a new project management tool aimed at remote teams. Our current website gets 10K monthly visitors, but conversion is only 1.5%. Our target audience is project managers at tech companies with 20-200 employees."

---

## 👤 R - Role

**Assign the AI a clear identity:**

- "Act as a senior marketing strategist for SaaS startups"
- "Be a UX designer who specializes in mobile onboarding flows"
- "You are a technical writer with 10 years of experience in developer documentation"

### Why Role Assignment Works

When you assign a role, you activate specific knowledge domains and professional perspectives within the AI's capabilities.

```mermaid
graph LR
    A[Role Assignment] --> B[Activates Expertise]
    A --> C[Sets Perspective]
    A --> D[Defines Voice]
    
    B --> B1[Domain Knowledge]
    B --> B2[Best Practices]
    B --> B3[Industry Standards]
    
    C --> C1[Professional Viewpoint]
    C --> C2[Decision Framework]
    C --> C3[Priorities]
    
    D --> D1[Communication Style]
    D --> D2[Terminology]
    D --> D3[Tone]
    
    style A fill:#FF9800,stroke:#E65100,color:#fff
```

### Examples

❌ **Vague Role:**
> "Help me with this."

✅ **Clear Role:**
> "Act as a senior UX researcher specializing in e-commerce platforms. You have 15 years of experience conducting user interviews and usability tests for Fortune 500 companies."

---

## 📋 I - Instruction

**Explain the task and why it matters:**

- What you want done
- Why you're doing it
- What success looks like

### The Instruction Flow

```mermaid
sequenceDiagram
    participant U as User
    participant AI as AI System
    
    U->>AI: What to do (Task)
    AI->>AI: Understanding task requirements
    U->>AI: Why it matters (Purpose)
    AI->>AI: Prioritizing approach
    U->>AI: Success criteria (Goal)
    AI->>AI: Evaluating solution path
    AI->>U: Targeted, relevant response
    
    Note over U,AI: Clear instructions lead to better outcomes
```

### Examples

❌ **Unclear Instruction:**
> "Make something for the website."

✅ **Clear Instruction:**
> "Create a landing page hero section that communicates our value proposition to busy project managers. This is important because 70% of visitors leave without scrolling. Success means clearly answering 'What is this?' and 'Why should I care?' within 3 seconds of viewing."

---

## 🎯 S - Specification

**Explain how you want the result delivered:**

- Format (bullets, slides, paragraphs)
- Length
- Tone and voice
- Must-have elements

### Specification Components

```mermaid
graph TB
    A[Specification] --> B[Format]
    A --> C[Length]
    A --> D[Tone & Voice]
    A --> E[Must-Have Elements]
    
    B --> B1[Bullets]
    B --> B2[Paragraphs]
    B --> B3[Code]
    B --> B4[Tables]
    B --> B5[Slides]
    
    C --> C1[Word Count]
    C --> C2[Character Limit]
    C --> C3[Page Count]
    
    D --> D1[Professional]
    D --> D2[Casual]
    D --> D3[Technical]
    D --> D4[Conversational]
    
    E --> E1[Specific Sections]
    E --> E2[Data Points]
    E --> E3[References]
    E --> E4[Visuals]
    
    style A fill:#00BCD4,stroke:#006064,color:#fff
```

### Examples

❌ **No Specification:**
> "Write an article about AI."

✅ **Detailed Specification:**
> "Write a 1,200-word blog post in a conversational but professional tone. Use short paragraphs (3-4 sentences max). Include: 1) An attention-grabbing opening, 2) Three main sections with H2 headers, 3) A bullet list of key takeaways, 4) A call-to-action at the end. Target reading level: Grade 10."

---

## 🏆 P - Performance

**Set clear quality standards:**

- Success criteria
- Metrics to hit
- What to avoid
- Industry standards

### Performance Framework

```mermaid
flowchart TD
    A[Performance Standards] --> B{Quality Check}
    
    B --> C[Success Criteria Met?]
    B --> D[Metrics Achieved?]
    B --> E[Avoiding Pitfalls?]
    B --> F[Industry Standards?]
    
    C --> C1[Yes] --> G[✓ High Quality]
    C --> C2[No] --> H[↻ Revise]
    
    D --> D1[Yes] --> G
    D --> D2[No] --> H
    
    E --> E1[Yes] --> G
    E --> E2[No] --> H
    
    F --> F1[Yes] --> G
    F --> F2[No] --> H
    
    H --> B
    
    style G fill:#4CAF50,stroke:#2E7D32,color:#fff
    style H fill:#FF9800,stroke:#E65100,color:#fff
    style A fill:#F44336,stroke:#C62828,color:#fff
```

### Examples

❌ **No Performance Standards:**
> "Make it good."

✅ **Clear Performance Standards:**
> "The email subject line must:
> - Be under 50 characters
> - Achieve at least 25% open rate (industry standard is 21%)
> - Include a benefit or curiosity gap
> - Avoid spam triggers: 'Free', 'Act now', excessive caps or exclamation marks
> - Be A/B testable (provide 2-3 variations)"

---

## 💡 E - Example

**Show what good looks like:**

- Sample content
- Previous success
- Competitor examples
- Specific elements to replicate

### The Power of Examples

```mermaid
pie title Impact of Including Examples
    "Accuracy" : 35
    "Relevance" : 30
    "Speed" : 20
    "Creativity" : 15
```

### Example Types

```mermaid
graph LR
    A[Examples] --> B[Direct Samples]
    A --> C[Success Stories]
    A --> D[Competitor Work]
    A --> E[Element References]
    
    B --> B1[Exact Format]
    C --> C1[What Worked Before]
    D --> D1[Industry Benchmarks]
    E --> E1[Specific Features]
    
    style A fill:#FFEB3B,stroke:#F57F17,color:#000
```

### Examples

❌ **No Example:**
> "Write a product description."

✅ **With Example:**
> "Write a product description similar to this Apple AirPods example:
> 
> 'Magic like you've never heard. AirPods Pro feature up to 2x more Active Noise Cancellation, plus Adaptive Transparency, and now, Personalized Spatial Audio with dynamic head tracking for immersive sound.'
> 
> Notice how it:
> - Starts with an emotional hook
> - Lists 3 specific features
> - Uses powerful adjectives
> - Ends with a benefit-focused phrase"

---

## 🎯 Putting It All Together

### Complete CRISPE Prompt Example

```mermaid
graph TB
    subgraph Context
    A1[SaaS Marketing Manager<br/>Launching new product<br/>Target: B2B decision makers]
    end
    
    subgraph Role
    A2[Senior SaaS Marketing Strategist<br/>15 years experience]
    end
    
    subgraph Instruction
    A3[Create email campaign<br/>Generate sign-ups<br/>Success = 5% conversion]
    end
    
    subgraph Specification
    A4[5 emails, 150-200 words each<br/>Professional tone<br/>Include CTAs]
    end
    
    subgraph Performance
    A5[Open rate >25%<br/>Click rate >8%<br/>No spam words]
    end
    
    subgraph Example
    A6[Reference: Slack's onboarding<br/>Conversational style<br/>Clear value prop]
    end
    
    Context --> Role --> Instruction --> Specification --> Performance --> Example --> Result[High-Quality Output]
    
    style Result fill:#4CAF50,stroke:#2E7D32,color:#fff
```

### Full Prompt Template

```
[CONTEXT]
I am a [your role] at [company type]. We are [current situation].
Our goal is [objective]. Our audience is [target audience description].

[ROLE]
Act as a [specific expert role] with expertise in [domain].

[INSTRUCTION]
I need you to [specific task]. This is important because [reason].
Success looks like [desired outcome].

[SPECIFICATION]
Please deliver this as:
- Format: [bullets/paragraphs/code/etc.]
- Length: [word count or time]
- Tone: [professional/casual/technical]
- Must include: [required elements]

[PERFORMANCE]
The result should meet these standards:
- [Success criterion 1]
- [Success criterion 2]
- Avoid: [what not to do]
- Industry benchmark: [relevant standard]

[EXAMPLE]
Here's an example of what good looks like:
[sample content or description]
Notice how it [specific elements to replicate].
```

---

## 📊 Before and After Comparison

```mermaid
graph LR
    A[Without CRISPE] --> A1[Generic Response]
    A1 --> A2[May Miss Mark]
    A2 --> A3[Requires Revision]
    A3 --> A4[Time Wasted]
    
    B[With CRISPE] --> B1[Targeted Response]
    B1 --> B2[Hits Requirements]
    B2 --> B3[First-Time Success]
    B3 --> B4[Time Saved]
    
    style A4 fill:#F44336,stroke:#C62828,color:#fff
    style B4 fill:#4CAF50,stroke:#2E7D32,color:#fff
```

| Aspect | Without CRISPE | With CRISPE |
|--------|---------------|-------------|
| **Clarity** | Vague, ambiguous | Crystal clear |
| **Relevance** | Hit or miss | Highly targeted |
| **Quality** | Variable | Consistently high |
| **Iterations** | 3-5 revisions | 1-2 revisions |
| **Time to Result** | 30-60 minutes | 10-20 minutes |

---

## 🎓 Best Practices

### Do's ✅

1. **Be specific** - The more details, the better the output
2. **Provide context** - Help the AI understand your world
3. **Show examples** - Visual references accelerate understanding
4. **Set clear metrics** - Measurable success criteria
5. **Iterate gradually** - Start broad, then refine

### Don'ts ❌

1. **Don't be vague** - "Make it better" doesn't help
2. **Don't assume knowledge** - Explain your domain
3. **Don't skip examples** - They dramatically improve results
4. **Don't leave quality undefined** - Always set standards
5. **Don't forget the 'why'** - Purpose drives better solutions

---

## 🚀 Quick Reference

```mermaid
mindmap
  root((CRISPE<br/>Quick Guide))
    C - Context
      ::icon(fa fa-map-marker)
      Your situation
      Your goals
      Your audience
    R - Role
      ::icon(fa fa-user-tie)
      Expert identity
      Domain expertise
      Perspective
    I - Instruction
      ::icon(fa fa-tasks)
      What to do
      Why it matters
      Success criteria
    S - Specification
      ::icon(fa fa-cog)
      Format
      Length
      Tone
      Elements
    P - Performance
      ::icon(fa fa-trophy)
      Quality standards
      Metrics
      Avoid pitfalls
    E - Example
      ::icon(fa fa-lightbulb)
      Sample content
      Previous success
      References
```

---

## 💼 Real-World Applications

### Software Development

```
Context: Senior dev at fintech startup, building payment processing system
Role: Act as a security-focused software architect
Instruction: Review this authentication flow for vulnerabilities
Specification: Provide bullet list of issues with severity ratings
Performance: Must cover OWASP Top 10, include remediation steps
Example: Like the security audit format from [competitor]
```

### Marketing

```
Context: Growth marketer for e-learning platform, need to boost trial conversions
Role: Act as a conversion optimization specialist
Instruction: Redesign our trial signup flow to reduce friction
Specification: User journey map + 3 A/B test variations
Performance: Target 25% increase in trial starts (currently 3.2%)
Example: Reference Duolingo's effortless onboarding
```

### Content Creation

```
Context: Technical writer documenting API for developers
Role: Act as a senior technical writer for developer tools
Instruction: Write getting started guide for REST API
Specification: 800 words, code samples, step-by-step format
Performance: Developers should integrate in <30 minutes
Example: Follow Stripe's documentation style - clear, concise, example-heavy
```

---

## 📈 Measuring Success

Track how well your CRISPE prompts perform:

```mermaid
graph TD
    A[Prompt] --> B[AI Response]
    B --> C{Meets Requirements?}
    
    C -->|Yes| D[Success!]
    C -->|No| E[Analyze Gap]
    
    E --> F{Which Component?}
    F -->|Context| G[Add more background]
    F -->|Role| H[Refine expertise]
    F -->|Instruction| I[Clarify task]
    F -->|Specification| J[Detail format]
    F -->|Performance| K[Define standards]
    F -->|Example| L[Better sample]
    
    G --> A
    H --> A
    I --> A
    J --> A
    K --> A
    L --> A
    
    style D fill:#4CAF50,stroke:#2E7D32,color:#fff
    style E fill:#FF9800,stroke:#E65100,color:#fff
```

---

## 🎯 Conclusion

The CRISPE framework transforms prompt writing from an art into a science. By systematically addressing each component, you ensure that AI systems have everything they need to deliver exceptional results.

**Remember:**
- 🎯 **Context** sets the stage
- 👤 **Role** defines the expert
- 📋 **Instruction** explains the mission
- 🎨 **Specification** describes the format
- 🏆 **Performance** ensures quality
- 💡 **Example** shows the way

Master CRISPE, and you'll unlock the full potential of AI collaboration.

---

*This framework is applicable to any AI system, including ChatGPT, Claude, Gemini, and custom AI applications.*

