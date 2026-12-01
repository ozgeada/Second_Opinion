# Day 0 · Sunday · "Handover" (tutorial)

**Goal:** teach every mechanic in about 10 minutes, with two practice patients, before the real days start. The player can skip Day 0 from the main menu.

| | |
|---|---|
| Clock | 14:00–15:00 (the tutorial never forces the clinic to close) |
| Savings at start | €50 |
| Focus | 3 |
| Patients | 2: Signora Bruna (landlady) and Ada Ferraro |
| Coach | Dr. Benassi, the retiring doctor, stands by the desk and talks you through it |
| Evening actions | 1 |
| Bills tonight | €14 (groceries 8, heating 4, phone 1, Fibo 1) |
| New Handbook pages | *Reading a medicine label*, *How you are paid* |
| Data | `Assets/StreamingAssets/Data/day0.json` (source: `Tools/content/day0_data.py`) |

## What the player learns, in order

| # | Mechanic | Where | What the player does |
|---|---|---|---|
| 1 | Walking and the camera | Flat | WASD or click the floor; drag to turn, wheel to zoom |
| 2 | Using things and finding clues | Flat | Use the photo of Livia, which becomes the first clue |
| 3 | Spotting disclaimers (small print) | Square | Read the Panacea billboard and its small print, which counts as a spotted claim |
| 4 | Doors and the goal marker | Square → Clinic | Follow the amber marker and the edge arrow |
| 5 | The HUD | Desk | Clock, Focus and money. Every action costs minutes; reading is free |
| 6 | Asking questions | Bruna | Ask "What pills exactly?" (3 min). Items appear on the desk |
| 7 | Examining items | Bruna | Open the blister pack (1 min) |
| 8 | Keeping the patient happy (trust) | Bruna | The trust bar rises with good questions and the right explanation |
| 9 | Explaining in a way they can take in | Bruna | Bruna likes the **Visual card** |
| 10 | Stamping a decision | Bruna | Reassure and educate |
| 11 | Earning money | Outcome card | Visit fee + correct handling + satisfied patient; mistakes cost |
| 12 | Discrepancies (inspect mode) | Ada | Press Space, click her claim "my heart pills, from my box", then the pill box |
| 13 | Exams | Ada | Vitals (3 min): pulse 52 |
| 14 | Focus and Deductions | Ada | Spend 1 Focus for a hint; costs no time |
| 15 | The Handbook | Ada | Open *Reading a medicine label* (1 min during a visit) |
| 16 | Teach-back | Ada | She says the plan back to you |
| 17 | Treat stamp with an option | Ada | Her own 2.5 mg tablets |
| 18 | The report | End of shift | Results, trust, check cards |
| 19 | Bills | Ledger | €14 out of the day's earnings |
| 20 | Spending money | Shop | Small comforts for the flat: three of them make Elena wake up rested |
| 21 | Connecting clues | Flat, evening | Pin Livia's photo on the cork board |
| 22 | Evening actions | Flat, evening | Rest with Fibo (+1 Focus tomorrow) or read the journals (tomorrow's page early) |

## Flow

```mermaid
flowchart TD
    A["New game: 6 intake questions (blind spot)"] --> B["Day 0 intro card"]
    B --> C["Flat: walk, use the photo (clue: Livia)"]
    C --> D["Square: billboard small print (spotted claim)"]
    D --> E["Clinic: talk to Dr. Benassi"]
    E --> F["Sit at the desk: HUD tour"]
    F --> G["Patient 1: Signora Bruna"]
    G --> H["Outcome card: how you are paid"]
    H --> I["Patient 2: Ada Ferraro"]
    I --> J["Close the clinic: report"]
    J --> K["Ledger: bills"]
    K --> L["Shop: small comforts"]
    L --> M["Evening square"]
    M --> N["Flat: pin the photo on the cork board"]
    N --> O["One evening action: Fibo or journals"]
    O --> P["Bed: end of Day 0, save, then Day 1"]
```

## Patient 1 · Bruna Riva, 76 · "Sharing medicines"

```mermaid
flowchart LR
    S["Complaint: sleeps well on her neighbour's herbal pills, bumped into the wardrobe"] --> Q1["Ask: What pills exactly?"]
    Q1 --> IT["Item: blister pack, zolpidem 10 mg, dispensed for Anna Conti"]
    IT --> EX["Examine the blister (1 min)"]
    EX --> EXP["Explain: Visual card (best)"]
    EXP --> ST["Stamp: Reassure and educate"]
    ST --> OK["Correct: +€10 fee, +€10 handling, +€2 if trust >= 70"]
```

| | |
|---|---|
| Claim | {{c_herbal}} "her little herbal pills" vs the blister pack (link not required) |
| Best approaches | Visual card (best), Teach-back, Plain summary (good). Doctor's orders lowers trust |
| Correct | Reassure + blister examined + good explanation |
| Mistreatment | Treat → prescribe her own sleeping pills |
| Par | about 15 min |
| Check card | A pill that helped a neighbour was prescribed for the neighbour. Ask your own doctor. |

## Patient 2 · Ada Ferraro, 79 · "Reading labels"

```mermaid
flowchart LR
    S["Complaint: dizzy and slow, takes her heart pills from her box"] --> L["Inspect: link 'my heart pills, from my box' to the pill box"]
    L --> V["Exam: vitals, pulse 52"]
    V --> D["Deduction (1 Focus): read names and strengths"]
    D --> B["Handbook: Reading a medicine label"]
    B --> T["Explain: Teach-back (best)"]
    T --> ST["Stamp: Treat, her own 2.5 mg tablets"]
```

| | |
|---|---|
| Claims | {{c_mine}} "my heart pills, from my box": the box is her late husband's bisoprolol **10 mg** (required link). {{c_fine}} "Otherwise I'm fine" vs vitals |
| Correct | Treat:own + link c_mine + vitals + good explanation |
| Mistreatment | Reassure (she keeps taking 4× her dose), or Treat → stop all heart pills |
| Par | about 22 min |
| Check card | Read the name and the strength on every box, even if it looks like yours. |

## Economy shown on Day 0

| Line | Amount |
|---|---|
| Visit fee (every stamped patient) | +€10 |
| Correct / acceptable handling | +€10 / +€4 |
| Satisfied patient (trust 70 or more) | +€2 |
| Mistreatment (first of the day is a written warning) | −€30 |
| Unnecessary test | −€8 |
| Formal complaint (trust under 30) | −€6 |
| Bills tonight | −€14 |
| Shop: plant €8, string lights €12, photo frame €6, bed for Fibo €10 | optional |

A perfect Day 0 earns about €44, so the player can afford one or two comforts and still go into Day 1 with savings.

## Course link (Lab00 tetrad)

- **Mechanics:** time as the scarce resource, trust, money, links between claims and evidence.
- **Story:** handover from Dr. Benassi; the first clue about Livia.
- **Aesthetics:** a warm flat, rain and a teaching voice.
- **Technology:** the step machine reads `tutorial` from the JSON and waits for game events such as `callIn`, `chip:pills` or `stamp`.
