# Create an HRK hero from a reference

Attach the reference image or point to an accessible file or Jira attachment. Paste the brief below into chat. To invoke the skill directly, select `/hrk-hero-creation` in Copilot or `$hrk-hero-creation` in Codex. The [skill definition](../../.agents/skills/hrk-hero-creation/SKILL.md) is the source of truth for the workflow.

```text
Use hrk-hero-creation to create a new HRK GAME hero.

Reference image: <attached image, file, or Jira attachment>
Hero idea: <personality, theme, combat role, or Jira issue key>
Keep from the image: <features, outfit, or visual motifs>
Suggested skills: <ideas, or ask the agent to propose and balance them>
Constraints: <rarity, faction, must-have mechanics, or leave to the agent>

Implement the hero, including artwork, the skill kit, backend data/effects,
and frontend presentation. Use the repo rules and reuse existing mechanics
where they fit. Validate the rerunnable migration in a disposable SQL Server
database and verify the hero in the catalog and battle.

Delivery: <leave changes for review | commit after required tests pass |
commit and push to feature branches after required tests pass>
Database: disposable test database only.
```

For a design-only run, replace the implementation instructions with: **“Produce the appearance brief and proposed skill kit only. Do not edit code, write database records, or commit.”**
