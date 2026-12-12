# Vitessa --- Game Design Document (GDD)

**Document status:** Working draft\
**Project name:** Vitessa\
**Engine:** Unity\
**Language:** C#\
**Target platform for the first playable version:** Windows PC\
**Visual direction:** 2D side-view with a 2.5D atmosphere\
**Team:** Three people\
**Last updated:** 2026-12-12

> **Naming note:** Older planning materials used the name *Thornbound*.
> Vitessa is the current working name and is used throughout this
> document. The final title is not necessarily locked.

## 1. High concept

Vitessa is a mystical fantasy-adventure game set in a forest that has been drained of life by monsters carrying away the Living Tree's vitality. The **Living Tree stands at the center of the map** and is the game's main hub, progression system, and visual symbol of the world healing.

The tree has two connected but distinct progression systems:

- **Branches — restored with Vitality Essence.** Monsters have stolen the tree's vitality. Defeating them returns Vitality Essence to the player, which is used to restore and unlock branches of the central tree. Each branch unlocks a function or destination, such as an arena, a booster altar, a trading shop, or other magical services. Stronger monsters provide larger amounts of essence.
- **Roots — strengthened with monster materials.** Enemies also drop parts or other materials that can be processed into a fertilizer-like resource. This material is used to upgrade the roots, improving the player's stats, such as health, attack, defence, or other abilities. The exact material name and upgrade list are still to be decided.

As the player defeats monsters and restores the tree, its branches grow and the surrounding forest gradually returns to life. Areas once occupied by monsters become safer and more vibrant. This visible world transformation is a major reward, not just decoration.

The forest around the tree contains exploration paths, enemy areas, and gated discoveries. After defeating an early boss, the player can unlock a mine or another new feature that gives a reason to explore deeper. A tavern in the restored forest provides posted quests and milestone rewards for completing a set number of quests.

The tone should be **mystical, fantastical, and adventurous**, with striking visuals, magical atmosphere, discoveries, and varied activities to keep exploration engaging. The long-term vision can grow to include more regions, deeper upgrade choices, additional monsters, bosses, and new tree branches. The first release should still be a small, complete, playable single-player experience.

## 1.1 The main progression fantasy

The player's emotional and gameplay journey is:

1. Arrive in a dying forest with the Living Tree weakened and its branches dormant.
2. Explore the surrounding forest and fight monsters that carry stolen vitality.
3. Return Vitality Essence to the tree to awaken new branches and services.
4. Collect monster parts and turn them into a fertilizer-like material to strengthen the roots and the player.
5. Watch the tree grow and the forest visibly reclaim areas previously occupied by monsters.
6. Unlock new destinations and activities, such as an arena, altar, shop, mine, and tavern quests.
7. Take on stronger enemies and bosses to restore more of Vitessa.

The central design hook is that **combat changes the world**: every successful expedition should help restore the tree, strengthen the player, or unlock a new reason to explore.

## 2. Design pillars

1. **The Living Tree is the heart of the map.** It is a physical landmark and hub, not merely a menu or abstract skill tree.
2. **Two materials, two purposes.** Vitality Essence restores and unlocks tree branches; monster-derived materials are converted into fertilizer-like resources for root/player-stat upgrades.
3. **Combat heals the world.** Defeating monsters returns vitality and enables visible forest regrowth.
4. **Every unlock creates a new activity.** Branches can open services and destinations such as an arena, booster altar, trading shop, mine, and other discoveries.
5. **Explore, return, improve, explore further.** The tree, roots, quests, and newly restored areas should give players reasons to keep adventuring.
6. **Mystical fantasy with visual payoff.** Lighting, magical particles, glowing essence, changing foliage, tree growth, and environmental storytelling should make progress feel rewarding.
7. **Start small and finish.** Build one complete region and its gameplay loop before expanding the world or adding multiplayer.
8. **Readable, achievable technology.** Use Unity and C# with straightforward systems the team can understand, test, and maintain.

## 3. Genre and presentation

-   **Genre:** Fantasy action + incremental progression + base building.
-   **Perspective:** Side-view 2D, with optional 2.5D presentation
    through layered backgrounds, lighting, particles, and visual depth.
-   **Engine and scripting:** Unity with C#.
-   **Platform:** Windows PC for the first playable version.
-   **Art approach:** Prefer lightweight, free or properly licensed
    assets and simple placeholders during prototyping.
-   **Scope principle:** Avoid unnecessary packages, huge downloads, or
    advanced systems that do not support the current milestone.

## 4. Core gameplay loop

1. **Leave the Living Tree hub** and explore a nearby part of the forest.
2. **Fight monsters** and collect two categories of rewards: Vitality Essence and monster parts/materials.
3. **Return to the tree.** Spend Vitality Essence to restore or unlock a branch that provides a new function, service, or destination.
4. **Upgrade the roots.** Convert monster materials into a fertilizer-like resource and spend it on player-stat upgrades.
5. **See the forest recover.** Tree growth and restored branches trigger visible changes to nearby vegetation, lighting, paths, and monster presence.
6. **Use new services.** Visit unlocked facilities such as an arena, booster altar, trading shop, mine, or tavern.
7. **Complete quests and milestones.** Take quests from the tavern, earn rewards, and use them to prepare for tougher enemies.
8. **Push farther into the forest.** Defeat stronger monsters and bosses to obtain more valuable rewards and unlock the next stage of restoration.

