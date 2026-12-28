# LOADED
## Build guide for Codex and Antigravity

**Planning draft 01  /  Solo Dev Game  /  Unity**

> **First playable goal** — Sit across from a gambler, decide which dice to keep, risk a second roll, and finish a match. The next goal is a moment where using an item would win the turn but expose the player to suspicion.

This is a working brief for future sessions. Reading it authorizes no project changes. The project owner chooses the checkpoint and the mode of work in each task.

## 1. Start here

1. When development begins, give both agents the same copy of this guide and the accompanying progress tracker. Attach them in chat or keep them in a shared project's `Docs/` folder, outside Unity's `Assets/`. One shared tracker prevents competing histories.
2. Start with the **C00 prompt** below in either agent. No project is required for that conversation. If an existing Unity project is available, identify its root explicitly.
3. For each later checkpoint, give one agent the **builder prompt**. Once that agent stops, give the other the **review prompt**. They can swap roles at any checkpoint. One agent can also handle both passes in separate sessions.
4. Check the acceptance evidence. Run the short in-game test yourself when the checkpoint calls for game feel. Record the result in the tracker. If a check fails, repair that checkpoint before expanding scope.

### First message to paste into either agent

```text
We are planning LOADED. Read LOADED_Build_Guide.md and LOADED_Progress.md.
Work on C00 only, in read-only mode. Do not create or edit files, open Unity,
install packages, initialize Git, or start implementation. Use only the project
root I identify. If none is provided, treat this as a new project and mark
environment details unknown. Do not search for or reuse my other Unity games.

Return a short project inventory, the proposed first playable, and a worked
example of one turn with an item and suspicion. Identify any rule conflict
that would change C01. Suggest the smallest next task and stop. Put the
proposed tracker entry in your reply only.
```

### Builder prompt for an authorized implementation session

```text
Build checkpoint [ID] only for LOADED. Read the guide, shared tracker and
applicable project instructions. Confirm the active project, last verified
checkpoint, current changes, and files you intend to touch. Preserve my work.
Use the checkpoint's acceptance checks as your definition of done.

Implement the smallest complete version of this checkpoint. Keep unrelated
assets, scenes, packages and settings unchanged. Run applicable checks and
recheck the previous playable behavior. If you cannot run Unity, give exact
Editor steps and expected results, then mark those checks UNVERIFIED.
Record the handoff in the shared tracker if writable, otherwise return it
in chat. Include changed paths, test evidence, remaining issues, and the next
single action. Stop at this checkpoint. Do not commit or push unless requested.
```

### Independent review prompt

```text
Review LOADED checkpoint [ID] against the guide and tracker. Read the actual
changes. Do not edit the project or tracker. Check each acceptance condition
and try one failure case the builder missed. Run available non-destructive
checks where possible. Distinguish reproduced failures from risks and checks
you could not run. For each failure give a reproduction, expected behavior,
actual behavior and affected file or scene. End with PASS, FIX or UNVERIFIED
and one recommended next step. Do not start the next checkpoint.
```

### Repair prompt

```text
Reopen checkpoint [ID] only. Reproduce [failure] using [steps or seed].
Preserve unrelated work. Fix the cause, add a regression check where useful,
rerun this checkpoint and the previous playable behavior, and update the
handoff. Do not add new mechanics. Stop and report the evidence.
```

## 2. The game both agents are building

**Pitch** — A gambler aboard a mafia-run floating speakeasy tries to clear a debt before dawn. The player can rig the odds. Every opponent has a different way of spotting or exploiting that choice.

| Keep central | What the player experiences |
|---|---|
| Seated, head-to-head dice matches | Roll six dice, set scoring dice aside, bank or press your luck. Watch the opponent take a turn. |
| Suspicion | Stronger dice draw more attention each turn they are used. Items offer immediate help at a visible cost. |
| Individual opponents | Read a signature trait, adjust the loadout, then see the trait trigger during play. |
| Limited first-person exploration | Between matches, stand up, walk to a merchant, buy an item or die, and return to the table. |
| Floating speakeasy | A small, warm, low-lit 1920s gambling room. Wood, green felt, brass, rain on a porthole and an audible paddlewheel. Dice and hands stay easy to read. |

