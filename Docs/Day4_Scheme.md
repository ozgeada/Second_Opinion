# Day 4 · Thursday · "Interference"

**Goal:** Home test kits and supplements land on the desk: numbers that are wrong for non-medical reasons. Marco returns with a warning that Veridane is watching your numbers, and the boiler breaks.

| | |
|---|---|
| Shift | 08:30–11:30 (180 min) |
| Focus | 3, or 4 if rested |
| Lab tests | at most 4 for the whole day (Panacea pilot) |
| Evening actions | 2 |
| Bills tonight | €55 |
| Today's rule | Home kits and supplements can distort results. Ask what they take before you trust a number. |
| New Handbook page | *interference* |
| Data | `day4.json` (source: `Tools/content/day4_data.py`) |

## Flow

```mermaid
flowchart TD
    A["08:20 Flat"] --> B["Square: newspaper, shop window, billboard"]
    B --> D["Clinic: sit at the desk"]
    D --> P1["1 Bruno Galli: Trusting a reading: how it was measured"]
    P1 --> P2["2 Sofia Romano: Evaluating reliability: a home test kit"]
    P2 --> P3["3 Irene Lombardi: Judging a test that sounds scientific"]
    P3 --> P4["4 Alex Moretti: Confirmation bias: only reading what agrees"]
    P4 --> Emarco4{"A friendly warning"}
    Emarco4 -->|"Hold your ground"| Emarco4firm["flag marcoFirm"]
    Emarco4 -->|"Promise to ‘think about it’"| Emarco4soft["flag marcoSoft"]
    Emarco4firm --> Jmarco4(( ))
    Emarco4soft --> Jmarco4(( ))
    Jmarco4 --> P5["5 Sergio Bianchi: Everyday visit, a small burn"]
    P5 --> Eboiler{"Your landlord calls"}
    Eboiler -->|"Pay €45 for tonight"| Eboilerpay["flag boilerFixed"]
    Eboiler -->|"Wait until Monday (cold flat: −1 Focus on Friday)"| Eboilerwait["flag cold"]
    Eboilerpay --> Jboiler(( ))
    Eboilerwait --> Jboiler(( ))
    Jboiler --> R["Report, then ledger €55"]
    R --> E["Evening: Nonna, laptop, board, Fibo or kitchen, journals"]
    E --> Z["Bed: Day 5 · Friday · Same address"]
```

## Patients

Everyday visits (no misinformation, just ordinary care) are mixed in so the clinic feels real; they are quicker and give the day a breather.


| # | Patient | Health-literacy skill | Claims to inspect | Best path |
|---|---|---|---|---|
| 1 | Bruno Galli | Trusting a reading: how it was measured | my new wrist monitor said 170, so I took double tablets; It came free with the app, it must be good | reassure: Measured properly, the faulty reading explained, and back to the right dose. |
| 2 | Sofia Romano (persona: sofia) | Evaluating reliability: a home test kit | It says my thyroid is overactive; The app says iodine drops will balance it; It's not an ad, it's a recommendation | order: The biotin found, the gummies paused, and a proper test booked. No iodine for a fake result. |
| 3 | Irene Lombardi | Judging a test that sounds scientific | The test shows I'm intolerant to 23 foods; It's a real lab test, from Switzerland | refer:diet: The IgG test explained, and a safe way back to a full diet. |
| 4 | Alex Moretti (persona: alex) | Confirmation bias: only reading what agrees | colloidal silver kills every germ, it's natural; tetanus shots do more harm than good, I've read the data | treat:booster: The wound examined, his search habit shown to him, and the booster by his own choice. |
| 5 | Sergio Bianchi | Everyday visit: a small burn (no health claim to untangle) | I was going to pop the blister (optional link) | treat:dress: Burn looked at, blister kept, dressing explained, tetanus checked in the file. Antibiotics would be a mistreatment under the Day 2 rule. |

## Clues and story

- **vgholding** (laptop): SOLÉA Wellness Srl · owner: VG Holding SA, Lugano
- Board: vghp + vgholding → **vg_link**
- **pressure** (A friendly warning)

Tomorrow's paper: *Mystery benefactor funds Valdrana care home*
