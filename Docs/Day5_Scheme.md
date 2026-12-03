# Day 5 · Friday · "Same address"

**Goal:** Labels tell more than their makers want. The personas now bring the clues themselves, two 'opposite' brands share one factory, and at night a message arrives in the sisters' childhood code.

| | |
|---|---|
| Shift | 08:30–11:30 (180 min) |
| Focus | 3, or 4 if rested; −1 on Day 5 if the boiler wasn't fixed (minimum 2) |
| Lab tests | at most 4 for the whole day (Panacea pilot) |
| Evening actions | 2 |
| Bills tonight | €55 |
| Today's rule | Read the label: who makes it, what's in it, how much, and the ‘other medicines’ line. |
| New Handbook page | *ingredients* |
| Data | `day5.json` (source: `Tools/content/day5_data.py`) |

## Flow

```mermaid
flowchart TD
    A["08:20 Flat"] --> B["Square: newspaper, shop window, billboard"]
    B --> D["Clinic: sit at the desk"]
    D --> P1["1 Paola Ricci: Everyday visit, the flu jab"]
    P1 --> P2["2 Sofia Romano: Evaluating reliability: spotting a campaign"]
    P2 --> P3["3 Silvia Galli: Reading a supplement label: interactions"]
    P3 --> P4["4 Alex Moretti: Judging case by case, not all-or-nothing"]
    P4 --> P5["5 Ornella Rizzi: Warning signs that pass"]
    P5 --> R["Report, then ledger €55"]
    R --> E["Evening: Nonna, laptop, board, Fibo or kitchen, journals"]
    E --> Z["Bed: Day 6 · Saturday · The offer (coming next)"]
```

## Patients

Everyday visits (no misinformation, just ordinary care) are mixed in so the clinic feels real; they are quicker and give the day a breather.


| # | Patient | Health-literacy skill | Claims to inspect | Best path |
|---|---|---|---|---|
| 1 | Paola Ricci | Everyday visit: the flu jab (no health claim to untangle) | maybe I can't have it with a cold (optional link) | treat:jab: No fever checked first, jab given, normal side effects explained. |
| 2 | Sofia Romano (persona: sofia) | Evaluating reliability: spotting a campaign | Maybe it's just a trend?; the gummies are great for my hair | reassure: She brought the clue, and left knowing exactly how to read the next campaign. |
| 3 | Silvia Galli | Reading a supplement label: interactions | It's herbal, so it can't interact; The app checked it against his medicines | treat:stop: The interaction read off the label and proven by her own diary, the supplement stopped, and his loneliness taken seriously. |
| 4 | Alex Moretti (persona: alex) | Judging case by case, not all-or-nothing | Terra Vera was supposed to be the anti-pharma one; everything is fake: doctors, pharma, naturals, all of it. Nothing can be trusted | reassure: From ‘everything is fake’ to a method: his own measured numbers, case by case. |
| 5 | Ornella Rizzi | Warning signs that pass | Panacea said it's fatigue, rest and try Energy+; it went away, so it's nothing | refer:stroke: The warning signs recognised, the irregular pulse found, and a same-day stroke assessment. |

## Clues and story

- **factory_solea** (solea): The same street as Terra Vera. Alex was right.
- **ginkgo** (nightstand, optional): Elena takes the Memory+ jar and leaves the night nurse a note asking for an INR check on Monday. Panacea's auto-refill sends a new jar on Day 6, so Nonna still bleeds on Day 7; with this clue she arrives milder (see `Storyline.md`, "The Memory+ thread").
- **knight** (photo): ‘Don't sign anything tomorrow. Look after Nonna. — L’
- **arden** (laptop): Registered office: VG Holding SA (Veridane Group)
- Board: factory_solea + vgholding → **one_company**

Tomorrow's paper: *Veridane CEO to visit for the pilot celebration*