**First decision worth testing** — With 400 unbanked points and two dice left, do I bank safely, chase the communal pot, or spend an item and risk getting caught?

**Scope for the first complete demo** — One table, one compact lounge, one merchant, two opponents, three kinds of dice and two consumables. Prove the decisions before commissioning characters, building more rooms or adding permanent unlocks.

**Open design space** — The scores, pot, exact penalties, thresholds, inventory limits, currency and encounter order below are suggested playtest defaults. The owner can revise them. Record adopted changes in the decision log so both agents use the same rules. Use original names, visuals, dialogue and assets.

## 3. Working rules for consistent implementation

### A. A turn at the table

1. Equip exactly six dice before rolling. Introduce suspicion charges in C05. Freeze the loadout for this turn.
2. Roll the active dice. Apply any opponent ability once, then show the result. From C06, allow a legal rescue item before resolving a bust.
3. Select one or more scoring groups from this roll. Preview the total before committing. Every selected die must score and can be used only once. Preserve identity even for identical faces.
4. Set those dice aside and add their points to the unbanked total. Bank to finish the turn, or roll the remaining dice. If all six scored, all six become available again and unbanked points stay intact.
5. With no scoring option and no rescue taken, bust. Banked scores stay safe. Clear the turn and pass control exactly once.
6. Play complete rounds of one turn per side, player first. After both turns, if either side has at least 2,000, the higher score wins. A tie at or above target starts another complete round. No extra player turn if the opponent crosses the target second.

### B. Scoring card

| Selection from one roll | Points |
|---|---:|
| Single 1 / single 5 | 100 / 50 |
| Three 1s | 1,000 |
| Three 2s, 3s, 4s, 5s or 6s | Face × 100 |
| Four / five / six of a kind | 1,000 / 2,000 / 3,000 |
| Three distinct pairs | 750 |
| Two distinct triplets | 1,500 |
| Straight from 1 through 6 | 1,500 |

**Overlap rule** — Use the highest scoring legal partition covering the entire selected subset, with no shared dice. Four ones can score 1,100 as a triple and a single. The player can choose fewer dice to keep more available. Never combine singles across rolls into a triple.

### C. Communal pot  ·  C04

- Start each match at 300 bonus points. On a normal bust, move all unbanked points into the pot once. The pot is separate from shop money.
- A successful scoring selection from a roll that **started with one or two active dice** earns eligibility. Merely setting aside four dice does not qualify.
- Eligibility lasts until that turn ends, including a return to six dice. Banking collects the pot once and resets it to 300. Busting forfeits eligibility. The same rules apply to both seats.
- If the pot makes ordinary banking feel pointless, play a comparison match without it before adding more features.

### D. Dice, items and suspicion  ·  C05–C07

| Prototype entry | Effect | Base suspicion |
|---|---|---:|
| Standard die | Faces 1, 2, 3, 4, 5, 6 | 0 |
| Weighted die | Faces 1, 1, 1, 4, 5, 6 | 6 per turn |
| Crooked die | Faces 1, 1, 1, 5, 5, 5 | 12 per turn |
| Magnet | Flip one active die to its opposite face before selection | 15 per use |
| Cigar | Remove 25 suspicion, down to zero | 0 |

