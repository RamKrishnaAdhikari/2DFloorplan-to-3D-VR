# Architecture Decision Log (ADL)
This directory contains the Architecture Decision Records (ADRs) for the **Floor Plan to VR Experience** project. Collectively, these ADRs form our Architecture Decision Log (ADL).

## About This Log
- Each file in this directory documents a significant design or technology decision made during the project, including the reasoning, alternatives considered, and implications.
- The ADL helps future maintainers, students, and reviewers understand *why* things were done a certain way—supporting both project transparency and grading.
- For more on the ADR process, see [Michael Nygard's ADR guide](https://cognitect.com/blog/2011/11/15/documenting-architecture-decisions.html).

## Index
Please list new ADRs here, using the filename format: `NNNN-title.md` (e.g., `0001-db-emulation.md`).

| ADR Filename                           | Summary               | Status       | Date    |
| -------------------------------------- | --------------------- | ------------ | ------- |
| [0001-ai-ml.md](0001-ai-ml.md)     | AI Model Choice   | `Accepted`   | 2026-05 |
| [0002-3d.md](0002-3d.md)     | 3D Technology Choice   | `Accepted`   | 2026-05 |
| [0003-client-server.md](0003-client-server.md)     | API Technology Choice   | `Accepted`   | 2026-05 |
| [0004-file-exchange-format.md](0004-file-exchange-format.md)     | File Exchange Format Choice   | `Accepted`   | 2026-05 |
| [0005-db.md](0005-db.md)     | Database Choice   | `Accepted`   | 2026-05 |

## How to contribute
- When a significant architectural or technical decision is made, create a new ADR in this folder.
- Use the provided ADR template ([`template.md`](template.md)) for consistency.
- Name your file following the format: `NNNN-title.md` (e.g., `0001-db-emulation.md`).
- Update the index table above with your ADR.

## Related Documentation

- [../architecture/architecture.md](../architecture/architecture.md) — how these decisions show
  up in the current system design