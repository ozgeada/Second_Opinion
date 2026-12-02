# Second Opinion · Storyline

A short guide to the story and what each part of the game is for. Day-by-day details for the days that are built are in `Day0_Scheme.md` to `Day5_Scheme.md`.

## The idea in one line

A new doctor in a small town learns that the most dangerous thing in health is not a disease but a convincing wrong claim, and the company behind those claims is run by her missing sister.

## Setting and characters

| Who | Role in the story | What they are for |
|---|---|---|
| **Dr. Elena Marini** (31) | The player. Gifted, got through medical school on scholarships. Takes a one-week trial job in Valdrana, a small rainy town in Lombardy | Her rent, bills and trial contract create pressure: the right choice is not always the most profitable one |
| **Nonna Rosa** (84) | Elena's grandmother, who raised her. Lives in the town care home and takes warfarin (a blood thinner) | Emotional anchor. Her small remarks in the evenings are clues, and she is the final patient |
| **Livia** | Elena's younger sister. Disappeared in 2008, aged 11, after a youth science fair in Milan sponsored by Veridane | The mystery that runs under the whole week |
| **Dr. Benassi** | The old town doctor who suddenly retired | Teaches the game on Day 0 and leaves clues behind |
| **Marco** | Veridane sales rep | Visits on Days 2, 4 and 6 with lunches, free samples and offers. On Day 6 he offers €5,000 to promote the app |
| **Sofia, Daniel, Alex** | The three health-literacy personas | Recurring patients whose earlier conversations change how they act later (see below) |
| **Veridane / Panacea** | A pharma company and its health app | The app's "risk scores" are secretly rigged to sell Veridane supplements |

### The three personas

| Persona | Health-literacy gap | What the player teaches them |
|---|---|---|
| **Sofia** (influencer audience) | Trusts social media and sponsored posts | Checking who pays for a claim, spotting hidden ads, reading labels |
| **Daniel** (anxious, digital) | Gets lost in portals, apps and data permissions | Using official portals, privacy settings, questioning app scores |
| **Alex** (sceptic) | Distrusts doctors, believes "natural" and "independent research" sites | Whether information applies to him, absolute vs relative risk, "natural" is not "safe" |

By Day 7 they bring the clues themselves: Sofia asks "who paid for this post?", Daniel helps older people use the portal, Alex says "I still don't trust you, but now I check."

## How a day works (and what each part is for)

1. **Morning newspaper:** sets the day's theme and a new rule (for example, antibiotics only for confirmed bacterial infections).
2. **Clinic, 5 patients:** for each patient you
   - **ask questions and run exams or tests** to collect evidence (each action costs minutes, max 4 lab tests a day from Day 3);
   - **inspect:** link the patient's claim to the evidence that contradicts it. This is the core health-literacy mechanic;
   - **explain:** pick one of 7 explanation approaches (for example teach-back, a picture, plain numbers) that fits this person;
   - **stamp a decision.**
3. **Outcome:** each visit is rated
   - **Correct:** real problem found, best treatment and explanation;
   - **Acceptable:** the patient is safe, but it was not the best choice;
   - **Mistreated:** the decision could harm the patient (counts as a licence violation).
4. **Trust and pay:** patients pay a fee, and their trust in you goes up or down. Low trust makes them walk out.
5. **Focus:** 3 per day. Spending 1 Focus gives a Deduction (a hint at the key detail). It costs no time. Resting in the evening gives +1 for the next day.
6. **Evening:** pay bills, call Nonna, pin new clues on the board, choose how to rest.

The LLM wrote the persona dialogue offline (saved as JSON). The game rules, not the LLM, decide what is correct, acceptable or mistreatment.

## The week

| Day | Newspaper | Health literacy focus | Mystery clue |
|---|---|---|---|
| **0 · Sun** "Handover" | (tutorial) | Sharing medicines, reading the name and dose on a box | Livia's photo; Panacea billboard with tiny print "not medical advice" |
| **1 · Mon** "First shift" | New doctor arrives | Meet the 3 personas: instructions, source reliability, portals, relevance, red flags | Panacea poster and a Veridane pen in the clinic; 2008 news: Livia vanished after a Veridane-sponsored fair |
| **2 · Tue** "Samples" | Detox tea craze | Antibiotics don't work on viruses, hidden ads, "natural" ≠ safe, absolute vs relative risk | Marco's first visit (samples, €2 per app sign-up); Nonna's care home got Panacea tablets |
| **3 · Wed** "Pilot" | Region launches Panacea pilot | Digital exclusion, rigged app scores, a "reflux" that is really a heart attack | Benassi's torn note: "Panacea scores ≠ patients. Who profits?" |
| **4 · Thu** "Interference" | Record supplement sales | Test results can mislead: biotin distorts thyroid kits, IgG food tests | Marco: "Head office noticed your numbers." The supplement brand belongs to VG Holding |
| **5 · Fri** "Same address" | Mystery donor funds the care home | Reading labels, drug–herb interactions, mini-stroke red flag | Two "opposite" brands share one factory: both are Veridane. A text arrives in the sisters' childhood code |
| **6 · Sat** "The offer" | Veridane CEO visits | Smartwatches are not medicine, sharing antibiotics, even doctors overdose | Marco offers €5,000. On a livestream the CEO taps the sisters' secret rhythm |
| **7 · Sun** "Second Opinion" | Panacea Health Day, Livia's 29th birthday | Returning patients show what they learned | Nonna's final case and the reveal |

The better Elena treats her patients, the more Veridane's sales drop, so the pressure grows each day.

## Finale

Nonna arrives as the last patient with dangerous bleeding: her warfarin mixed with a supplement the Panacea app recommended. Elena saves her. Livia walks in: she is Veridane's CEO, "L. Arden". As a child she was taken into a Veridane gifted programme abroad and shown a forged letter saying her family didn't want her. She secretly funded the care home and chose Valdrana for the pilot because it is home.

## Endings

| Ending | How you reach it | What happens |
|---|---|---|
| **Chiaro** (true ending) | Refuse the €5,000, stay out of debt, keep your licence | The sisters reunite. Six months later Livia launches Chiaro, an honest health-literacy app |
| **The Dividend** | Accept the €5,000 | Nonna survives, but Livia doesn't change. Panacea goes national |
| **Evicted** | Negative balance two evenings in a row | Elena leaves town; the mystery stays unsolved |
| **Suspended** | Three licence violations (mistreatments) | Elena loses the clinic; the pilot is declared a "success" |

## Status

Built and playable: Day 0 to Day 5. Days 6 and 7 (the offer and the finale) come next. If the full week turns out too long, we will shorten it.