- Suspicion belongs to the current opponent's view of the player. Start at zero each match. Preview the cost before rolling. Charge the equipped set **once on the first roll** of a player turn, even if the turn busts. Never recharge on rerolls or a return to six dice.
- Resolve the first-roll charge before showing dice. Use at most one consumable per player roll, after seeing the result and before committing a selection or accepting a bust. Preview an item before confirming. Canceling costs nothing. Only show a rescue choice on a failed roll when a legal item can produce a score. A player may decline it.
- Magnet flips between physical face pairs. For the ordered six-face lists above, pair positions 1 and 6, 2 and 5, 3 and 4. Track which face landed. A modified die can have several 1s with different opposites.
- At 100 or more, interrupt immediately. The prototype penalty ends the player's turn, discards unbanked points, leaves the pot unchanged and resets suspicion to 40. A triggering item is spent and its scoring effect is canceled. Display the reason. No additional bust, rescue or AI turn is generated.
- Completing an all-standard turn without any item reduces suspicion by 10, even on a normal bust. Clamp at zero. Always keep six standard dice available as a fallback. No suspicion from naturally lucky results.
- First item inventory has two slots. Only confirmed uses consume stock. Test with free temporary loadouts until the shop exists.

### E. Opponent cards  ·  C07

Use the same scoring, pot and win rules for the opponent. Start with six standard dice. Base strategy selects a highest-scoring legal subset, preferring fewer dice on ties, then stable die order. Bank at 350 or more, when enough to secure a winning reply, or with only one or two dice left. Count eligible pot points in that decision. If all six scored, count six as available. Otherwise press. Keep this behavior visible and adjustable.

| Opponent | Trait | How to counter it |
|---|---|---|
| Frankie Four | On his rolls starting with four or fewer dice, each die outside his chosen scoring subset gets one 35% chance to reroll. If no subset exists, all dice qualify. Re-evaluate once. | Expect fewer late busts. Consider banking a lead before he gets another turn. |
| Vincent “Eagle Eye” Romano | Multiply the total dice charge by 1.5, rounded up. Double positive item costs. Reductions stay unchanged. | Swap to standard dice and save the Magnet for a decisive roll. |

Show the trait before the player chooses dice. Show when it fires and what changed. Effects never repeat on their own rerolls. Give testers a way to force both possible chance outcomes.

### Worked table test

Start against Frankie at 60 suspicion with one Weighted die and five Standard dice. The first roll costs 6. Roll **1, 5, 3, 3, 3, 6**. Keep the 1 and three 3s for **400**, leaving the standard 5 and 6. Reroll those two into **2, 4**. Suspicion is still 66.

- **Decline rescue** — Bust. The pot grows from 300 to 700. Banked score is unchanged.
- **Use Magnet on the 2** — It flips to 5. Suspicion rises to 81. Keep the 5 and bank **400 + 50 + 300 = 750**. The pot resets to 300.
- **Repeat against Vincent** — The opening charge is 9. Magnet costs 30. From 60, the result is 99. Repeat from 61 and the result hits 100, triggering a confrontation before the flip pays out.

## 4. Checkpoints

Each checkpoint below is a separate task. The first target is **C03, a complete match**. C07 tests the game's signature idea. C10 is the first end-to-end demo. Use the tracker for evidence and handoffs.

### C00 · Agree on the starting point — read-only

**Do** — Identify whether this is a new project or an existing one. If supplied, inspect only relevant project instructions, version, renderer, input, test tools and existing changes. Propose Unity 6, URP and C# for a fresh project, subject to the owner's choice. Identify missing setup without installing anything.

**Pass** — A short written brief names the intended project or states it is uncreated, explains the worked turn, distinguishes known facts from assumptions and outlines C01. No files changed.

### C01 · Verify scoring on paper and in tests

**Do** — Once authorized, use the identified Unity project. If starting fresh, first establish the approved project location and a minimal empty test scene. Build the scoring rules in plain C# with a repeatable test harness. Accept selected die identities and return legality, points and groups. Keep all setup and tests inside the agreed project scope.

**Pass** — Run positive and negative cases for every scoring row. Include the following edge cases.

