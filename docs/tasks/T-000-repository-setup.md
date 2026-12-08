# T-000 — Repository setup

## Status
✅ Done

## Goal
Initialize the Git repository, create the base folder structure, and establish the
foundational documents (README, CONVENTIONS, ROADMAP, .gitignore) that every subsequent
task depends on.

## Context
This is the first task. Nothing exists yet except an empty folder.

## Prerequisites
- [x] Git is installed.
- [x] A GitHub repository has been created (https://github.com/AliAeini/miniOrder).

## Implementation steps
1. `git init` in the project root.
2. Create folder structure: `docs/tasks`, `docs/decisions`, `tests/`, `.github/workflows/`.
3. Create empty placeholders for `README.md`, `CONVENTIONS.md`, `ROADMAP.md`, `.gitignore`,
   `Dockerfile`, `docker-compose.yml`.
4. Write the content of `README.md`, `CONVENTIONS.md`, `ROADMAP.md`, `.gitignore`.
5. Create `docs/tasks/_TEMPLATE.md` as the template for all future task files.
6. Commit with `chore: initialize repository with project structure and documentation`.
7. Push to GitHub.

## Acceptance criteria
- [x] All folders and placeholder files exist.
- [x] `README.md`, `CONVENTIONS.md`, `ROADMAP.md`, `.gitignore` are fully written.
- [x] `_TEMPLATE.md` exists.
- [x] First commit is pushed to `origin/main`.
- [x] `git log --oneline` shows the initial commit.

## Architectural decisions
- **Why a docs/tasks folder?** To enforce the "spec before code" workflow: every task is
  defined in Markdown before any implementation begins.
- **Why Conventional Commits?** To keep history readable and to enable automated changelog
  generation later if needed.

## Outcome
- Repository initialized with full folder structure.
- Foundational documents (README, CONVENTIONS, ROADMAP) written.
- Initial commit `fd2553e` pushed to `https://github.com/AliAeini/miniOrder`.