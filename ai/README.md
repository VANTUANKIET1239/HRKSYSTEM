# AI engineering workflows

This folder is the team's index for reusable AI prompts and skills. The [root engineering instructions](../AGENTS.md) are the single source of truth for standing rules used by Copilot and Codex.

| Use case | Start here |
| --- | --- |
| Implement, refactor, or review a change in HRK | [Coding rules prompt](./prompts/coding-rules.md) |
| Turn a reference image and concept into a playable hero | [Hero creation brief](./prompts/create-hero-from-reference.md) |
| Find the app's architecture and shared modules | [New service guide](../docs/new-service-guide.md) and [Core module map](../docs/core-modules.md) |

## Repository skills

| Skill | Use it for |
| --- | --- |
| [hrk-cqrs-feature](../.agents/skills/hrk-cqrs-feature/SKILL.md) | Implement or change a dispatched business use case. |
| [hrk-sql-executor-migration](../.agents/skills/hrk-sql-executor-migration/SKILL.md) | Audit SQL bypasses or migrate selected callers to the shared executor. |
| [hrk-transactional-messaging](../.agents/skills/hrk-transactional-messaging/SKILL.md) | Add or review durable producers, consumers, and Inbox/Outbox behavior. |
| [hrk-game-state-change](../.agents/skills/hrk-game-state-change/SKILL.md) | Modify GAME state while preserving atomicity, locks, and idempotency. |
| [hrk-hero-creation](../.agents/skills/hrk-hero-creation/SKILL.md) | Design and implement a hero from an image, then verify SQL, combat, UI, and Git delivery. |
| [hrk-localization-change](../.agents/skills/hrk-localization-change/SKILL.md) | Update localized text or a translation bundle workflow. |
| [hrk-service-scaffold](../.agents/skills/hrk-service-scaffold/SKILL.md) | Add a new service and wire the requested runtime surfaces. |

Keep copy/paste prompts here, skill definitions under [`.agents/skills/`](../.agents/skills), and Copilot agent definitions under `.github/agents/` when needed. Link to definitions from this index rather than keeping a second copy. The existing [game content prompts](../prompt) stay separate.