| Input | Expected |
|---|---|
| 1, 5, 3, 3, 3, 6 | Best valid subset scores 450. Selecting all six is illegal. |
| 2, 2, 3, 3, 4, 6 | Bust. Two pairs have no score. |
| 1, 1, 1, 1 | Best total is 1,100, with four different dice. |
| 1, 1, 2, 2, 5, 5 | 750, without adding singles again. |
| 1, 1, 1, 6, 6, 6 | 1,600 from separate triples beats the 1,500 combination. |
| 1 through 6 | Straight scores 1,500. |
| Same die selected twice / empty selection | Reject with no state change. |

### C02 · Play a single turn

**Do** — Build a temporary table with six numbered buttons, score preview, Roll, Keep, Bank and Restart. Show which dice are active or set aside. Provide scripted rolls for testing and ordinary random rolls for play. No opponent yet.

**Pass** — Run the worked turn without items or pot. Banking early secures 400. Pressing into 2, 4 loses the 400. Scoring all six restores six active dice and retains the total. Repeated clicks cannot bank twice or reroll a scoring result before keeping anything. A first-roll bust can restart.

### C03 · Finish a head-to-head match

**Do** — Add a basic opponent, visible choices, two banked totals, turn ownership, equal turns, results and rematch. Use the base strategy in section 3E. During a final reply, keep rolling until ahead or tied if banking would otherwise lose. Skip pot, suspicion, items and special traits for this checkpoint.

**Pass** — Play a complete match and rematch. Force both seats to cross the target, a tied round, an opponent bust and a player loss. Confirm exactly one response when the player reaches the target first. Disable player actions during the opponent turn. Restart clears prior totals and pending actions.

**Owner playtest** — Play three matches. Record match duration, one interesting bank-or-roll decision and one confusing moment. If pressing feels automatic, adjust scoring or opponent pacing before expanding the room.

### C04 · Fight over the pot

**Do** — Add the central pot, eligibility indicator and bank preview. Use one rule for both seats.

**Pass** — An opponent bust of 650 grows a fresh pot to 950. Setting aside four dice awards nothing yet. Scoring 50 on the next two-die roll after keeping 400 makes the bank preview 1,400. Banking pays once and resets the pot. Busting instead contributes the unbanked total only. Verify eligibility survives scoring all six but never a turn change.

### C05 · Make strong dice cost suspicion

**Do** — Add the three die definitions, a temporary pre-turn loadout picker, visible charge preview, suspicion meter, honest-turn recovery and the single prototype confrontation penalty.

**Pass** — Two Weighted, one Crooked and three Standard cost 24. Three rolls in that turn still cost 24. Starting at 76 triggers one confrontation on the first roll, preserves the pot and leaves suspicion at 40. Switching to Standard next turn is possible. A clean turn at 6 suspicion ends at zero. Starting a new match clears suspicion.

### C06 · Let the player intervene

**Do** — Add Magnet and Cigar. Show remaining uses, legal targets, projected suspicion and a warning if use would trigger a confrontation. Handle failed-roll rescue before the bust becomes final.

**Pass** — Run the first two branches of the worked test using the neutral opponent. Verify no duplicate charges. Cancel a targeting action, attempt to flip a kept die, try to reuse an empty item and check that 2 flips to 5 on a Standard die. Test a modified face as well. A Cigar at 12 leaves zero.

### C07 · Make each opponent change the decision

**Do** — Add Frankie and Vincent. Display each trait before loadout selection. Show a concise reason whenever it changes a roll or charge. Leave all other NPCs for later.

**Pass** — Force Frankie's ability on and off at four dice. Confirm it cannot trigger at five or six, chain, or affect player dice. Verify Vincent charges 36 for the C05 loadout and 30 for Magnet. Run the 99 versus 100 boundary in the worked test.

**Owner playtest** — Play both opponents using the same starting kit. Record whether you changed a die, saved an item or banked earlier because of the opponent. If neither encounter changes your decisions, tune the trait before adding another character.

### C08 · Play at a physical table

