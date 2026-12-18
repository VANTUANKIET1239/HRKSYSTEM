---
name: hrk-hero-creation
description: Design or implement a new HRK GAME hero from a reference image and a brief or Jira work item. Use for hero appearance and artwork, skill design, backend effects, frontend VFX, SQL seeding, and tested delivery.
---

# Create an HRK hero

Use [the HRK engineering rules](../../../AGENTS.md) and the closest implemented hero for the requested class, rarity, and mechanics. Treat a Jira issue as requirements and design context, not as permission to publish Git changes or target a database.

## Intake and design

1. Read the brief and inspect the reference image. If the user gave a Jira key or URL, retrieve the description, acceptance criteria, and relevant attachments with the available Jira tools. If the image is unavailable, continue with the kit and written appearance concept where possible; do not present generated art as based on a reference you could not inspect.
2. Turn the idea into one spec: hero name and asset slug, class, faction, rarity, combat role, strengths and weaknesses, reference details to keep or change, and a balanced kit. For each skill, identify a stable skill ID, trigger, cost, targets, effect order, damage school, scaling, chances, duration, stack rules, and intended battle events as applicable. Compare with existing heroes at the same rarity. Pick reasonable values when the brief delegates balance. Match the existing [character brief layout](../../../prompt/characters) for written appearance and skill specs.
3. A concept or suggestion request ends with the brief and skill ideas; do not generate assets, change code, or write data unless the requested scope includes it. For a request to implement the hero, carry the brief through the remaining steps without a separate design checkpoint unless the user asks for one or a material design choice cannot be inferred.

## Implement the hero

- **Appearance:** Use the available image-generation/editing tool with the requested reference for new raster art. Follow the [asset guide](../../../docs/game-image-assets.md) for the hero image, icons, and any VFX art the actual UI needs. Use canonical asset keys and real alpha where needed. Leave the original image untouched and do not commit it unless the user includes it in the deliverables. Preview generated assets in their expected crop and silhouette before considering art complete.
- **Combat:** Follow the [hero skill rules](../../../prompt/hero_skill_handler_rules.md), checking current code rather than assuming older hero briefs accurately describe available effects. Start with [DefaultSkillHandler](../../../Services/HRKGAME/GAME.Domain/Battle/Skills/DefaultSkillHandler.cs), shared effects, and target selectors. If data cannot express a requested mechanic, add the smallest reusable capability or a skill-specific orchestrator registered through [SkillHandlerRegistry](../../../Services/HRKGAME/GAME.Domain/Battle/Skills/SkillHandlerRegistry.cs). Keep balance values in data; use the existing combat executor and seeded randomness. Do not branch on a hero's display name in the battle engine.
- **Frontend:** Render backend outcomes; do not calculate damage or status effects in Angular. Reuse the [animation registry](../../../HrkUi/src/app/dcs-game/src/app/core/battle-animation/skill-animation-registry.ts) and [battle VFX registry](../../../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/battle-skill-vfx.registry.ts). Use shared animation when it fits. Add dedicated VFX only where the design requires it. Keep skill descriptions, identifiers, assets, and battle events aligned.
- **Database:** Add a scoped, rerunnable migration under [GAME SQL scripts](../../../Services/HRKGAME/GAME.Infrastructure/Data/Scripts). Preserve existing records and referential integrity, resolve lookup IDs from data, and use Unicode for localized text. Inspect the live schema/model before using a hero slug as a database key: [HrkHeroTemplate](../../../Services/HRKGAME/GAME.Domain/Entities/HrkHeroTemplate.cs) does not currently have a `Code` property. Use a precise, collision-checked match consistent with the schema and stable skill IDs. Do not add the hero to recruitment pools, starter grants, or existing player inventories unless requested.

## Verify and deliver

Follow [test, database, and Git delivery](./references/verify-and-deliver.md) for implementation runs. Apply and rerun the migration against a disposable database, then check the catalog, battle behavior, and UI. When a required dependency is unavailable, finish the independent work and report what could not be verified. Commit and push only when requested by the run and its required checks passed. Report the final hero and skills, assets, migration and target, test results, and any commits or branches that were actually published.
