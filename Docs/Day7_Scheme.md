# Day 7 · Sunday · "Second Opinion"

**Goal:** Panacea Health Day fills the square with Veridane's blue stands, and it is Livia's 29th birthday. The patients Elena taught come back to show what they learned. Nonna is the last patient: a timed emergency. Then the reveal, the reunion and the ending.

| | |
|---|---|
| Shift | a Sunday session, 09:00–12:00; Nonna is always seen, even after closing time |
| Focus | 3, or 4 if rested; +1 with a morning espresso |
| Nonna's case | a 15-minute countdown replaces the clock; slower than that turns "correct" into "acceptable" |
| Bills | €55, then the finale |
| Today's rule | A short Sunday session. In an emergency, the clock becomes a countdown: ask, examine, decide. |
| New Handbook page | *emergency* (Bleeding on a blood thinner) |
| Data | `day7.json` (source: `Tools/content/day7_data.py`) |

## Flow

```mermaid
flowchart TD
    A["08:40 Flat"] --> B["Square: Panacea stands, billboard, window · Bar Centrale"]
    B --> D["Clinic: sit at the desk"]
    D --> P1["1 Sofia: who paid for this post?"]
    P1 --> P2["2 Alex: my own numbers, case by case"]
    P2 --> P3["3 Daniel: helping others the safe way (proxy access)"]
    P3 --> P4["4 Paola: no red flags, no scan"]
    P4 --> P5["5 Nonna: bleeding on warfarin, 15 minutes"]
    P5 --> L["Livia walks in: her emergency contact"]
    L --> R["Report, then ledger"]
    R --> F["Finale: reunion (or 'close'), epilogue, ending screen"]
```

## Patients

| # | Patient | What they show | Claims to inspect | Best path |
|---|---|---|---|---|
| 1 | Sofia Romano (persona) | She finds the payer herself: a referral link and Bright Lane Media's watermark | "probably nobody paid"; "it's free" | Let her check (inspect link), keep the iron for three months |
| 2 | Alex Moretti (persona) | Properly measured home readings, average 132/82 | "I still don't trust any of you"; "one cup can't hurt" | Clinic reading, the licorice on the label, keep amlodipine, no tea |
| 3 | Daniel Conti (persona) | Becomes Valdrana's digital buddy | "I keep their passwords in my notebook" | Proxy access with written consent: one login each |
| 4 | Paola Ricci | Deleted Panacea; headaches gone | "a brain scan, just to be sure" | Quick neurological check, no red flags, no scan |
| 5 | Nonna Rosa (late arrival, timed) | Bleeding on warfarin; the app said "dry air" | "the tablet says it's dry air"; "I took my Memory+ like the care plan says" | INR (7.2, or 4.8 with the `ginkgo` clue), the label's "not with anticoagulants", ambulance with the list, bottle and log |

## The finale

- **Livia** arrives after Nonna's case as her "anonymous benefactor" emergency contact; Elena either lays out the evidence (`confront`) or takes her to the hospital (`together`).
- **Reunion:** `reunion` if Nonna's case was correct or acceptable, `reunion_close` otherwise (Livia called the ambulance herself).
- **Epilogue and ending:** `dividend` flag → *The Dividend*; otherwise five or more red strings on the board → *Chiaro*, fewer → *Chiaro, after a long silence*.
- The ending screen shows the three personas' health-literacy bars from Monday to Sunday (in The Dividend they fall six months on), the week's correct visits, claims spotted, clues found and red strings.
