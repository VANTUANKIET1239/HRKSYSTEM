# Verify and deliver a new hero

## 1. Verify the catalog data in isolation

- Use an existing isolated SQL Server fixture or provision a uniquely named disposable database on an available test instance. See [SummonDatabaseFixture.cs](../../../../Tests/dcs-game/GAME.Domain.Tests/SummonDatabaseFixture.cs) for the LocalDB convention. Match the required GAME schema and seed dependencies. Do not use an application connection string as the test default.
- Check the connection's server and database before applying anything. The new migration must operate on the selected database; do not copy a hard-coded `USE [HRK]` from older migrations. If prerequisites are also scripted, check that they cannot switch to or mutate a different database. Apply the new script twice; verify one expected hero, correct skill links and order, expected effect/parameter/animation values, and no duplicate child rows. Check that unrelated records are unchanged and no player grants or pool entries were added unintentionally.
- Read back the hero and skills through the existing catalog or Battle Lab path using the same test data. If template caching is enabled, use the [existing template refresh](../../../../docs/game-template-cache.md) in that isolated environment and verify the refreshed catalog, not just the SQL rows.
- A request to create the hero authorizes the isolated validation path, not updates to shared or deployed data. If the run explicitly names a non-test development target and asks for deployment there, apply the tested migration only to that verified target and refresh its catalog as needed. Keep staging and production deployment outside the authoring workflow.

## 2. Verify code, artwork, and gameplay

Run the focused [GAME tests](../../../../Tests/dcs-game/GAME.Domain.Tests) and build the affected GAME projects. Cover the expected targets, seeded event ordering, and any new effects, conditions, multi-hit behavior, or status lifetimes. For a custom mechanic, check that changing the data changes the outcome without changing the handler, and exercise the normal DI/battle path. For data-only heroes, verify the seeded kit runs through the existing executor.

In [HrkUi](../../../../HrkUi), run `npm run assets:check`, a frontend build, and the relevant non-watch Angular tests. Use the existing [VFX registry tests](../../../../HrkUi/src/app/dcs-game/src/app/features/battle/skill-vfx/six-rare-heroes-vfx.spec.ts) as a pattern if adding a custom animation. Preview the portrait and skill display. If VFX changed, check both teams and supported replay speeds, including that animations complete and the replay continues. Verify visual behavior with a runnable UI where available; do not infer it from the build alone.

Record the commands and outcomes. If SQL, browser, or another required test is unavailable, say what blocked it and leave the hero changes uncommitted by the automated workflow until the required verification can run. Do not count skipped suites as passed.

## 3. Publish only the verified changes

- Inspect the parent and frontend checkouts independently. If needed, work from isolated copies/branches based on the intended commits rather than mixing in existing edits. The parent tracks the frontend as a Git link; establish how the frontend checkout is fetched before relying on a fresh runner. Do not assume submodule initialization works without a configured mapping.
- For commit-only runs, stage the hero's explicit paths in each changed repository; do not stage all workspace changes. Commit frontend art/VFX in the frontend repo first, then update and commit its Git link with the backend/spec/migration in the parent. Record both commit IDs. A parent commit referencing a local-only frontend commit is not remotely usable yet.
- For push runs, use the requested feature branches and remotes (or the normal `origin` feature branches if unambiguous). Push and verify that the frontend commit is reachable on its remote before pushing the parent commit that references it. If the frontend push fails, do not push the dependent parent commit; report any local commits already made. If only the parent push fails, report the frontend branch already published. Do not force-push, publish to the default branch, or merge as part of hero authoring.
