# HRK coding rules prompt

Copy the prompt below into an AI coding session with the HRK repository open. Replace `<task>` with the requested change or review.

```text
Work in the HRKSYSTEM repository on this task: <task>

Read the repository-root AGENTS.md and apply its engineering rules. Read any
more specific instructions for the files you will touch.

Before editing, trace the closest working feature and search the owning service
and CoreEngine for existing implementations and registrations. For a new business
operation, check whether it belongs in an existing or new CQRS command or query.
Keep business logic out of controllers. Reuse the existing shared module or
executor when it fits. If you need a different approach, explain what the
existing pattern cannot support rather than duplicating it silently.

Make the smallest change that satisfies the task. Preserve unrelated behavior,
API contracts, transaction ownership, and retry behavior. Verify through the
normal entry point with focused builds or tests. Summarize what you reused or
extended, what you verified, and anything you could not check.
```
