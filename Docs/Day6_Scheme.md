# Day 6 · Saturday · "The offer"

**Goal:** Devices and leftovers are not prescriptions. A smartwatch hid high blood pressure, a cousin's antibiotics caused a rash, and even a doctor doubled a dose. Over the shift: an audit. At closing: Marco's €5,000. In the evening: the Veridane CEO taps the sisters' rhythm on live TV.

| | |
|---|---|
| Shift | 08:30–12:00 (210 min) |
| Focus | 3, or 4 if rested; +1 with a morning espresso at Bar Centrale |
| Lab tests | at most 4 for the whole day (Panacea pilot) |
| Evening actions | 2 |
| Bills tonight | €55 |
| Today's rule | Devices and leftovers are not prescriptions: a smartwatch score is not a diagnosis, and antibiotics are never shared. |
| New Handbook page | *devices* (Devices, leftovers and doses) |
| Data | `day6.json` (source: `Tools/content/day6_data.py`) |

## Flow

```mermaid
flowchart TD
    A["08:20 Flat"] --> B["Square: La Voce, billboard, window · Bar Centrale (espresso, gossip)"]
    B --> D["Clinic: sit at the desk"]
    D --> P1["1 Carla Fumagalli: a smartwatch is not a medical test"]
    P1 --> EV1["Phone: the Agency's audit (clue: audit)"]
    EV1 --> P2["2 Daniel Conti: where to report a problem (clue: rule20)"]
    P2 --> P3["3 Giorgio Bassi: never share antibiotics"]
    P3 --> P4["4 Nadia Rinaldi: everyday visit, a sore thumb"]
    P4 --> P5["5 Dr. Benassi: more is not faster (clue: upsell)"]
    P5 --> M["Marco: €5,000. Accept (flag dividend) or refuse"]
    M --> R["Report, then ledger €55"]
    R --> E["Evening: Nadia waves from the bar · the livestream (clue: arden_tap) · Nonna's lilies · board"]
    E --> Z["Bed (the livestream replay plays on the phone if it was missed)"]
```

## Patients

| # | Patient | Health-literacy skill | Claims to inspect | Best path |
|---|---|---|---|---|
| 1 | Carla Fumagalli, 66, retired bank clerk | A smartwatch is not a medical test | "my heart is perfect: heart score 98"; "I stopped my pressure pills" | Cuff readings (172/98), the watch's own small print, restart amlodipine with home readings |
| 2 | Daniel Conti (persona: daniel) | Navigation: where to report a problem | "tonight I post it on every forum" | Look at his improving HbA1c, then send his proof to the Agency's complaint form and the privacy authority first (options or demo) |
| 3 | Giorgio Bassi (return from Day 2) | Never share antibiotics | "antibiotics are antibiotics"; "I should finish the box" | Check for swelling and breathing, stop the amoxicillin, antihistamine, record a possible allergy |
| 4 | Nadia Rinaldi, 29, barista | Everyday visit: a sore wrist | "I need an X-ray"; "I'll push through" | Wrist exam (De Quervain's), no X-ray, thumb splint, gel and a two-handed grip |
| 5 | Dr. Benassi, 69, retired doctor | More is not faster: overdose risks | "I doubled my colchicine, more is faster"; "it's just the flare" | Name the overdose from the label, stop colchicine, bloods today, clear reasons to go to hospital |

## Clues and story

- **audit** (phone, after Carla): the Agency is reviewing Elena's numbers.
- **rule20** (Daniel's question about his method): Panacea's "+20 unless you buy" rule.
- **upsell** (Benassi, "Why did you really retire?"): page 14 of the partner manual, the "upsell module".
- **arden_tap** (bar TV in the evening, or the replay at bedtime): the CEO taps the knight's-move rhythm.
- **arden_bio** (laptop): L. Arden joined Veridane's gifted programme at eleven.
- **ginkgo** (Nonna's nightstand, second chance): the auto-refill sent the Memory+ jar back; Elena takes it.
- Board: arden_tap + knight → **livia**; upsell + rule20 → **upsell_proof**.
- Nonna: "A lady brought me lilies today. She had your mother's eyes."
- Marco's offer: **accept** gives €5,000 and the flag `dividend` (The Dividend ending); **refuse** sets `refused`.

Tomorrow's paper: *Panacea Health Day in the square today*