**Do** — Replace the placeholder table view with a seated first-person graybox. Add readable dice, mouse selection, kept-dice area, chip pile, items, opponent silhouette and suspicion cues. Start with simple roll animations that settle on the resolved faces. Keep a way to skip animations during tests.

**Pass** — Replay the scripted turn in the new view. Each top face, selected die and total agrees with the rule result. Rapid clicks during animation cause no duplicate actions. The opposite face of a modified die displays correctly. The opponent's actions are readable without debug logs. Restarting during a roll leaves no delayed outcome.

### C09 · Stand up, shop and return

**Do** — Add a short first-person path between the table and one merchant. Start with WASD to walk, mouse to look, E to interact and Escape to close a menu. Show the cost, effect and suspicion impact before purchase. Allow loadout inspection while seated.

**Pass** — Complete a match, stand, buy a die, return and equip it. Wallet changes once. A refused sale changes nothing. Walking, table selection and shop clicks cannot control one another. Closing the shop restores the correct cursor and movement mode. Inventory survives sitting back down. The merchant is reachable in about ten seconds.

### C10 · Finish one short run aboard the boat

**Do** — Connect Frankie → shop → Vincent → debt settlement. Suggested first economy: start with $10, six Standard dice and one Magnet. Winning Frankie pays $15. Weighted costs $5, Crooked $10, Cigar $5. Vincent pays $25. Clear $40 debt after the second match. Show cash after purchase and the projected debt outcome. Loss ends the demo run. Omit entry fees for this test.

Add only enough atmosphere to orient the player. Use a warm table light, a rain-streaked porthole, low engine noise and one visible reaction to rising suspicion. Preserve clear dice contrast.

**Pass** — Win both matches after spending $10 and finish with exactly $40 before settlement. Spend $15 instead and display the $5 shortfall even after both wins. Test defeat at each seat, then start a new run. Reset cash, inventory, shop stock, pot, suspicion, results, camera and opponent state. Smoke-test a standalone build if available and name any untested platform.

**Owner playtest** — Give someone the build without explaining the controls. Observe whether they can start a match, explain a suspicion increase, make a purchase, find the next seat and understand the ending. Write down the first point of confusion.

## 5. Working agreements for both agents

- **One writer at a time.** The builder owns the active task and its files. The reviewer works after the handoff. Avoid simultaneous edits to scenes, prefabs, project settings, asset metadata or the tracker. If a file changed since handoff, inspect the differences before continuing.
- **Use the project as found.** Follow its existing conventions. Keep Unity assets paired with their metadata. Preserve Inspector assignments. Avoid unrelated package changes, mass reserialization and changes to other scenes. If manual wiring remains, give the scene path, object, component, field and assigned value.
- **Keep outcomes reproducible.** Scoring, turn resolution, suspicion and purchases should be testable apart from graphics. The table displays the resolved result. Record scripted rolls or a seed and the actions needed to reproduce a bug. Keep test controls out of normal play.
- **Keep state lifetimes explicit.** A selection lives for one roll. Unbanked points and eligibility last one turn. Pot, scores and suspicion last one match. Owned dice, cash and unused items last one run. Save files and permanent progression can wait.
- **Use evidence.** A passing rules test cannot establish that a Unity scene is wired correctly. Report the test actually run, its outcome, and what remains unverified. If blocked, preserve progress and identify the smallest missing dependency.
- **Defer expansion.** Additional NPCs, caught-cheating dialogue trees, trinket collections, dice carving, complex physics, procedural rooms, full ship exploration, permanent progression and campaign story wait until the short run is fun.

## 6. After the demo

Review the playtest notes before selecting another feature. If the best moments came from chasing the pot, explore alternate table rules. If the best moments came from cheating at 99 suspicion, test another item and an opponent reaction. If shopping felt routine, improve the tradeoff between money, debt and power. Change one variable at a time and replay the same matchup.
