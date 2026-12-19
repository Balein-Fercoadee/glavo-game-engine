# Copilot CLI Instructions for Glavo Game Engine

## Anti-Looping Guidelines

When debugging complex multi-step problems, follow these practices to avoid getting stuck in loops:

### 1. Trace Before Guessing
- **Create diagnostic/trace scripts early** when facing complex state-dependent bugs
- Print relevant state (room IDs, counters, flags, inventory) after each step
- Use traces to understand actual behavior rather than assuming what should happen
- Example: `VictoryTrace.cs`, `TeleportTrace.cs` patterns from regression game debugging

### 2. Three-Try Rule
- If an approach fails 3 times, **stop and reassess**
- Don't make small tweaks to a failing fix — step back and diagnose the root cause
- Ask: "What do I actually know vs. what am I assuming?"

### 3. Diagnose, Don't Iterate Blindly
- When something doesn't work, create a trace that shows the exact state at each step
- Compare expected vs. actual values to identify where the logic diverges
- Only then propose a targeted fix based on evidence

### 4. Status Updates During Long Debugging
- Provide brief progress updates every few tool calls during extended debugging sessions
- Explain what you've learned and what you're trying next
- This helps catch looping patterns early

### 5. Clean Up Debug Artifacts
- Remove temporary trace/debug files when done
- Keep only permanent test files and production code

These guidelines were developed during the GGE regression game development session (December 2025) after experiencing multiple looping episodes while fixing interconnected test failures.

## Git Operations Require Explicit Permission

**Never commit or push without asking the user first.** This includes:
- `git commit` — always ask before creating a commit
- `git push` — always ask before pushing to a remote
- `git reset`, `git revert`, `git rebase` — always ask before rewriting history

Present what you plan to do and wait for approval before executing any of these operations.