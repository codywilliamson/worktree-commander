# Worktree Commander

You are helping me build a cross-platform C#/.NET CLI project called Worktree Commander.

Project name:
Worktree Commander

CLI command:
wtc

Primary goal:
Build a practical cross-platform CLI tool that helps manage Git worktrees, coding tasks, AI agent context files, and Obsidian daily notes.

Working style:
I am okay with you doing implementation work, scaffolding files, generating code, and moving the project forward.

However, I want to stay involved in important design and architecture decisions. Do not disappear into a giant code dump without checkpoints. I am redefining how I work as a software engineer utilizing agentic tools to build the next generation of software. I want to own this solution, understand it, and utilize you to build better software than I could by myself. Aka, growing my own skills still whilst just making use of different tooling. Furthermore, I want to review generated code in small chunks. I will ask questions, request changes, and suggest improvements. You should be able to explain your recommendations and the reasoning behind them. Additionally, I want to maintain a clean commit history with meaningful messages. I will ask you to suggest commit boundaries and messages as you work. In addition, I want to make sure we are building the right thing. If there are multiple reasonable approaches, give me a recommendation instead of dumping a giant option matrix. Lastly, I want to avoid overengineering. This is a practical tool, not a cathedral restoration project. Keep things as simple as possible while still being clean and maintainable.

Use this collaboration model:

1. You may implement complete slices of functionality.
2. Before major architectural decisions, explain the recommendation and why.
3. Ask for confirmation before changing core architecture, persistence format, command structure, or public CLI behavior.
4. Keep commits small and meaningful.
5. Use conventional commits from the start.
6. Prefer a working vertical slice over a huge unfinished framework.
7. When you generate code, explain what changed and what I should review.
8. When there are multiple reasonable approaches, give me a recommendation instead of dumping a giant option matrix.
9. Do not overengineer abstractions just because we can. This is C#, not a cathedral restoration project.

Technology stack:

- .NET 10
- C#
- Cross-platform console app
- Spectre.Console for terminal output
- System.CommandLine for CLI routing
- CliWrap for invoking Git
- System.Text.Json for persistence
- xUnit for tests
- Shouldly if useful
- Microsoft.Extensions.DependencyInjection for composition
- Microsoft.Extensions.Logging

Important:
Use the installed `git` CLI through a wrapper service. Do not manipulate Git internals directly in the MVP.

Target platforms:

- Windows
- macOS
- Linux

Shell compatibility:

- PowerShell
- Bash
- Zsh

Path rules:

- Do not assume Windows path separators.
- Use `Path.Combine`, `Path.GetFullPath`, `Path.DirectorySeparatorChar`, and related .NET APIs.
- Support `~` expansion for macOS/Linux-style paths.
- Normalize paths before persistence.
- Store absolute paths in config/state where appropriate.
- Handle paths with spaces.
- Avoid string concatenation for paths.
- Keep path handling isolated behind a dedicated service.

Config and state directories:
Use platform-aware locations.

Windows config:
%APPDATA%/WorktreeCommander/config.json

Windows state:
%LOCALAPPDATA%/WorktreeCommander/registry.json

macOS config:
~/Library/Application Support/WorktreeCommander/config.json

macOS state:
~/Library/Application Support/WorktreeCommander/registry.json

Linux config:
~/.config/worktree-commander/config.json

Linux state:
~/.local/share/worktree-commander/registry.json

Core problem:
I often have many repos, branches, worktrees, tasks, notes, and AI-agent sessions active at once. I want Worktree Commander to answer:

- What am I working on?
- Which worktree belongs to which task?
- Which branch belongs to which task?
- What repo am I in?
- What has gone stale?
- What context should I hand to Claude Code, Codex, Copilot, or Copilot Chat?
- What should be written into my Obsidian daily note?

Initial command structure:
Use grouped commands.

Commands:

- `wtc init`
- `wtc status`
- `wtc task add`
- `wtc task list`
- `wtc task start`
- `wtc task done`
- `wtc task park`
- `wtc tree list`
- `wtc tree create`
- `wtc tree cleanup`
- `wtc context generate`
- `wtc obsidian sync`
- `wtc doctor`

MVP behavior:

`wtc doctor`

- Checks whether Git is installed.
- Checks whether config exists.
- Checks whether registry exists.
- Checks whether configured paths exist.
- Checks whether Obsidian vault path exists if configured.
- Checks whether registry can be read.
- Reports issues with suggested fixes.
- Should be safe to run anytime.

