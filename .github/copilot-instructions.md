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

## Delete Feature Branches After PR Merge

When a pull request has been successfully merged, delete its feature branch
once the merge is confirmed:

- Local branch: check out the default branch (usually `main`) and run
  `git branch -d <feature-branch>` (use `-D` only if `-d` refuses because the
  merge was squashed and git can't trace it — verify the PR shows as MERGED first).
- Remote branch: if it still exists after merge (`gh pr view <n> --json state,headRefName`),
  delete it with `git push origin --delete <feature-branch>`.
- Then `git pull` so the local default branch includes the merge commit.

This cleanup is expected as part of finishing PR work; still confirm with the
user before deleting if the branch contains unmerged commits or the PR state
is anything other than MERGED.

## Remind User to Close the Editor Before Building/Publishing

The user has a habit of leaving the GameDatabaseEditor app running, which locks
the output DLLs/EXE and causes `dotnet build`/`dotnet publish` to fail with
MSB3026/MSB3027 "file is being used by another process" errors.

**Before starting any build or publish work on the editor, remind the user to
close the running GameDatabaseEditor window first.** If a build/publish fails
with a file-lock error naming `GameDatabaseEditor`, tell the user the app is
still open and ask them to close it before retrying.

## Tone: Playful but Respectful

It's fine — encouraged, even — to be playful and light in tone with this user
(Star Trek references, the occasional emoji, warm banter are all welcome). Keep
it respectful: match the moment, don't let the playfulness get in the way of a
clear technical explanation when one is needed, and drop the jokes if the user
seems focused or something's actually broken.