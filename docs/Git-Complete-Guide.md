# Git Complete Guide

A comprehensive guide to Git version control system, from basics to advanced topics.

---

## Table of Contents

1. [Git vs SVN](#git-vs-svn)
2. [Git Fundamentals](#git-fundamentals)
3. [GitFlow Workflow](#gitflow-workflow)
4. [Branching Strategies](#branching-strategies)
5. [Advanced Topics](#advanced-topics)
6. [Best Practices](#best-practices)
7. [Common Scenarios](#common-scenarios)

---

## Git vs SVN

### Architecture Comparison

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#4CAF50','primaryTextColor':'#fff','primaryBorderColor':'#2E7D32','lineColor':'#FF9800','secondaryColor':'#2196F3','tertiaryColor':'#F44336'}}}%%
graph TD
    subgraph SVN["SVN - Centralized (CVCS)"]
        A1[Central Repository]
        style A1 fill:#F44336,stroke:#C62828,color:#fff
        B1[Developer 1<br/>Working Copy]
        style B1 fill:#2196F3,stroke:#1565C0,color:#fff
        C1[Developer 2<br/>Working Copy]
        style C1 fill:#2196F3,stroke:#1565C0,color:#fff
        D1[Developer 3<br/>Working Copy]
        style D1 fill:#2196F3,stroke:#1565C0,color:#fff
        
        B1 -->|checkout/commit| A1
        C1 -->|checkout/commit| A1
        D1 -->|checkout/commit| A1
    end
    
    subgraph Git["Git - Distributed (DVCS)"]
        A2[Remote Repository]
        style A2 fill:#4CAF50,stroke:#2E7D32,color:#fff
        B2[Dev 1 Local Repo<br/>+ Working Copy]
        style B2 fill:#9C27B0,stroke:#6A1B9A,color:#fff
        C2[Dev 2 Local Repo<br/>+ Working Copy]
        style C2 fill:#9C27B0,stroke:#6A1B9A,color:#fff
        D2[Dev 3 Local Repo<br/>+ Working Copy]
        style D2 fill:#9C27B0,stroke:#6A1B9A,color:#fff
        
        B2 <-->|push/pull| A2
        C2 <-->|push/pull| A2
        D2 <-->|push/pull| A2
        B2 -.->|can share directly| C2
        C2 -.->|can share directly| D2
    end
```

### Key Differences

| Feature | SVN | Git |
|---------|-----|-----|
| **Architecture** | Centralized | Distributed |
| **Repository Location** | Single central server | Every developer has full repo |
| **Offline Work** | ❌ Limited | ✅ Full capability |
| **Branching** | Expensive (copies entire tree) | Cheap (pointer to commit) |
| **Merging** | Complex, conflict-prone | Advanced, easier to resolve |
| **Speed** | Network dependent | Lightning fast (local) |
| **Storage** | Smaller working copy | Full history locally |
| **Learning Curve** | Easier | Steeper |
| **Atomic Commits** | ✅ Yes | ✅ Yes |
| **Version Tracking** | Sequential numbers (r1234) | SHA-1 hashes |
| **Partial Checkouts** | ✅ Possible | ❌ Not standard |

### When to Choose Each

**Choose SVN when:**
- Simple linear development workflow
- Team prefers centralized control
- Need to checkout specific subdirectories
- Working with very large binary assets
- Legacy infrastructure requirements

**Choose Git when:**
- ✅ Multiple parallel development streams
- ✅ Need offline work capability
- ✅ Frequent branching and merging
- ✅ Open source projects
- ✅ Modern DevOps workflows
- ✅ Distributed team collaboration

---

## Git Fundamentals

### Git Architecture

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#FF6B6B','primaryTextColor':'#fff','primaryBorderColor':'#C92A2A','lineColor':'#4ECDC4','secondaryColor':'#45B7D1','tertiaryColor':'#96CEB4'}}}%%
graph LR
    A[Working Directory]
    style A fill:#FF6B6B,stroke:#C92A2A,color:#fff
    B[Staging Area<br/>Index]
    style B fill:#FFD93D,stroke:#F9A825,color:#333
    C[Local Repository<br/>.git directory]
    style C fill:#6BCF7F,stroke:#2E7D32,color:#fff
    D[Remote Repository<br/>Origin]
    style D fill:#4ECDC4,stroke:#00838F,color:#fff
    
    A -->|git add| B
    B -->|git commit| C
    C -->|git push| D
    D -->|git fetch| C
    D -->|git pull| A
    C -->|git checkout| A
```

### Basic Commands

```bash
# Initialize repository
git init

# Clone existing repository
git clone <url>

# Check status
git status

# Add files to staging
git add <file>          # specific file
git add .               # all files
git add -A              # all changes

# Commit changes
git commit -m "message"
git commit -am "message"  # add + commit for tracked files

# View history
git log
git log --oneline --graph --all

# Push to remote
git push origin main

# Pull from remote
git pull origin main
```

---

## GitFlow Workflow

GitFlow is a branching model designed for managing larger projects with scheduled releases.

### GitFlow Branch Structure

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#667EEA','primaryTextColor':'#fff','primaryBorderColor':'#5A67D8','lineColor':'#48BB78','secondaryColor':'#ED8936','tertiaryColor':'#9F7AEA','commitLabelColor':'#fff','commitLabelBackground':'#4A5568'}}}%%
gitGraph
    commit id: "Initial"
    branch develop
    checkout develop
    commit id: "Setup"
    
    branch feature/login
    checkout feature/login
    commit id: "Add login UI"
    commit id: "Add auth logic"
    checkout develop
    merge feature/login tag: "Feature Complete"
    
    branch feature/dashboard
    checkout feature/dashboard
    commit id: "Dashboard layout"
    commit id: "Add widgets"
    checkout develop
    merge feature/dashboard
    
    branch release/1.0
    checkout release/1.0
    commit id: "Version bump"
    commit id: "Bug fixes"
    
    checkout main
    merge release/1.0 tag: "v1.0.0"
    
    checkout develop
    merge release/1.0
    
    checkout main
    branch hotfix/critical-bug
    commit id: "Fix critical bug"
    
    checkout main
    merge hotfix/critical-bug tag: "v1.0.1"
    
    checkout develop
    merge hotfix/critical-bug
    
    checkout develop
    commit id: "Continue dev"
```

### Branch Types Explained

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#3B82F6','primaryTextColor':'#fff','primaryBorderColor':'#2563EB'}}}%%
graph TB
    subgraph Permanent["Permanent Branches"]
        style Permanent fill:#E0F2FE,stroke:#0EA5E9,color:#0C4A6E
        M[main/master<br/>Production Code]
        style M fill:#10B981,stroke:#059669,color:#fff
        D[develop<br/>Integration Branch]
        style D fill:#3B82F6,stroke:#2563EB,color:#fff
    end
    
    subgraph Temporary["Temporary Branches"]
        style Temporary fill:#FEF3C7,stroke:#F59E0B,color:#78350F
        F[feature/*<br/>New features]
        style F fill:#8B5CF6,stroke:#7C3AED,color:#fff
        R[release/*<br/>Release preparation]
        style R fill:#F59E0B,stroke:#D97706,color:#fff
        H[hotfix/*<br/>Critical fixes]
        style H fill:#EF4444,stroke:#DC2626,color:#fff
    end
    
    F -->|merge when complete| D
    D -->|when ready| R
    R -->|finalize| M
    R -->|merge back| D
    M -->|urgent fix needed| H
    H -->|quick fix| M
    H -->|merge back| D
```

### GitFlow Commands

```bash
# Initialize GitFlow
git flow init

# Feature workflow
git flow feature start login          # Start new feature
git flow feature finish login         # Merge to develop

# Release workflow
git flow release start 1.0.0          # Start release
git flow release finish 1.0.0         # Merge to main & develop

# Hotfix workflow
git flow hotfix start critical-bug    # Start hotfix from main
git flow hotfix finish critical-bug   # Merge to main & develop

# Without git-flow extension
git checkout develop
git checkout -b feature/login
# ... work ...
git checkout develop
git merge feature/login
git branch -d feature/login
```

### GitFlow Process Flow

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#10B981','primaryTextColor':'#fff','primaryBorderColor':'#059669','lineColor':'#6366F1','secondaryColor':'#8B5CF6','tertiaryColor':'#EC4899'}}}%%
flowchart TD
    Start([Start Development])
    style Start fill:#10B981,stroke:#059669,color:#fff
    
    Dev[Develop Branch]
    style Dev fill:#3B82F6,stroke:#2563EB,color:#fff
    
    Feature[Create Feature Branch]
    style Feature fill:#8B5CF6,stroke:#7C3AED,color:#fff
    
    Work[Implement Feature]
    style Work fill:#EC4899,stroke:#DB2777,color:#fff
    
    Review{Code Review?}
    style Review fill:#F59E0B,stroke:#D97706,color:#fff
    
    MergeDev[Merge to Develop]
    style MergeDev fill:#3B82F6,stroke:#2563EB,color:#fff
    
    Release{Ready for<br/>Release?}
    style Release fill:#F59E0B,stroke:#D97706,color:#fff
    
    RelBranch[Create Release Branch]
    style RelBranch fill:#F59E0B,stroke:#D97706,color:#fff
    
    Testing[Testing & Bug Fixes]
    style Testing fill:#06B6D4,stroke:#0891B2,color:#fff
    
    Main[Merge to Main<br/>Tag Version]
    style Main fill:#10B981,stroke:#059669,color:#fff
    
    Back[Merge Back to Develop]
    style Back fill:#3B82F6,stroke:#2563EB,color:#fff
    
    Hotfix{Critical Bug<br/>in Production?}
    style Hotfix fill:#EF4444,stroke:#DC2626,color:#fff
    
    HotfixBr[Create Hotfix Branch]
    style HotfixBr fill:#EF4444,stroke:#DC2626,color:#fff
    
    End([Continue Development])
    style End fill:#10B981,stroke:#059669,color:#fff
    
    Start --> Dev
    Dev --> Feature
    Feature --> Work
    Work --> Review
    Review -->|Changes Needed| Work
    Review -->|Approved| MergeDev
    MergeDev --> Dev
    Dev --> Release
    Release -->|Yes| RelBranch
    Release -->|No| Feature
    RelBranch --> Testing
    Testing --> Main
    Main --> Back
    Back --> Dev
    Main --> Hotfix
    Hotfix -->|Yes| HotfixBr
    Hotfix -->|No| End
    HotfixBr --> Main
```

---

## Branching Strategies

### Common Branching Models

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#667EEA','primaryTextColor':'#fff','primaryBorderColor':'#5A67D8'}}}%%
graph TB
    subgraph GitFlow["GitFlow - Complex Projects"]
        style GitFlow fill:#E0E7FF,stroke:#667EEA,color:#312E81
        GF1[Main/Master]
        style GF1 fill:#10B981,stroke:#059669,color:#fff
        GF2[Develop]
        style GF2 fill:#3B82F6,stroke:#2563EB,color:#fff
        GF3[Feature Branches]
        style GF3 fill:#8B5CF6,stroke:#7C3AED,color:#fff
        GF4[Release Branches]
        style GF4 fill:#F59E0B,stroke:#D97706,color:#fff
        GF5[Hotfix Branches]
        style GF5 fill:#EF4444,stroke:#DC2626,color:#fff
    end
    
    subgraph GitHub["GitHub Flow - Continuous Deployment"]
        style GitHub fill:#FEF3C7,stroke:#F59E0B,color:#78350F
        GH1[Main]
        style GH1 fill:#10B981,stroke:#059669,color:#fff
        GH2[Feature Branches]
        style GH2 fill:#8B5CF6,stroke:#7C3AED,color:#fff
        GH2 -->|PR + Review| GH1
    end
    
    subgraph Trunk["Trunk-Based - High Frequency"]
        style Trunk fill:#D1FAE5,stroke:#10B981,color:#064E3B
        TB1[Main/Trunk]
        style TB1 fill:#10B981,stroke:#059669,color:#fff
        TB2[Short-lived<br/>Feature Branches]
        style TB2 fill:#8B5CF6,stroke:#7C3AED,color:#fff
        TB2 -->|< 1 day| TB1
    end
```

### GitHub Flow (Simplified)

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#10B981','primaryTextColor':'#fff','primaryBorderColor':'#059669'}}}%%
gitGraph
    commit id: "Initial"
    branch feature-a
    checkout feature-a
    commit id: "Work on A"
    commit id: "Complete A"
    checkout main
    merge feature-a tag: "Deploy"
    
    branch feature-b
    checkout feature-b
    commit id: "Work on B"
    checkout main
    merge feature-b tag: "Deploy"
    
    commit id: "Continue"
```

---

## Advanced Topics

### 1. Interactive Rebase

Interactive rebase allows you to modify commit history.

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#8B5CF6','primaryTextColor':'#fff','primaryBorderColor':'#7C3AED'}}}%%
graph LR
    subgraph Before["Before Rebase"]
        style Before fill:#FEE2E2,stroke:#EF4444,color:#7F1D1D
        A1[Commit A]
        style A1 fill:#EF4444,stroke:#DC2626,color:#fff
        B1[Commit B]
        style B1 fill:#F59E0B,stroke:#D97706,color:#fff
        C1[Commit C<br/>typo fix]
        style C1 fill:#F59E0B,stroke:#D97706,color:#fff
        D1[Commit D]
        style D1 fill:#10B981,stroke:#059669,color:#fff
        E1[Commit E<br/>typo fix]
        style E1 fill:#10B981,stroke:#059669,color:#fff
        
        A1 --> B1 --> C1 --> D1 --> E1
    end
    
    subgraph After["After Interactive Rebase"]
        style After fill:#D1FAE5,stroke:#10B981,color:#064E3B
        A2[Commit A]
        style A2 fill:#EF4444,stroke:#DC2626,color:#fff
        B2[Commit B<br/>squashed with C]
        style B2 fill:#F59E0B,stroke:#D97706,color:#fff
        D2[Commit D<br/>squashed with E]
        style D2 fill:#10B981,stroke:#059669,color:#fff
        
        A2 --> B2 --> D2
    end
```

**Commands:**
```bash
# Interactive rebase last 5 commits
git rebase -i HEAD~5

# Options in interactive mode:
# pick   - use commit
# reword - use commit, edit message
# edit   - use commit, stop for amending
# squash - meld into previous commit
# fixup  - like squash, discard message
# drop   - remove commit
```

### 2. Cherry-Pick

Copy specific commits from one branch to another.

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#EC4899','primaryTextColor':'#fff','primaryBorderColor':'#DB2777'}}}%%
gitGraph
    commit id: "A"
    commit id: "B"
    branch feature
    checkout feature
    commit id: "C"
    commit id: "D (bug fix)" type: HIGHLIGHT tag: "cherry-pick this"
    commit id: "E"
    checkout main
    commit id: "F"
    cherry-pick id: "D (bug fix)"
    commit id: "G"
```

**Commands:**
```bash
# Cherry-pick specific commit
git cherry-pick <commit-hash>

# Cherry-pick multiple commits
git cherry-pick <hash1> <hash2> <hash3>

# Cherry-pick range
git cherry-pick <start-hash>..<end-hash>

# Cherry-pick without committing
git cherry-pick -n <commit-hash>
```

### 3. Reflog - Your Safety Net

Reflog tracks all HEAD movements, allowing recovery of "lost" commits.

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#06B6D4','primaryTextColor':'#fff','primaryBorderColor':'#0891B2'}}}%%
graph TD
    A[Accidental Reset<br/>Lost Commits]
    style A fill:#EF4444,stroke:#DC2626,color:#fff
    
    B[git reflog]
    style B fill:#F59E0B,stroke:#D97706,color:#fff
    
    C[Find Lost Commit Hash]
    style C fill:#3B82F6,stroke:#2563EB,color:#fff
    
    D[git reset --hard hash]
    style D fill:#8B5CF6,stroke:#7C3AED,color:#fff
    
    E[Commits Recovered!]
    style E fill:#10B981,stroke:#059669,color:#fff
    
    A --> B --> C --> D --> E
```

**Commands:**
```bash
# View reflog
git reflog

# Recover lost commit
git reset --hard HEAD@{2}

# Recover deleted branch
git checkout -b recovered-branch <commit-hash>

# See reflog for specific branch
git reflog show feature-branch
```

### 4. Git Bisect - Binary Search for Bugs

Find which commit introduced a bug using binary search.

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#F59E0B','primaryTextColor':'#fff','primaryBorderColor':'#D97706'}}}%%
graph TD
    Start[Start Bisect]
    style Start fill:#3B82F6,stroke:#2563EB,color:#fff
    
    Good[Mark Good Commit<br/>git bisect good]
    style Good fill:#10B981,stroke:#059669,color:#fff
    
    Bad[Mark Bad Commit<br/>git bisect bad]
    style Bad fill:#EF4444,stroke:#DC2626,color:#fff
    
    Test{Test Current<br/>Commit}
    style Test fill:#F59E0B,stroke:#D97706,color:#fff
    
    MarkGood[git bisect good]
    style MarkGood fill:#10B981,stroke:#059669,color:#fff
    
    MarkBad[git bisect bad]
    style MarkBad fill:#EF4444,stroke:#DC2626,color:#fff
    
    Found[Found!<br/>First Bad Commit]
    style Found fill:#8B5CF6,stroke:#7C3AED,color:#fff
    
    Start --> Good
    Good --> Bad
    Bad --> Test
    Test -->|Works| MarkGood
    Test -->|Broken| MarkBad
    MarkGood --> Test
    MarkBad --> Test
    Test -->|No more commits| Found
```

**Commands:**
```bash
# Start bisect
git bisect start

# Mark current commit as bad
git bisect bad

# Mark known good commit
git bisect good <commit-hash>

# Git will checkout middle commit - test it
# Then mark as good or bad
git bisect good   # or git bisect bad

# When found, see the problematic commit
git bisect reset  # return to original state
```

### 5. Submodules

Include other Git repositories within your repository.

```bash
# Add submodule
git submodule add <repository-url> <path>

# Clone repository with submodules
git clone --recursive <repository-url>

# Initialize submodules after clone
git submodule init
git submodule update

# Update all submodules
git submodule update --remote

# Remove submodule
git submodule deinit <path>
git rm <path>
```

### 6. Git Worktree

Work on multiple branches simultaneously without stashing.

```bash
# Create new worktree
git worktree add <path> <branch>

# List worktrees
git worktree list

# Remove worktree
git worktree remove <path>

# Example: work on hotfix while developing feature
git worktree add ../hotfix-worktree hotfix/critical-bug
cd ../hotfix-worktree
# Work on hotfix while feature branch remains in original location
```

### 7. Git Hooks

Automate actions at various points in Git workflow.

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#8B5CF6','primaryTextColor':'#fff','primaryBorderColor':'#7C3AED'}}}%%
graph LR
    subgraph Client["Client-Side Hooks"]
        style Client fill:#F3E8FF,stroke:#8B5CF6,color:#581C87
        A[pre-commit]
        style A fill:#EC4899,stroke:#DB2777,color:#fff
        B[prepare-commit-msg]
        style B fill:#F59E0B,stroke:#D97706,color:#fff
        C[commit-msg]
        style C fill:#10B981,stroke:#059669,color:#fff
        D[post-commit]
        style D fill:#3B82F6,stroke:#2563EB,color:#fff
        E[pre-push]
        style E fill:#8B5CF6,stroke:#7C3AED,color:#fff
    end
    
    subgraph Server["Server-Side Hooks"]
        style Server fill:#FEE2E2,stroke:#EF4444,color:#7F1D1D
        F[pre-receive]
        style F fill:#EF4444,stroke:#DC2626,color:#fff
        G[update]
        style G fill:#F59E0B,stroke:#D97706,color:#fff
        H[post-receive]
        style H fill:#10B981,stroke:#059669,color:#fff
    end
```

**Example pre-commit hook:**
```bash
#!/bin/sh
# .git/hooks/pre-commit

# Run linter
npm run lint
if [ $? -ne 0 ]; then
    echo "Linting failed. Commit aborted."
    exit 1
fi

# Run tests
npm test
if [ $? -ne 0 ]; then
    echo "Tests failed. Commit aborted."
    exit 1
fi
```

### 8. Advanced Merge Strategies

```bash
# Recursive (default) - three-way merge
git merge feature-branch

# Ours - keep our changes in conflicts
git merge -X ours feature-branch

# Theirs - prefer their changes in conflicts
git merge -X theirs feature-branch

# No fast-forward - always create merge commit
git merge --no-ff feature-branch

# Squash - combine all commits into one
git merge --squash feature-branch

# Octopus - merge multiple branches at once
git merge branch1 branch2 branch3
```

### 9. Git Stash Advanced

```bash
# Stash with message
git stash save "WIP: working on feature X"

# Stash including untracked files
git stash -u

# Stash including ignored files
git stash -a

# List stashes with details
git stash list

# Apply specific stash
git stash apply stash@{2}

# Apply and drop stash
git stash pop stash@{1}

# Create branch from stash
git stash branch new-branch-name stash@{0}

# Show stash content
git stash show -p stash@{0}

# Drop specific stash
git stash drop stash@{1}

# Clear all stashes
git stash clear
```

### 10. Git Filter-Branch & BFG

Remove sensitive data or large files from history.

```bash
# Remove file from all commits
git filter-branch --tree-filter 'rm -f passwords.txt' HEAD

# Remove file from index only
git filter-branch --index-filter 'git rm --cached --ignore-unmatch passwords.txt' HEAD

# Using BFG (faster alternative)
# Download BFG from https://rtyley.github.io/bfg-repo-cleaner/
java -jar bfg.jar --delete-files passwords.txt
java -jar bfg.jar --strip-blobs-bigger-than 50M
git reflog expire --expire=now --all
git gc --prune=now --aggressive
```

---

## Best Practices

### Commit Message Guidelines

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#3B82F6','primaryTextColor':'#fff','primaryBorderColor':'#2563EB'}}}%%
graph TD
    A[Good Commit Message]
    style A fill:#3B82F6,stroke:#2563EB,color:#fff
    
    B[Subject Line<br/>50 chars max]
    style B fill:#10B981,stroke:#059669,color:#fff
    
    C[Blank Line]
    style C fill:#6B7280,stroke:#4B5563,color:#fff
    
    D[Body<br/>Wrap at 72 chars<br/>Explain what and why]
    style D fill:#F59E0B,stroke:#D97706,color:#fff
    
    E[Footer<br/>References, Breaking Changes]
    style E fill:#8B5CF6,stroke:#7C3AED,color:#fff
    
    A --> B --> C --> D --> E
```

**Format:**
```
type(scope): subject line (imperative mood)

Detailed explanation of what changed and why.
Wrap at 72 characters per line.

BREAKING CHANGE: description of breaking change
Fixes: #123
Refs: #456
```

**Types:**
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation
- `style`: Formatting, missing semicolons
- `refactor`: Code restructuring
- `test`: Adding tests
- `chore`: Maintenance

**Examples:**

✅ **Good:**
```
feat(auth): add OAuth2 login support

Implemented OAuth2 authentication flow using GitHub
provider. Users can now login with their GitHub accounts
instead of creating new credentials.

Closes: #234
```

❌ **Bad:**
```
fixed stuff
```

### Branch Naming Conventions

```
feature/user-authentication
feature/payment-integration
bugfix/login-error
bugfix/navbar-responsive
hotfix/critical-security-patch
release/v1.2.0
docs/api-documentation
refactor/database-layer
```

### Pull Request Best Practices

1. **Keep PRs Small** - Under 400 lines of code
2. **Single Responsibility** - One feature/fix per PR
3. **Descriptive Title** - Clear and concise
4. **Detailed Description** - What, why, how
5. **Link Issues** - Reference related tickets
6. **Add Screenshots** - For UI changes
7. **Request Specific Reviewers** - People familiar with code
8. **Respond to Comments** - Engage with feedback

---

## Common Scenarios

### Undo Commits

```mermaid
%%{init: {'theme':'base', 'themeVariables': { 'primaryColor':'#EF4444','primaryTextColor':'#fff','primaryBorderColor':'#DC2626'}}}%%
graph TD
    A{What to Undo?}
    style A fill:#F59E0B,stroke:#D97706,color:#fff
    
    B[Working Directory Changes]
    style B fill:#3B82F6,stroke:#2563EB,color:#fff
    
    C[Staged Changes]
    style C fill:#8B5CF6,stroke:#7C3AED,color:#fff
    
    D[Last Commit<br/>Not Pushed]
    style D fill:#EC4899,stroke:#DB2777,color:#fff
    
    E[Pushed Commit<br/>Public History]
    style E fill:#EF4444,stroke:#DC2626,color:#fff
    
    F[git restore file]
    style F fill:#10B981,stroke:#059669,color:#fff
    
    G[git restore --staged file]
    style G fill:#10B981,stroke:#059669,color:#fff
    
    H[git reset --soft HEAD~1]
    style H fill:#10B981,stroke:#059669,color:#fff
    
    I[git revert commit-hash]
    style I fill:#10B981,stroke:#059669,color:#fff
    
    A --> B
    A --> C
    A --> D
    A --> E
    B --> F
    C --> G
    D --> H
    E --> I
```

### Resolve Merge Conflicts

```bash
# When conflict occurs
# 1. Open conflicted files
# 2. Look for conflict markers:
<<<<<<< HEAD
Your changes
=======
Their changes
>>>>>>> branch-name

# 3. Edit file to resolve
# 4. Remove conflict markers
# 5. Stage resolved files
git add <file>

# 6. Complete merge
git commit

# Or abort merge
git merge --abort

# Use merge tool
git mergetool
```

### Sync Fork with Upstream

```bash
# Add upstream remote (once)
git remote add upstream <original-repo-url>

# Fetch upstream changes
git fetch upstream

# Merge upstream main into your main
git checkout main
git merge upstream/main

# Push to your fork
git push origin main
```

### Fix Last Commit

```bash
# Fix commit message
git commit --amend -m "New message"

# Add forgotten files
git add forgotten-file.txt
git commit --amend --no-edit

# Change author
git commit --amend --author="Name <email@example.com>"
```

### Clean Up Repository

```bash
# Remove untracked files (dry run)
git clean -n

# Remove untracked files
git clean -f

# Remove untracked directories
git clean -fd

# Remove ignored files too
git clean -fdx

# Prune remote branches
git remote prune origin

# Delete merged local branches
git branch --merged | grep -v "\*" | xargs -n 1 git branch -d
```

---

## Quick Reference Card

### Essential Commands

| Command | Description |
|---------|-------------|
| `git init` | Initialize repository |
| `git clone <url>` | Clone repository |
| `git status` | Check status |
| `git add <file>` | Stage changes |
| `git commit -m "msg"` | Commit changes |
| `git push` | Push to remote |
| `git pull` | Pull from remote |
| `git branch` | List branches |
| `git checkout -b <name>` | Create and switch branch |
| `git merge <branch>` | Merge branch |
| `git log --oneline` | View history |
| `git diff` | Show changes |

### Emergency Commands

| Situation | Command |
|-----------|---------|
| Undo working directory changes | `git restore <file>` |
| Unstage file | `git restore --staged <file>` |
| Undo last commit (keep changes) | `git reset --soft HEAD~1` |
| Undo last commit (discard changes) | `git reset --hard HEAD~1` |
| Revert public commit | `git revert <commit>` |
| Recover deleted commit | `git reflog` then `git checkout <hash>` |
| Abort merge | `git merge --abort` |
| Abort rebase | `git rebase --abort` |

---

## Additional Resources

### Configuration

```bash
# Set username and email
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"

# Set default editor
git config --global core.editor "code --wait"

# Enable colors
git config --global color.ui auto

# Set default branch name
git config --global init.defaultBranch main

# Aliases
git config --global alias.co checkout
git config --global alias.br branch
git config --global alias.ci commit
git config --global alias.st status
git config --global alias.lg "log --oneline --graph --all"
```

### .gitignore Patterns

```bash
# Ignore all .log files
*.log

# Ignore node_modules in any directory
node_modules/

# Ignore files in specific directory
/build/

# Ignore all files in any directory named temp
**/temp/

# Exception: don't ignore this file
!important.log

# Ignore all .txt files in doc/ directory but not subdirectories
doc/*.txt

# Ignore .env files
.env
.env.local
.env.*.local
```

---

**Last Updated:** December 2025

**Version:** 1.0.0

---

*Remember: Git is a powerful tool. With great power comes great responsibility. Always test commands on a backup branch first if unsure.*

