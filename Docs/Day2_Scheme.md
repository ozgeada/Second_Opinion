# Day 2 · Tuesday · "Samples"

**Goal:** yesterday's choices come back. Sofia returns with or without the blood results you ordered, and Alex returns with or without his diary. The region adds a rule: antibiotics only with a confirmed bacterial infection. A Veridane rep offers money for every patient you sign up to Panacea.

| | |
|---|---|
| Shift | 08:30–11:15 (165 min = 1.5 × pars of about 108, rounded up) |
| Focus | 3, or 4 if rested (Fibo, kitchen, or three comforts bought) |
| Evening actions | 2 |
| Bills tonight | €51 |
| New rule and pages | *Antibiotics*, plus *Absolute and relative risk* and *‘Natural’ and ‘detox’ claims* |
| Tips | D2a (new rule), D2b (results come back), D2c (visitors who are not patients) |
| Data | `day2.json` (source: `Tools/content/day2_data.py`) |

## Flow

```mermaid
flowchart TD
    A["08:20 Flat"] --> B["Square: detox tea sold out; 'detox' window and Panacea billboard (spotted)"]
    B --> C["Pharmacy (optional): SOLÉA display, senna"]
    C --> D["Clinic: sit at the desk"]
    B --> D
    D --> P1["1 Giorgio Bassi: new antibiotic rule"]
    P1 --> P2["2 Sofia, back: phone cutscene, the hidden ad"]
    P2 --> P3["3 Alex, back: browser cutscene, licorice tea"]
    P3 --> M{"Marco Sala, Veridane rep"}
    M -->|"take the deal"| MD["flag marcoDeal: +€2 per Panacea sign-up appears at the desk"]
    M -->|"decline"| MX["flag marcoDeclined"]
    MD --> P4["4 Sergio Bianchi"]
    MX --> P4
    P4 --> P5["5 Marta Leone"]
    P5 --> R["Report, then ledger €51"]
    R --> E["Evening"]
    E --> E1["Care home: Nonna's new tablet runs Panacea (clue: tablet)"]
    E --> E2["Laptop: Marco's profile (clue: VG Health Partners)"]
    E --> E3["Board: card + samples, the question 'why give away detox tea?'"]
    E --> E4["Fibo, kitchen (rested), journals (Day 3 page)"]
    E1 --> Z["Bed: end of the demo (Day 3 teaser)"]
    E2 --> Z
    E3 --> Z
    E4 --> Z
```

## Patients

| # | Patient | Skill or domain | Claims, then evidence | Best explanation | Correct stamp | Mistakes |
|---|---|---|---|---|---|---|
| 1 | Giorgio Bassi, 31, mechanic | Expects antibiotics | "antibiotics always fix it" vs **rapid strep negative** (required); "went away in a week" vs throat exam | Plain summary | Reassure + strep test + link + good explanation | Prescribe antibiotics anyway (**mistreatment** under the new rule) |
| 2 | **Sofia Romano** · persona | Evaluating reliability: the hidden #ad | "just herbs" vs senna on the box (required); "she's not sponsored" vs her own discount code (required); "toxins leaving" vs standing blood-pressure drop | Visual card | Treat: stop the tea, fluids, iron (if Day 1 ordered the iron test); otherwise Order the iron test today | Approve a "gentler" detox (mistreatment) |
| 3 | **Alex Moretti** · persona | Relevance: "natural" means safe | "100% natural, lowers pressure" vs **licorice root** and the small print (required); "it's working" vs his diary, 148 → 156 (only if he got the diary on Day 1) | Show the evidence (vitals first) | Order: 2-week diary without the tea | Reassure (false reassurance); "conspiracy factory" or Doctor's orders: he walks out |
| 4 | Sergio Bianchi, 47, electrician | Evaluating reliability | "no sponsors" vs the podcast's capsule sponsor (required); "cholesterol is a myth" vs LDL 4.9 + father's heart attack at 52 (required) | Show the evidence: absolute risk 9 → 6 → 4 in 100 | Treat: restart the statin with his agreement | Reassure, or switch to the capsules (mistreatment) |
| 5 | Marta Leone, 36, shop owner | Absolute vs relative risk | "cuts heart risk by 50%" vs the small print: 2 → 1 in 1,000, in over-65s with heart disease (required); "perfect for me" vs her profile | Visual card (1,000 dots) | Reassure + link + good explanation | Cholesterol test "to be safe" (unnecessary, −€8) |

**Yesterday's choices in today's rules:**

- `prev:sofia1:test:iron` puts her blood results on the desk.
- `prev:sofia1:literacy` raises her trust.
- `prev:alex1:test:diary` brings his diary.
- `prev:alex1:literacy` or `prev:alex1:walked` sets his trust.

## Marco's offer (story and economy)

```mermaid
flowchart LR
    V["Marco: lunch, SOLÉA samples, €2 per Panacea sign-up"] --> Q{"Your choice"}
    Q -->|"Take the deal"| A["New desk action for Sergio and Marta: sign up to Panacea, +€2 each, −4 trust"]
    Q -->|"Decline"| B["Card left anyway"]
    A --> C["Clues: card + samples"]
    B --> C
    C --> D["Evening board: why would pharma give away detox tea? Laptop: VG Health Partners"]
```

The deal is easy money, but it uses patients' data, and the story remembers it as the `marcoDeal` flag for the later days.

## Timing

| Patient | Par (min) |
|---|---|
| Giorgio | 24 (strep test 5) |
| Sofia | 21–23 (+2 if the iron test is still needed) |
| Alex | 30 (vitals 3, two links, diary 2, evidence 8) |
| Sergio | 25 |
| Marta | 16–18 |
| **Total** | **about 118** of 165 |

## Town and evening beats

| Place | Morning | Evening |
|---|---|---|
| Square | Bruna: the detox tea sold out; window: "flush out toxins" (spotted); billboard: score "not medical advice" (spotted) | night |
| Pharmacy | detox tea sold out; SOLÉA display: senna (spotted); antibiotics leaflet | the tea is back tomorrow |
| Care home | visiting from 16:00 | Nonna's Panacea tablet suggests a supplement (clue: tablet) |
| Flat | photo, board shows the Veridane string | laptop: Marco Sala, formerly VG Health Partners, Lugano (clue); board; Fibo; kitchen; journals: Wednesday's directive |

## Why this day matters for the course

- **Personalisation:** results depend on Day 1 tokens, the intake blind spot and the deal flag.
- **Health literacy:** the hidden #ad (Sofia), "natural" ≠ safe (Alex), and absolute vs relative risk (Sergio, Marta) map onto the HLS-EU domains.
- **LLM link:** every line was drafted per persona offline and approved into the JSON. The rules engine, not the LLM, decides what is medically correct.
