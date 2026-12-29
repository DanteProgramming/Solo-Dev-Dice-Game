# LOADED · Shared progress and handoff

Use this as the single live record for Codex, Antigravity and the project owner. Keep the build guide alongside it. A planning conversation can return a proposed entry in chat without editing this file.

## Current state

| Field | Value |
|---|---|
| Last verified checkpoint | C01 · Plain C# scoring |
| Next checkpoint | Await owner direction |
| Authorized work | C01 only, complete |
| Project root / branch | C:/Users/teakw/OneDrive/Documents/GitHub/Solo-Dev-Dice-Game on main |
| Unity version / renderer / input | 6000.3.23f1, URP 17.3.0 and Input System 1.20.0 in manifest |
| Builder / reviewer | Codex / unassigned |
| Current file ownership | C01 handed off |
| Next action | Review C01 when authorized |

## Roadmap

Use **Ready**, **Active**, **Review**, **Unverified**, **Fix**, **Passed** or **Later**. A checkpoint passes when its checks have evidence and the required playtest notes are recorded. Record a skipped test as Unverified. The project owner's current request sets the scope of each session.

| ID | Outcome | Status | Evidence or issue |
|---|---|---|---|
| C00 | Written plan and project inventory | Ready | Read-only, return proposed entry in chat |
| C01 | Scoring verified | Passed | 41 checks passed in Windows PowerShell |
| C02 | One playable turn | Later | — |
| C03 | Complete match and rematch | Later | Three-match playtest |
| C04 | Shared pot and eligibility | Later | — |
| C05 | Loadout costs and suspicion | Later | — |
| C06 | Item use and rescue | Later | — |
| C07 | Frankie and Vincent | Later | Compare player decisions |
| C08 | Seated 3D table | Later | — |
| C09 | Walk, shop and re-equip | Later | — |
| C10 | Short run and debt settlement | Later | First-time player observation |

## Before changing agents

1. Finish or pause the current task. Record which files are still in progress and any unsaved Editor state.
2. Update the current state, checkpoint row and handoff below. If the tracker is read-only, send the entry with the next prompt.
3. The incoming agent reads the guide, tracker and current project changes. Check the same project, revision and local edits are visible. Resolve mismatches before editing.
4. Reviewers return findings in chat. The next authorized writer records the verdict and handles any repair before moving forward.

## Handoff template

Copy this block for each session, newest first. Keep previous evidence.

```text
Date / checkpoint / builder / reviewer
Project root / branch / revision if available
Status / next permitted task
What changed and why
Files or scenes touched / unsaved state
Checks run and observed results
Checks not run and why
Manual Unity setup or test steps and expected behavior
Bug reproduction, scripted rolls or seed
Review verdict / open issues
Next single action
```

## Decisions

| Date | Decision or proposed change | Reason / owner | Checkpoints to recheck |
|---|---|---|---|
| — | Guide values are playtest proposals | Awaiting playtests | — |

## Playtest notes

| Checkpoint / opponent | Duration | Decision you had to think about | Confusion or exploit | One change to try |
|---|---|---|---|---|
| C03 / match 1 | | | | |
| C03 / match 2 | | | | |
| C03 / match 3 | | | | |
| C07 / Frankie | | | | |
| C07 / Vincent | | | | |
| C10 / new player | | | | |

## Session history

### 2026-12-28 · C01 · Codex · DICE-Q7M4K2VX

Built on main at 2ad025c9bb5892137913ac54adcfee354bdb04a4. Added Assets/DiceScoring.cs and its .meta, plus C01.ps1. Updated this tracker. Selections use zero-based slots within one roll. The scorer returns the highest total covering every selected slot exactly once.

From the root run `powershell.exe -NoProfile -File .\C01.ps1`. Observed C01 PASS (41 checks), including scoring rows, invalid selections, overlap and all 63 subsets each of 153336 (best 450) and 223346 (bust). No previous playable checkpoint recorded. Unity import unverified. No scene wiring required. For an Editor check, open this project in 6000.3.23f1, wait for compilation and check the Console for zero scorer errors. Independent review pending. Stop at C01.
