# Onboarding Guide

Welcome to the project. This guide walks through everything a new developer should do in their
first days, and links to the rest of the documentation for deeper detail.

## 1. Understand the Project

Before writing any code, get a high-level picture of what the system does and how it's
structured:

- [../architecture/architecture.md](../architecture/architecture.md) — what the project is and
  why it's split into three parts
- [../architecture/system-overview.md](../architecture/system-overview.md) — what each part does
- [../components/unity.md](../components/unity.md), [../components/frontend.md](../components/frontend.md),
  [../components/backend.md](../components/backend.md) — how each part is internally organized

## 2. Set Up Your Environment

Follow [setup.md](setup.md) to install the required software and get the Backend, Frontend, and
Unity Project running locally. Then use [build.md](build.md) to confirm you can run and (if
needed) build each component.

**Checklist:**

- [ ] Git and Git LFS installed
- [ ] Unity Hub + Editor `6000.3.14f1` installed
- [ ] Python 3.12 installed
- [ ] Repository cloned, relevant branches checked out
- [ ] Backend runs locally (`flask --app main run --debug`)
- [ ] A sample floorplan image successfully processed through the Frontend
- [ ] Unity Project opens with no compile errors and runs in the Editor

## 3. Learn the Workflow

Read [git-workflow.md](git-workflow.md) to understand:

- Which branch each part of the project lives on
- How to pick up an issue from the issue board
- How to name branches and write commit messages
- How to open a merge request

## 4. Learn the Conventions

Read [coding-guidelines.md](coding-guidelines.md) before making changes, especially:

- The folder structure for the component you'll be working in
- The rule that `Core` and `FPV` (Unity) must stay independent
- The shared JSON schema between the Backend and Unity Project — do not change it on only one
  side

## 5. Your First Task

1. Go to the issue board and find an issue labeled as a good starting point, or ask to be
   assigned one.
2. Move it to **In Progress** and create a feature branch from the correct component branch (see
   [git-workflow.md](git-workflow.md) for the branch mapping).
3. Make your change, following the conventions in [coding-guidelines.md](coding-guidelines.md).
4. Manually verify your change using the relevant checks in
   [../guides/test-report.md](../guides/test-report.md).
5. Open a merge request referencing the issue number, and move the issue to **In Review**.

## Quick Reference

| I want to... | Go to |
|---|---|
| Understand the overall system | [../architecture/architecture.md](../architecture/architecture.md) |
| See how a specific component is built | [../components/](../components/) |
| Install everything and run the project | [setup.md](setup.md) |
| Run or build a specific component | [build.md](build.md) |
| Know which branch to work on | [git-workflow.md](git-workflow.md) |
| Follow naming/style conventions | [coding-guidelines.md](coding-guidelines.md) |
| Check the API contract | [../guides/api-reference.md](../guides/api-reference.md) |
| See known limitations before "fixing" something intentional | [../guides/limitations.md](../guides/limitations.md) |
