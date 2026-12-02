# Day 3 · Wednesday · "Pilot"

**Goal:** The region launches the Panacea app. Patients arrive with app reports and scores, the lab takes only 4 tests from you all day, and Benassi's torn note in the desk drawer asks: who profits?

| | |
|---|---|
| Shift | 08:30–11:30 (180 min) |
| Focus | 3, or 4 if rested |
| Lab tests | at most 4 for the whole day (Panacea pilot) |
| Evening actions | 2 |
| Bills tonight | €55 |
| Today's rule | Panacea pilot: lab tests capped at 4 a day. An app report is not a diagnosis. |
| New Handbook page | *panacea* |
| Data | `day3.json` (source: `Tools/content/day3_data.py`) |

## Flow

```mermaid
flowchart TD
    A["08:20 Flat"] --> B["Square: newspaper, shop window, billboard"]
    B --> D["Clinic: sit at the desk"]
    D --> P1["1 Gino Ferri: Accessing care without an app"]
    P1 --> P2["2 Sofia Romano: Evaluating reliability: a score from an app"]
    P2 --> P3["3 Luca Ferraro: Knowing when an app is the wrong tool"]
    P3 --> P4["4 Daniel Conti: Questioning an app's score"]
    P4 --> P5["5 Davide Greco: Evaluating a shared post"]
    P5 --> R["Report, then ledger €55"]
    R --> E["Evening: Nonna, laptop, board, Fibo or kitchen, journals"]
    E --> Z["Bed: Day 4 · Thursday · Interference"]
```

## Patients

| # | Patient | Health-literacy skill | Claims to inspect | Best path |
|---|---|---|---|---|
| 1 | Gino Ferri | Accessing care without an app | the letter says I need the app, or I can't see a doctor; I'm too old for all this | treat:renew: Tablets renewed, the paper route shown in his own letter, and a way to book that fits him. |
| 2 | Sofia Romano (persona: sofia) | Evaluating reliability: a score from an app | Panacea says my stress score is 87. That's HIGH risk; it says I need a full hormone panel, six tests; It's the app, it's neutral | reassure: The score shown for what it is, the sharing unticked by her own hand, and a simple plan. |
| 3 | Luca Ferraro | Knowing when an app is the wrong tool | Panacea says it's reflux, low risk; I just need something for the heartburn; it never asked about my arm | refer:er: The warning signs taken seriously, an ECG in minutes, and an ambulance instead of an app's ‘low risk’. |
| 4 | Daniel Conti (persona: daniel) | Questioning an app's score | Panacea scored my diabetes risk at 92, VERY HIGH; everyone I know scored high | reassure: His measured numbers over the app's score, the pattern exposed, and a plan he chose. |
| 5 | Davide Greco | Evaluating a shared post | pills are a lifetime subscription | treat:restart: Measured properly, the sponsor behind the post exposed, and tablets restarted by his own choice. |

## Clues and story

- **note** (drawer): ‘Panacea scores ≠ patients. Who profits?’
- **method** (laptop): How is my score calculated?
- Board: note + tablet → **rigged_question**

Tomorrow's paper: *Record supplement sales across Lombardy*