The player should always have a clear next goal: restore a branch, improve a root, finish a quest, defeat a boss, or discover a new area. Avoid requiring the player to repeat the same activity for long periods without new choices or visible progress.

## 5. World and exploration

### The central forest

The main map is a forest surrounding the Living Tree, which stands at the centre and acts as the player's hub. Monsters occupy parts of the forest and prevent the tree's vitality from spreading. The player travels outward to fight them, then returns to spend rewards.

As the player restores the tree and defeats the monsters controlling nearby areas, the forest should visibly reclaim those areas. The initial map should be compact and readable, with routes and landmarks that encourage exploration without requiring a huge open world.

### Early boss and mine unlock

After defeating a low-level boss or guardian, the player can unlock a mine or another substantial exploration feature. The mine is a milestone reward and a reason to revisit the world with new goals. The exact mine gameplay—such as mining, cave exploration, or special materials—remains to be decided.

### Tavern and quest milestones

A tavern becomes available in the forest as progression advances. It provides a clear place to accept quests. Completing quests earns rewards, and completing a set number of quests triggers a milestone reward. Possible rewards include resources, rare monster materials, boosters, or access to new challenges.

For the MVP, use a small quest board or simple tavern interaction if building a full tavern environment would take too much time.

### Later regions

Additional regions are a long-term possibility, not an MVP requirement:
- **The Crystal Depths:** an underground area with glowing minerals, traps, ruins, and stronger monsters.
- **The Broken Skies:** floating islands, hazardous platforms, and flying enemies.
- **The Hollow Crown:** a corrupted region with stronger enemies and multi-phase bosses.

The first priority is to make the central forest and its restoration loop compelling before expanding the world.

## 6. Resources and economy

The game should keep the two main progression materials distinct.

### Vitality Essence — restores the tree

- Dropped by defeated monsters because they have taken or corrupted the Living Tree's vitality.
- Used to awaken, restore, or unlock branches of the central Living Tree.
- Different monster tiers drop different amounts; stronger enemies should generally reward more essence.
- Branch unlocks can open new facilities or activities, such as an arena, booster altar, trading shop, or other magical services.
- Essence rewards should be clearly shown and feel connected to the world's restoration.

### Monster materials → root fertilizer — upgrades the player

- Monsters also drop parts, remains, spores, cores, or another suitable material.
- These materials can be processed or combined into a fertilizer-like resource. The final name and exact crafting process are open design decisions.
- Fertilizer is spent on root upgrades that improve player stats, such as health, damage, defence, movement, or ability strength.
- This resource must remain separate from Vitality Essence so that restoring the world and strengthening the player are two related but different decisions.

### Later resources

Wood, crystals, rare relics, mine products, and special boss drops may be introduced when a specific unlocked feature needs them. Do not add a large resource catalogue to the MVP without a clear purpose.

### Economy rules

- Display resource gains and costs clearly.
- Avoid letting a single material pay for every system.
- Give stronger enemies higher rewards, balanced against their risk and difficulty.
- Make the first few upgrades attainable without excessive grinding.
- For the MVP, use Vitality Essence plus one monster material/fertilizer resource. Additional resources are later work.

## 7. The Living Tree: branches and roots

The Living Tree is a physical, central feature of the map. Its silhouette, branches, roots, colour, foliage, and magical effects should visibly change as the player restores it.

### Branches — unlock world functions

Branches are unlocked or restored using Vitality Essence. Each branch represents a function, facility, or destination. Candidate branches include:

- **Arena branch:** unlocks an arena for combat challenges, enemy waves, or reward trials.
- **Altar branch:** unlocks temporary boosters, blessings, or ability enhancements.
- **Trading branch:** unlocks a shop or trading service for exchanging resources or buying useful items.
- **Exploration branch:** opens or reveals a new route, mine, clearing, or other forest feature.
- **Tavern branch:** eventually connects the player to a tavern where quests and milestones are posted.

These are candidate functions, not a final branch layout. The team should decide which one or two are essential for the MVP. Branches should be visually distinct and should provide a useful new activity rather than just another menu.

### Roots — upgrade player stats

The roots use a different material: monster parts are converted into a fertilizer-like resource. Spending it on root upgrades improves the player directly.

Possible root upgrades:
- Health or maximum health.
- Attack damage.
- Defence or damage reduction.
- Movement, dodge, or stamina.
- A special ability or ability cooldown.

For the MVP, implement only a few upgrades and ensure each has a measurable gameplay effect. Do not build the full branching upgrade interface until the underlying resource and upgrade rules work.

### Tree and forest restoration

