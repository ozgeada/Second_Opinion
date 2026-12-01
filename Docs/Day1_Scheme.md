# Day 1 · Monday · "First Shift"

**Goal:** the first real shift. Five patients, the clock running, no coach. The three LLM personas (Sofia, Daniel, Alex) each test one health-literacy domain.

| | |
|---|---|
| Shift | 08:30–11:30 (180 min; the par times add up to about 143 min) |
| Savings at start | €80 (carried over from Day 0 in a full playthrough) |
| Focus | 3, or 4 if rested |
| Evening actions | 2 |
| Bills tonight | €51 (rent 16, groceries 8, heating 5, student loan 10, Nonna's care home 10, phone 1, Fibo 1) |
| New rule and page | *Red flags* (headaches) |
| Tips | G1–G21 (first time only; can be switched off) |
| Data | `day1.json` (source: `Tools/content/day1_data.py`) |

## Flow

```mermaid
flowchart TD
    A["08:20 Flat: morning"] --> B["Square: kiosk paper, window and billboard claims"]
    B --> C["Clinic: poster and drawer clues, sit at the desk"]
    C --> P1["1 Bruno Galli"]
    P1 --> P2["2 Sofia Romano: phone cutscene first"]
    P2 --> P3["3 Daniel Conti: kitchen cutscene first"]
    P3 --> P4["4 Alex Moretti: browser cutscene first"]
    P4 --> P5["5 Paola Ricci: no guidance"]
    P5 --> R["Report: results, persona literacy, check cards"]
    R --> L["Ledger: €51 of bills"]
    L --> E["Evening square (rain, night)"]
    E --> E1["Care home: Nonna (mood)"]
    E --> E2["Flat: laptop, the 2008 news (clue: the fair)"]
    E --> E3["Flat: cork board connects pen + poster + fair"]
    E --> E4["Flat: Fibo or kitchen (rested), journals (Day 2 page)"]
    E1 --> Z["Bed: blind spot, clue board, tomorrow's paper"]
    E2 --> Z
    E3 --> Z
    E4 --> Z
```

## Patients

| # | Patient | Skill or persona domain | Claim, then evidence | Best explanation | Correct stamp | Common mistakes |
|---|---|---|---|---|---|---|
| 1 | Bruno Galli, 72 | Reading medicine instructions | "like the box says": all three at once vs the box, *1 tablet every 8 hours* | Teach-back | Reassure + vitals + link | Stop the tablets, or add a pill for dizziness (mistreatment) |
| 2 | **Sofia Romano**, 27 · persona | Evaluating reliability (6/12) | "eight hours every night" vs screen time (1:40 to 7:12); "everyone's talking about it" vs the post's discount code | Visual card | Order: blood count + ferritin | Adrenal supplement or energy pills (mistreatment); hormone or saliva tests (unnecessary, −€8) |
| 3 | **Daniel Conti**, 48 · persona | Operational and navigation (6/12) | "ready in the Panacea app" vs the regional portal | Step-by-step demo: the portal minigame (untick sharing) | Reassure + portal OK | "Install the app, accept everything" ends the visit (mistreatment) |
| 4 | **Alex Moretti**, 38 · persona | Determining relevance (6/12) | "Independent research" vs the shop link; "machines are rubbish" vs two careful readings | Show the evidence (needs vitals first) | Order: 1-week home diary | Reassure (false reassurance); "conspiracy theory" or Doctor's orders: he walks out |
| 5 | Paola Ricci, 44 | Information searching | "brain tumour" vs normal exam + Red flags page | Plain summary with "come back at once if" | Reassure + exam + red flags checked | Daily strong painkillers (mistreatment); brain scan (unnecessary) |

### How a persona's literacy rises

The literacy domain goes up one step (for example 6 → 7 of 12) when **all required links are shown**, the explanation was rated good or best, and the player did not lean on authority (Doctor's orders is "sticky"). For Daniel the requirement is the portal walkthrough (`portal:ok`).

### Persona visit, generic

```mermaid
flowchart LR
    C["Cutscene: what they saw last night"] --> CI["Call in (2 min)"]
    CI --> Q["Ask (3 min each)"]
    Q --> I["Items on the desk"]
    I --> X["Inspect: claim to item (2 min)"]
    X --> EXP["Explain (1 to 10 min)"]
    EXP --> ST["Stamp (2 min)"]
    ST --> OUT["Outcome: fee, trust, literacy, check card"]
    Q -. "stuck" .-> D["Deduction (1 Focus)"]
    D -.-> X
```

## Timing

| Patient | Par (min) | Notes |
|---|---|---|
| Bruno | 22 | call 2, 2 questions 6, box 1, link 2, vitals 3, teach-back 6, stamp 2 |
| Sofia | 30 | 3 questions, exam, 1–2 links, iron test 2, visual 4 |
| Daniel | 31 | the portal demo takes 10 min |
| Alex | 35 | vitals 3 + evidence 8 + diary |
| Paola | 25 | exam + Red flags page (1 min) |
| **Total** | **143** | shift 180 min: about 35 min of slack for exploring |

## Town and evening beats

| Place | Morning | Evening |
|---|---|---|
| Flat | photo, board (shows Livia's pin if pinned on Day 0), laptop "later" | laptop (2008 news: girl missing after the Veridane-sponsored fair), board, Fibo, kitchen, journals |
| Square | Bruna (remembers Day 0 if it went well), kiosk paper, SOLÉA window (spotted), Panacea billboard (spotted) | rain, a walker |
| Clinic | poster (clue), drawer: a Veridane pen (clue), chair starts the shift | closed |
| Pharmacy | pharmacist, SOLÉA display (spotted), leaflets | pharmacist |
| Care home | visiting from 16:00 | Nonna: Livia would turn 29 on Sunday (mood) |

**Clues:** `pen`, `poster` (clinic), `fair` (laptop), then the board connects them into `veridane1`.

## Economy check

A strong day earns about €100 (5 × €10 fees + correct bonuses + satisfied patients). After €51 of bills the savings grow; two mistakes plus unnecessary tests can push a careless player towards debt, and two evenings below €0 mean eviction.