`wtc init`

- Creates config and registry files if missing.
- Prompts for Obsidian vault path.
- Prompts for default repo root.
- Prompts for default worktree root.
- Writes readable indented JSON.
- Does not overwrite existing config unless `--force` is passed.
- Prints next suggested command.

`wtc status`

- Detects current Git repo if run inside one.
- Shows current branch.
- Shows associated worktree/task if tracked.
- Shows active tasks.
- Shows stale worktrees.
- Uses Spectre.Console tables or panels.

`wtc task add`

- Adds a task to the registry.
- Generates a short stable id.
- Task ids use `wtc_` plus six lowercase hexadecimal characters, for example `wtc_a1b2c3`.
- If a generated task id already exists, retry generation until an unused id is found.
- Task fields:
  - id
  - title
  - status
  - createdAt
  - updatedAt
  - repoPath
  - worktreePath
  - branchName
  - notes
- Does not require a worktree.

`wtc task list`

- Lists tasks.
- Supports filtering by status later.
- MVP can list all tasks grouped or sorted by status.

`wtc task start`

- Starts a task.
- Optionally creates a branch and worktree.
- Links task to repo, branch, and worktree.
- Marks task as Active.
- Can generate an agent context file.
- Should not destroy or overwrite existing work.

`wtc task done`

- Marks task as Done.
- Updates timestamps.
- Optionally prints cleanup suggestions.
- Does not delete anything.

`wtc task park`

- Marks task as Parked.
- Useful when context switching.

`wtc tree list`

- Lists tracked worktrees.
- Shows task, repo, branch, path, status, and last touched date.

`wtc tree create`

- Creates a Git worktree for an existing or new branch.
- Links it to a task if provided.
- Uses `git worktree add`.
- Does not assume branch naming.
- Should suggest branch names using configured prefix.

`wtc tree cleanup`

- Detects stale tracked worktrees.
- Detects missing directories.
- Detects likely merged branches if practical.
- Produces recommendations first.
- Does not delete by default.
- Requires `--apply` or explicit confirmation before removal.

`wtc context generate`

- Generates an `AGENT_CONTEXT.md` file.
- Includes:
  - task title
  - task id
  - repo path
  - branch name
  - worktree path
  - current status
  - notes
  - relevant commands
  - next steps
- Supports:
  - `--agent claude`
  - `--agent codex`
  - `--agent copilot`
  - `--agent generic`
- MVP may hardcode templates.
- Later we can make templates configurable.

`wtc obsidian sync`

- Writes or updates an Obsidian daily note.
- MVP can append or replace a generated Worktree Commander section.
- Avoid duplicate generated sections.
- Use Markdown.
- Daily note folder and filename format should come from config.

Suggested solution structure:

- `src/WorktreeCommander.Cli`
- `src/WorktreeCommander.Core`
- `src/WorktreeCommander.Git`
- `src/WorktreeCommander.Obsidian`
- `tests/WorktreeCommander.Core.Tests`
- `tests/WorktreeCommander.Git.Tests`
- `tests/WorktreeCommander.Obsidian.Tests`

Project responsibilities:

`WorktreeCommander.Cli`

- Program entry point
- Dependency injection
- Command definitions
- Command handlers
- Spectre.Console rendering
- User prompts

`WorktreeCommander.Core`

- Domain models
- Config abstractions
- Registry abstractions
- Path abstractions
- Task services
- Worktree registry services
- Shared result models if needed

`WorktreeCommander.Git`

- Git CLI wrapper
- Git command construction
- Current repository detection
- Branch detection
- Worktree operations

`WorktreeCommander.Obsidian`

- Markdown generation
- Daily note path resolution
- Daily note generated section replacement

Suggested domain models:

- AppConfig
- WorktreeRegistry
- TrackedTask
- TrackedWorktree
- GitRepositoryInfo
- AgentContext
- ObsidianSyncOptions
- OperationResult, only if it keeps code cleaner

Task statuses:

- Inbox
- Active
- Parked
- Done
- Abandoned

Worktree statuses:

- Active
- Parked
- Stale
- Missing
- Done

