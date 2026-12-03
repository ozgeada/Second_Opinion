# Data format · the dialogue banks

Unity reads seven JSON files from `Assets/StreamingAssets/Data/`: `common.json` and `day0.json` to `day5.json`. They are generated from `Tools/content/*.py` by `make_data.py` and checked by `Tools/validate_data.py`.

**Division of labour (GDD §10):**

- The **persona LLMs** write *text*: what a patient says, how they react to each explanation, and the town lines.
- The **rules engine** (`Scripts/Data/Rules.cs`) decides *what is correct*, using tokens. Generated text never changes an outcome.

## Text markup

| Markup | Meaning | In game |
|---|---|---|
| `{{c_id\|words}}` | a **claim** the patient makes | orange words and a clickable claim pill (inspect mode) |
| `[[term\|words]]` | a **term** from `common.json → terms` | blue words and an "i" pill that opens the term card |
| `<b>…</b>`, `• ` | Unity rich text in Handbook pages | bold, bullets |

## common.json

| Key | Fields | Written by |
|---|---|---|
| `terms[]` | `id, t` (title), `m` (meaning), `r` (range), `w` (why it matters), `s` (source) | team, checked against sources |
| `pages[]` | `id, t, tag` ("Day N" unlocks that day), `body, src` | team |
| `tips[]` | `id, text` | team |
| `approaches[]` | `id, name, min, hint`: the seven ways to explain | team (fixed) |
| `intake[]` | `q, a[3]`: the questions that set the blind spot | team |
| `blind[]` | `id` (sofia/alex/daniel), `who, t, b, page` | team |
| `upgrades[]` | `id, label, desc, price, room` (flat / nonna); gifts also have `gift, day, giver, need` (a rule token, e.g. `prev:bruno1:correct`) | team |

## dayN.json

| Key | Meaning |
|---|---|
| `day, name, weekday, title, intro, introLine, rule, newPage` | the day card and today's rule page |
| `open, close` | the shift in minutes after midnight (510 = 08:30) |
| `startSavings, eveningActions, bills[]` | the economy |
| `testCap` | lab tests allowed in the whole day (Day 3 onwards: 4; 0 = no cap) |
| `queue[]`, `waiting[]` | case ids in order, and the look ids seated in the waiting room |
| `cases[]` | the patients (below) |
| `cutscenes[]` | `id, kind` (phone / kitchen / browser), `where, thought, note, music, posts[] or bits[]` |
| `events[]` | visitors who are not patients (Marco on Days 2 and 4), or phone calls when `actor` is empty (Day 4: the boiler), with `choices[]` that set flags and may cost `money` |
| `town[]` | what each glowing object says: `id, phase` (morning/evening/any), `lines[]`, `alt[]` (conditional lines), `once, clue, spot, evening` (uses an evening action), `effect` (rested / journals / mood), `action` (newspaper / chair / laptop / board / bed) |
| `board[]` | evening cork-board rules: `need[]` (clues) → `lines`, `result`, `clue` |
| `laptop` | evening browser page and the forum post that depends on a persona's result |
| `paper, tomorrow` | the morning newspaper and the end-of-day teaser |
| `tutorial[]` | Day 0 only: `who, text, until` (event), `highlight` (UI element), `objective` (town marker), `button` |
| `tipsOn[]` | which general tips may appear today |

## A case

| Field | Who writes it | Notes |
|---|---|---|
| `id, who, name, age, job, persona, skill, domain{k,from}` | team | `persona` = sofia / alex / daniel for LLM personas; `domain` is the HLS-EU domain and its score out of 12 |
| `enter`, `complaint`, `complaintEmo` | **LLM (persona)** | opening line; claims marked with `{{ }}` |
| `trustIf[]`, `enterIf[]`, `complaintIf[]`, `startIf[]` | team | conditions on earlier days, such as `prev:sofia1:test:iron` |
| `chips[]` | question by the team, answer `a` by the **LLM** | `items[]` they put on the desk; `emo`; `trust`; `showIf`; `unlock` |
| `items[]` | team (medical facts) | `t` title, `b` body; may contain `[[terms]]` |
| `exams[]`, `tests[]` | team | `min` costs; `ok:false` marks an unnecessary test (−€8) |
| `specials[]` | team, lines by the **LLM** | `walk` (they leave), `end` (ends the visit), `money`, `requires` (a flag) |
| `links[]` | reply `re` by the **LLM**, Elena's `el` by the team | claim → items; `req:true` counts for the outcome and literacy |
| `deductions[]` | team | the Focus hint: `think`, `why`, `hl[]` (what to highlight) |
| `counsel[]` | reaction `re`/`re2` by the **LLM** | rating `best/good/neutral/poor/bad` set by the team; `needs`, `needsAny`, `sticky`, `walkIfLow`, `minigame` |
| `treat[]`, `refer[]` | team | options; `o` fixes the outcome, or empty to use `outcomes` |
| `outcomes[]` | team | first rule whose `need[]` tokens all hold wins; `prefix` + first failing `missing` builds the reason |
| `literacyNeed[]` | team | when a persona's domain rises (default: all required links + a good explanation) |
| `tips[]`, `bookItems[]`, `check`, `hold` | team | tip hooks; Handbook pages that add an item; check card; waiting-room pose |

## Rule tokens

`chip:x` asked · `exam:x` done · `test:x` ordered · `special:x` used · `link:x` claim shown · `item:x` examined · `has:x` on the desk · `book:x` page opened during the visit · `rating:good` / `rating:best` · `portal:ok` · `prev:<case>:<correct|acceptable|mistreatment|walked|literacy|token>` · `flag:x` · `clue:x` · `!token` negation · `a|b` either.

## Economy (code: `Desk.Finish`)

Visit fee +€10 · correct +€10 · acceptable +€4 · trust ≥ 70 +€2 · mistreatment −€30 (the first each day is a warning) · unnecessary test −€8 each · trust < 30 −€6 · Panacea sign-up +€2 (Day 2 deal). Bills come out every evening; two evenings below €0 mean eviction. Focus: 3 a day, 4 when rested (Fibo, kitchen, three comforts in the flat, or an evening with Nonna once her room has two comforts). After a day with three or more correct visits, that day's thank-you gift appears in the flat.

## Added for Days 6 and 7

| Where | Field | Meaning |
|---|---|---|
| case | `limit` | Minutes for an emergency (Nonna: 15). The desk shows a countdown instead of the clock; a correct decision after the limit counts as acceptable |
| case | `late` | The patient is not in the waiting room; they come in through the door when called (Nonna) |
| chip | `clue`, `clueMsg` | The answer gives a mystery clue (Daniel's `rule20`, Benassi's `upsell`) |
| town entry | `action: "cutscene"`, `effect: <cutscene id>` | Plays a cutscene, then the lines and the clue (the livestream on the bar TV) |
| day | `nightCut` | A cutscene that must be seen before the day ends; if missed, it plays at bedtime as a replay on Elena's phone |
| day | `evening` | The line flashed when the evening starts |
| event | `choices[].money`, `effect` | Marco's €5,000: `money` is added to savings, `effect` becomes a flag (`dividend`, `refused`) |

Interactables in Bar Centrale: `nadia`, `espresso` (handled in code: €1, +1 Focus before the shift, once a day), `barpaper`, `bartv`, `bacheca`, `regular`, `door:out`. On Day 7 the square also has `stand` (the Panacea stand).