Restoring branches should contribute to a visible progression state. Depending on scope, the game can change:
- Branches and leaves from dormant to glowing or flourishing.
- The colour and intensity of the tree's magical light.
- Nearby ground cover, flowers, and foliage.
- Lighting, particles, ambient effects, and background layers.
- Paths or barriers that open after a milestone.
- Monster presence in areas that have been cleansed.

Do not attempt a fully simulated forest ecosystem in the MVP. Use a small number of authored visual states triggered by milestones.

## 8. Building and automation

The kingdom is a smaller buildable space connected to the adventure
levels; it does not need to simulate a full city.

Potential buildings:

  Building            Function                      Example upgrade
  ------------------- ----------------------------- -----------------------
  Lumber Grove        Produces wood                 Additional trees
  Crystal Extractor   Generates crystals            Faster extraction
  Arcane Workshop     Crafts spell components       Advanced recipes
  Rune Shrine         Generates magical essence     Higher passive income
  Training Grounds    Supports combat progression   Combat perks
  Guardian Tower      Defends the kingdom           Elemental attacks

A later system can connect compatible buildings into production
chains---for example, an extractor feeds a refinery, which supplies an
Arcane Workshop. For the MVP, build only one automatic
resource-producing building. Grid placement and complex chains are later
features.

## 9. Enemies and AI

### Enemy tiers in the long-term vision

-   **Basic creatures:** slimes approach and attack at close range;
    thorn wolves chase, retreat, and charge.
-   **Tactical enemies:** archers keep their distance, shielded enemies
    block frontal attacks, and summoners create smaller creatures.
-   **Bosses:** guardians use telegraphed attacks, vulnerable phases,
    area hazards, and additional moves at low health.
-   **Rival kingdom AI:** a later system gathers resources, builds,
    researches upgrades, and chooses when to attack.

For the MVP, implement one basic enemy using a simple state machine such
as `Idle → Chase → Attack → Recover`. Rule-based AI is sufficient;
machine learning is not required.

Difficulty should improve through better behavior and more interesting
patterns, not only through inflated damage.

## 10. Long-term progression and optional modes

### Prestige

After restoring parts of the Living Tree, a future Rebirth system could
reset ordinary kingdom progress in exchange for permanent **Ancient
Seeds**. Potential rewards include permanent production bonuses, a
starting combat ability, or retaining one production upgrade.

### Multiplayer

Multiplayer is not part of the MVP. The long-term possibilities are: -
**Co-op --- Restore the Tree:** two players share a kingdom and fight
guardians, with individual combat loadouts. - **Versus --- The Root
War:** each player develops a kingdom and tries to defeat the rival core
or reach a score objective.

Recommended order: single-player first, then local co-op, then local
versus, and online modes only if the project remains feasible.

## 11. MVP definition

The MVP is one small but complete single-player experience. It should
contain:

-   A controllable character with movement, jumping, collision, and one
    attack.
-   One compact playable region.
-   One basic enemy with chase and attack behavior.
-   One collectible resource and a currency counter.
-   A three-node Living Tree upgrade system.
-   One building that automatically produces resources.
-   One boss with at least two attack patterns, if feasible within the
    project schedule.
-   A clear victory, death, and restart loop.
-   A basic save/load system for essential progression.
-   Main menu, HUD, and pause menu.
-   A tested Windows build and concise project documentation.

### Explicitly out of MVP scope

-   All four regions.
-   The complete four-branch and hybrid upgrade tree.
-   Prestige/Rebirth.
-   Rival kingdom AI.
-   Local or online multiplayer.
-   Large open-world levels or complicated factory simulation.

These are stretch goals. Do not start them until the core loop works.

## 12. Technical direction

-   Use Unity and C# for gameplay.
-   Start with 2D physics and sprites; add depth using layered
    backgrounds, lighting, particles, and effects.
-   Keep scripts modular but avoid overengineering.
-   Consider ScriptableObjects for reusable definitions such as enemy
    stats, upgrade costs, recipes, and level configurations when the
    project needs them.
-   Keep live player progress separate from shared definition assets.
-   A local JSON save file is a possible MVP solution; include a
    save-version field if this approach is selected.
-   Use Git with small commits and feature branches for significant
    work.
-   Keep Unity `.meta` files under version control.
-   Avoid having both teammates edit the same scene or script at the
    same time.

## 13. Open decisions

These decisions must be confirmed before they become implementation
requirements:

-   Final title and spelling: Vitessa is the current working name.
-   Exact Unity Editor version and 2D template.
-   Input system choice and final control bindings.
-   Whether the first boss is required for the course deadline or
    treated as stretch work.
-   Exact task ownership between the two teammates.
-   Final art direction and licensed asset sources.
-   Whether building placement is fixed-position or grid-based in the
    first release.

## 14. Definition of done

A feature is not "done" merely because code exists. It is done when: -
It works in the Unity Editor without relevant errors. - Its acceptance
criteria are met. - It has been tested in the game. - Its integration
points are documented. - The team knows which files/scenes changed and
how to use the feature.