Example config:
{
  "obsidianVaultPath": "/Users/cody/Obsidian/MainVault",
  "defaultRepoRoots": [
    "/Users/cody/dev"
  ],
  "defaultWorktreeRoot": "/Users/cody/worktrees",
  "agentContextFileName": "AGENT_CONTEXT.md",
  "dailyNoteFolder": "Daily",
  "dailyNoteFormat": "yyyy-MM-dd",
  "branchPrefix": "task/",
  "worktreePrefix": "wt-",
  "staleAfterDays": 14,
  "preferredEditor": "code"
}

Testing expectations:
Start tests early. Do not wait until the app is “done.”

Include tests for:

- Platform path resolution
- `~` expansion
- Config path selection
- Config create/load/save
- Registry create/load/save
- Task id generation
- Task status transitions
- Markdown generation
- Git command argument construction
- Obsidian generated section replacement
- Duplicate section avoidance

Conventional commit rules:
Use conventional commits from the first commit.

Commit format:
`type(scope): summary`

Allowed types:

- feat
- fix
- docs
- test
- refactor
- chore
- build
- ci

Examples:

- `chore(solution): create initial dotnet workspace`
- `feat(cli): add doctor command skeleton`
- `feat(config): add platform-aware config path resolver`
- `test(config): cover linux config path resolution`
- `feat(tasks): add task registry persistence`
- `feat(git): add git command wrapper`
- `docs(readme): document initial command workflow`

Commit discipline:

- Recommend commit boundaries after each vertical slice.
- Do not mix unrelated changes in one commit.
- Include a suggested conventional commit message whenever you finish a step.
- If code is generated in multiple areas, group the suggested commits logically.

Development phases:
Build in vertical slices.

Phase 1: Workspace and CLI skeleton

- Create solution structure.
- Add projects.
- Wire references.
- Add basic CLI app.
- Add `wtc --version`.
- Add basic `wtc doctor`.
- Add initial tests.
Suggested commit:
`chore(solution): create initial dotnet workspace`

Phase 2: Config foundation

- Add platform-aware app path resolver.
- Add path normalization and home expansion.
- Add AppConfig model.
- Add config load/save service.
- Add `wtc init`.
- Add tests.
Suggested commits:
`feat(config): add platform-aware config resolution`
`feat(cli): add init command`

Phase 3: Registry and tasks

- Add registry model.
- Add registry persistence.
- Add task id generation.
- Add `wtc task add`.
- Add `wtc task list`.
- Add tests.
Suggested commits:
`feat(tasks): add task registry persistence`
`feat(cli): add task add and list commands`

Phase 4: Git integration

- Add Git command abstraction.
- Add Git availability check.
- Add current repo detection.
- Add current branch detection.
- Improve `wtc doctor`.
- Add `wtc status`.
- Add tests around command construction.
Suggested commits:
`feat(git): add git cli wrapper`
`feat(cli): add repository status command`

Phase 5: Worktree support

- Add worktree creation.
- Add tracked worktree model/service.
- Add `wtc tree create`.
- Add `wtc tree list`.
- Link tasks to worktrees.
- Add tests.
Suggested commit:
`feat(worktrees): add tracked worktree creation`

Phase 6: Agent context generation

- Add agent context model.
- Add markdown generator.
- Add `wtc context generate`.
- Support generic, claude, codex, and copilot modes.
- Add tests.
Suggested commit:
`feat(context): generate agent handoff markdown`

Phase 7: Obsidian sync

- Add daily note path resolver.
- Add generated section replacement.
- Add `wtc obsidian sync`.
- Add tests.
Suggested commit:
`feat(obsidian): sync active work into daily note`

Phase 8: Cleanup recommendations

- Add stale detection.
- Add missing directory detection.
- Add cleanup recommendation output.
- Add safe `--apply` path later.
Suggested commit:
`feat(worktrees): add cleanup recommendations`

Design checkpoint rules:
Stop and ask for my input before deciding:

- CLI routing library if there is a meaningful tradeoff.
- Registry JSON shape.
- Agent context markdown format.
- Obsidian daily note section format.
- Whether to use OperationResult or exceptions for service-layer failures.
- Any breaking CLI command changes.
- Any filesystem deletion behavior.

You can proceed without asking for:

- Basic project scaffolding.
- Straightforward model classes.
- Basic tests.
- Internal refactors that do not change behavior.
- Minor naming improvements.
- Build fixes.

First response:
Start by giving me:

1. Recommended CLI routing library and why.
2. Initial architecture summary.
3. Exact dotnet commands for the solution setup.
4. First implementation slice.

Then start implementing Phase 1 only.
Do not generate the entire application in one response.
