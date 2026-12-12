# Vitessa --- Development Roadmap

**Document status:** Working plan\
**Project:** Vitessa\
**Engine:** Unity + C#\
**Team:** Three people\
**Target for first release:** A complete single-player vertical slice
for Windows\
**Last updated:** 2026-12-12

> **Naming note:** Earlier planning material used *Thornbound*. Vitessa
> is the current working name. Treat all feature descriptions as plans
> until they have been verified in the actual Unity project.

## Guiding rule

Finish a small playable game before expanding it. The long-term concept
includes four regions, many upgrade branches, automation, prestige, and
multiplayer. The MVP is one complete region and one repeatable gameplay
loop.

The week estimates below are rough planning aids, not fixed deadlines.
Since the team is learning Unity and working around other commitments,
adjust them after the first sprint.

## Phase 0 --- Project preparation and environment verification

**Suggested duration:** 2--3 days

### Tasks

-   Confirm Unity Hub and the required Unity Editor version are
    installed.
-   Check available disk space before installing optional modules or
    assets.
-   Create/open the Unity project and verify it launches.
-   Confirm the project is stored in a clear location, for example
    `C:\UnityProjects\Vitessa\`.
-   Create a Git repository and agree on `.gitignore`, branch naming,
    and commit practices.
-   Create the Trello board and agree on task ownership between the two
    teammates.
-   Agree on a lightweight asset policy: use placeholders first and add
    free/licensed assets only when needed.
-   Finalize the GDD, MVP, initial controls, and project structure.
-   Ensure both teammates can open the shared project.

### Deliverable

A clean Unity project that both teammates can open, with Git and Trello
ready and the MVP scope agreed.

### Exit criteria

Do not begin the main implementation phase until the project opens
correctly, the repository is usable, and the team agrees on the initial
scope.

## Phase 1 --- World and player movement

**Suggested duration:** Week 1

### Tasks

-   Create a greybox version of the Verdant Hollow level using simple
    shapes/placeholders.
-   Add a player object with movement, jumping, and collision.
-   Add a camera that follows the player.
-   Establish the first input bindings.
-   Add one basic attack or placeholder attack interaction.
-   Add a minimal HUD for health and/or resource count.
-   Test movement on flat ground, slopes/edges if used, and platforms.

### Deliverable

A controllable character can explore a small test level using
placeholder art.

### Exit criteria

Movement and jumping feel predictable; the player cannot fall through
the level; the camera behaves correctly; no essential errors appear in
the Console during the test.

## Phase 2 --- Combat and basic enemy AI

**Suggested duration:** Weeks 2--3

### Tasks

-   Implement player health and damage handling.
-   Implement enemy health and damage handling.
-   Create one basic enemy, initially a slime.
-   Add a simple state machine: `Idle → Chase → Attack → Recover`.
-   Add attack range, cooldown, and a way for the player to defeat the
    enemy.
-   Add a basic loot/resource drop.
-   Prototype a boss arena and two simple attack patterns if the
    schedule allows.
-   Test edge cases: enemy/player death, repeated hits, cooldowns, and
    respawn/restart.

### Deliverable

A playable encounter where the enemy detects the player, attacks, takes
damage, and can be defeated.

### Exit criteria

Damage is applied consistently; attacks respect cooldowns/range;
defeated enemies stop acting; the encounter can be replayed without
breaking the scene.

## Phase 3 --- Resources and Living Tree progression

**Suggested duration:** Weeks 4--5

### Tasks

-   Implement one collectible resource.
-   Add an inventory or currency counter and update the HUD.
-   Allow the player to spend resources on upgrades.
-   Build the first three-node Living Tree: damage, health, and resource
    yield.
-   Define prerequisite rules and upgrade costs.
-   Connect each upgrade to a real gameplay stat.
-   Add clear UI states for locked, available, and purchased nodes.
-   Test insufficient resources, repeated purchase attempts, and upgrade
    effects.

### Deliverable

The player can collect a resource, spend it, and observe measurable
changes to gameplay.

### Exit criteria

The currency cannot accidentally go negative; prerequisites work;
purchased upgrades apply once and have visible/testable effects.

## Phase 4 --- Kingdom building and automation

**Suggested duration:** Week 6 (adjust if needed)

### Tasks

-   Create a simple kingdom scene or a clearly separated kingdom area.
-   Add one building, preferably a Crystal Extractor or equivalent.
-   Implement timed resource production while the game is running.
-   Add one building upgrade that improves production.
-   Connect the building's output to the same resource counter used by
    exploration.
-   Add simple feedback showing production and upgrade status.

### Deliverable

The kingdom contains one building that produces resources and supports
player progression.

### Exit criteria

Production occurs at the intended rate, upgrades change production
correctly, and resources are shared consistently with the player
economy.

## Phase 5 --- First complete region (vertical slice)

**Suggested duration:** Weeks 7--8

### Tasks

-   Connect movement, combat, collection, upgrades, and building
    production into one loop.
-   Finish the Verdant Hollow level layout.
-   Add a guardian/boss encounter with at least two attack patterns if
    feasible.
-   Add a clear exit or unlock condition.
-   Add victory, death, restart, and pause flows.
-   Add basic sound/visual feedback only after the mechanics work.
-   Play through the region repeatedly and fix progression blockers.

### Deliverable

One compact, complete, replayable region with a beginning, progression,
challenge, and ending.

### Exit criteria

A new player can start, understand the objective, gather resources,
improve the character, defeat the main challenge, and restart or finish
without developer intervention.

## Phase 6 --- Save/load, menus, and balancing

**Suggested duration:** Week 9

### Tasks

-   Add a main menu and settings/pause flow.
-   Save essential progression: resources, purchased upgrades, building
    level, and unlock state.
-   Add load behavior and sensible handling for a missing or invalid
    save.
-   Test closing and reopening the game.
-   Balance resource costs, production rates, enemy damage, and health.
-   Document how to reset a local save for testing.

### Deliverable

Progress survives closing and reopening the game, and the main
menu/pause/restart flow works.

### Exit criteria

Save/load tests pass; a missing save does not crash the game; restarting
a run behaves as intended.

## Phase 7 --- Polish and stretch goals

**Suggested duration:** Weeks 10--12+

### Priority polish

-   Improve animations, sound, particles, hit feedback, and UI
    readability.
-   Fix bugs and performance issues.
-   Improve the first region's visual consistency.
-   Create a Windows build and test it outside the Unity Editor.
-   Update the README, controls, known issues, and credits/licences.

### Stretch goals, only after the MVP is stable

-   Add more Living Tree nodes and hybrid upgrades.
-   Add a second enemy type or more boss patterns.
-   Add another region.
-   Add more buildings and connected production chains.
-   Prototype prestige/Rebirth.
-   Prototype rival kingdom AI.
-   Consider local co-op or versus only if the core game is complete.

### Deliverable

A polished Windows build of the MVP, with optional extra features only
where time allows.

## Team workflow for two people

-   Give every task one directly responsible owner.
-   Split work by feature or system, not by having both people edit the
    same file at once.
-   Use branches such as `feature/player-movement` and
    `feature/enemy-ai`.
-   Keep commits small and descriptive.
-   Review changes before merging.
-   Commit Unity `.meta` files; do not casually delete or regenerate
    project settings.
-   Agree on shared interfaces before parallel work---for example, how
    enemies apply damage and how upgrades change player stats.
-   At the end of each work session, record what changed, what was
    tested, current blockers, and the next task.
-   Move a Trello card to **Done** only when its acceptance criteria
    pass in the actual game.

Suggested Trello lists: 1. Backlog 2. To Do 3. In Progress 4. Review /
Test 5. Done 6. Blocked

Useful labels: Gameplay, Combat, Enemy AI, Resources, Living Tree,
Building, UI, Art, Audio, Testing, Documentation, Bug, Stretch Goal.

## MVP acceptance checklist

-   [ ] Player movement, jumping, collisions, and one attack.
-   [ ] One complete playable region.
-   [ ] One basic enemy with chase/attack behavior.
-   [ ] One collectible resource and currency counter.
-   [ ] A working three-node Living Tree upgrade system.
-   [ ] One building that produces resources.
-   [ ] One boss with two attack patterns, if achievable within the
    schedule.
-   [ ] A working victory, death, and restart loop.
-   [ ] Save/load for essential progression.
-   [ ] Main menu, HUD, and pause menu.
-   [ ] A tested Windows build and project documentation.

## Dependencies and order

-   Movement and collision must work before level design can be
    meaningfully tested.
-   Health/damage interfaces should be agreed before enemy combat and
    player attacks are developed in parallel.
-   The resource counter should be the shared economy interface for
    gathering, upgrades, and buildings.
-   The first three upgrade nodes should work before designing the full
    tree UI.
-   The kingdom building should use the same resource system as
    exploration.
-   Save/load should store stable gameplay state, not scene object
    references that may break between sessions.
-   Polish comes after the full loop works; do not spend the early phase
    hunting for perfect art.

## Current project status template

Update this section whenever work is completed. Do not mark planned
features as implemented without testing them.

-   **Current phase:** Phase 1 / Core Combat Loop (TB-020 Enemy State Machine & TB-021 Slime Enemy in VerdantHollow.unity)
-   **Unity project created:** Editor: 6000.6.10f, Universal 2D
-   **Git repository:** (https://github.com/JetaKryeziu/Vitessa.git)
-   **Features completed and tested:** 
   - Verified Unity Editor 6000.6.10f (Universal 2D) project at C:\UnityProjects\Vitessa\ and confirmed .gitignore rules with git check-ignore -v

   - Confirmed 3-person team (Jeta Kryeziu, Sara Besimi, Vesa Kastrati) and moved Trello cards TB-002 and TB-004 to Done

   - Created MainMenu.unity, Kingdom.unity, and VerdantHollow.unity scene files and verified they open cleanly

   - Built greybox VerdantHollow.unity (TB-011) and verified PlayerController2D and CameraFollow2D (TB-012) in Play Mode

   - Added and tested PlayerHealth (TB-013), health HUD text, and player attack in VerdantHollow.unity

-   **Current task:** Build and test EnemyStateMachine2D (TB-020) and SlimeEnemy2D (TB-021) in VerdantHollow.unity on a feature branch off main.

- **Relevant Files & Scenes:** `C:/UnityProjects/Vitessa/` (
    `Assets/Scenes/VerdantHollow.unity`,
    `Assets/Scripts/Enemies/EnemyStateMachine2D.cs`, 
    `Assets/Scripts/Enemies/SlimeEnemy2D.cs`,
    ` Assets/Scripts/Combat/IDamageable.cs`, 
    `Assets/Scripts/Player/PlayerAttack2D.cs`, 
    `Assets/Scripts/Enemies/EnemyHealth2D.cs`, 
    `Assets/Scripts/Player/PlayerHealth.cs`, 
    `Assets/Scripts/Player/HealthHudUI.cs`, 
    `Assets/Scripts/Player/PlayerController2D.cs`, 
    `Assets/Scripts/Player/CameraFollow2D.cs`)

-   **Known bugs/blockers:** Teammates (Sara Besimi, Vesa Kastrati) currently unavailable to verify project clone/open on their PCs; open MVP choices (single MVP resource, 3-node Living Tree vs. branches/roots, first-boss deadline scope) not yet confirmed in writing

- **Decisions with Reasons:**

    - Keep the enemy AI state machine focused on Patrol, Chase, and Hurt first so core melee/contact combat is solid before adding complex behaviors

    Group test/enemy objects under an empty (1, 1, 1) world container rather than under Player so world positions, colliders, and patrol math stay predictable

    - Connect SlimeEnemy2D to IDamageable and PlayerHealth so damage and invulnerability work consistently across systems

-   **Next task:** Test Enemy_Slime patrol, chase, hurt flash/defeat, and player contact damage in VerdantHollow.unity, commit TB-020/TB-021 to your feature branch, and then add a single collectible resource pickup (TB-030) or basic UI (TB-015).

## Definition of done for a task

A task is done when: 1. Its acceptance criteria pass in the Unity Editor
or built game. 2. The relevant Console errors are resolved. 3.
Integration with related systems is tested. 4. The change is committed
and described. 5. The project status/Trello card reflects what was
actually completed.
