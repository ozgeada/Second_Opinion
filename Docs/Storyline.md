# Pronto, Dottoressa? · Storyline

*(Working title: Second Opinion.)*

A short guide to the story and what each part of the game is for. Day-by-day details are in `Day0_Scheme.md` to `Day7_Scheme.md`.

## The idea in one line

A new doctor in a small town learns that the most dangerous thing in health is not a disease but a convincing wrong claim, and the company behind those claims is run by her missing sister.

## Setting and characters

| Who | Role in the story | What they are for |
|---|---|---|
| **Dr. Elena Marini** (31) | The player. Gifted, got through medical school on scholarships. Takes a one-week trial job in Valdrana, a small town in the Lombard pre-Alps above a lake | Her rent, bills and trial contract create pressure: the right choice is not always the most profitable one |
| **Nonna Rosa** (84) | Elena's grandmother, who raised her. Lives in the town care home and takes warfarin (a blood thinner) | Emotional anchor. Her small remarks in the evenings are clues, and she is the final patient |
| **Livia** | Elena's younger sister. Disappeared in 2008, aged 11, after a youth science fair in Milan sponsored by Veridane | The mystery that runs under the whole week |
| **Dr. Benassi** | The old town doctor who suddenly retired | Teaches the game on Day 0 and leaves clues behind |
| **Marco** | Veridane sales rep | Visits on Days 2, 4 and 6 with lunches, free samples and offers. On Day 6 he offers €5,000 to promote the app |
| **Sofia, Daniel, Alex** | The three health-literacy personas | Recurring patients whose earlier conversations change how they act later (see below) |
| **Veridane / Panacea** | A pharma company and its health app | The app's "risk scores" are secretly rigged to sell Veridane supplements |

### The three personas

These three are the course's Health Literacy personas, voiced by the persona LLMs. The cards in `Tools/llm/personas/*.md` are the single source for who they are; the game data, the LLM prompts and these docs all follow them.

| | **Sofia Romano** | **Daniel Conti** | **Alex Moretti** |
|---|---|---|---|
| Who | 27, marketing specialist from Milan, staying with family in Valdrana | 48, maths teacher in Valdrana | 38, freelance graphic designer in Valdrana |
| Weakest HLS-EU domain | Evaluating reliability, 6/12 | Operational and navigation skills, 6/12 | Determining relevance, 6/12 |
| Gap in one line | Views and likes feel like proof | Superb reasoning, locked out by portals, logins and permissions; guards his privacy | "Natural" means safe; distrusts doctors and pharma; reads only what agrees |
| How they talk | Fast, friendly, a bit dramatic, glances at her phone ("literally", "honestly") | Precise, dry, polite; ends a plan with "Correct?"; likes tables | Sharp, sarcastic, defensive at first; respects labels and numbers |
| Explanations that work | Visual card (best), plain summary, teach-back | Options and risks side by side, show the evidence, step-by-step demo for portals | Show the evidence (best), options and risks, respectful teach-back |
| What loses them | Long evidence (she drifts back to her phone) | Vague reassurance, short answers without reasoning, "just install the app" | Doctor's orders, authority, "conspiracy" (he walks out) |
| Visits in this build | Days 1, 2, 3, 4, 5, 7 | Days 1, 3, 6, 7 | Days 1, 2, 4, 5, 7 |
| What the player teaches them | Who pays for a claim, hidden ads and codes, reading labels | Official portal instead of the app, unticking data sharing, measured numbers over app scores | Whether a claim applies to him, absolute vs relative risk, "natural" is not "safe", case-by-case checking |

Their growth shows in the data: once taught, Sofia stops drifting during evidence (Day 4 neutral, Day 5 good) and brings the agency clue; Daniel exposes the rigged score; Alex moves from "everything is fake" to checking case by case.

By Day 7 they bring the clues themselves: Sofia asks "who paid for this post?", Daniel helps older people use the portal, Alex says "I still don't trust you, but now I check."

## Valdrana

Valdrana's Piazza del Duomo is the hub (scroll all the way out, or press V, for a bird's-eye view): the church and its bell tower (the tower clock shows the game's time), the clinic ("Ambulatorio"), the pharmacy, the town hall with the town's name across its front, Bar Centrale with tables outside on dry days, the care home and Elena's building. The hill town climbs behind it; the parapet looks down on the lower town and the lake. A town sign at the parapet reads VALDRANA. La Voce's kiosk, with the day's headline on a board, and the Panacea billboard stand in front of the town hall.

**Bar Centrale** is where the town talks. Nadia the barista (29, she becomes a patient on Day 6 with a barista's sore thumb), Signor Aldo at the first table, the TV, today's La Voce on the counter and a notice board. An espresso costs €1 and gives +1 Focus for the morning's shift. Aldo's and the notice board's claims are spotted like any other. The mystery runs through the bar too: Marco's twelve focacce (Day 2), Benassi's last morning (Day 3), Marco on the phone to Lugano (Day 4), a woman in a grey coat asking whether Elena is kind (Day 5, a clue that the board links to the coded message), and the Veridane livestream on the bar TV on Saturday evening (if Elena misses it, the replay finds her on her phone at bedtime).

**Claims and clues are different things.** Claims (orange markers, counted in the HUD) are misleading health claims around town: practice for the clinic. Clues (pink markers, counted separately) belong to the Livia and Veridane mystery and are connected on the cork board at home.

The weather changes through the week: Sunday sun, Monday rain, a grey Tuesday after the rain, a cold bright Wednesday, Thursday fog, Friday's first snow (Saturday sun, Sunday snow in the full week). Now and then (Days 1, 3, 4, 5) someone in town opens with a line about it.

Not every patient carries a misleading claim: everyday visits (Sergio's small burn on Day 4, Paola's flu jab on Day 5, Nadia's sore thumb on Day 6) sit among the health-literacy cases, as in a real clinic. At the desk the camera is Elena's own eyes, so the patient's face and reactions stay in view.

## Home, Fibo and Nonna's room

- **Fibo** naps on the bed in the morning, wanders the flat, comes to Elena now and then, and when she goes to bed he jumps up and curls at her feet.
- **The evening shop** has two tabs: Elena's flat (three comforts and she wakes up rested, +1 Focus) and Nonna's room at the care home (two or more, and an evening with Nonna rests Elena too). The big-print weekly pill box for Nonna sets the flag `nonna_pillbox` for the finale.
- **Thank-you gifts:** after a day with three or more correct visits, a patient leaves something that then appears in the flat: Bruno's basil (Day 1, if Bruno was treated correctly), Signora Bruna's loaf (Day 2), a drawing from Luca's daughter (Day 3, if Luca was), Irene's honey (Day 4, if Irene was) and Silvia's flowers (Day 5, if Silvia was).

## How a day works (and what each part is for)

1. **Morning newspaper:** sets the day's theme and a new rule (for example, antibiotics only for confirmed bacterial infections).
2. **Clinic, 5 patients:** the waiting room is separated from the consulting room (a wall with a door, and a privacy curtain). For each patient you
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

Nonna arrives as the last patient with dangerous bleeding: her warfarin mixed with a supplement the Panacea app recommended. Elena saves her.

**The Memory+ thread (Days 4 to 7).** Day 4: a sealed jar of "Memory+ · Ginkgo & Turmeric", sent by Panacea Care, appears on Nonna's nightstand. Day 5: Nonna mentions bruising; if the player checks the nightstand (optional, clue `ginkgo`), Elena takes the jar and leaves the night nurse a note asking for an INR check on Monday. Day 6: Panacea Care's auto-refill ships a new jar, and the care-home tablet tells the staff it is part of her "care plan". Day 7: Nonna bleeds either way, because the app keeps sending what one person took away; that is the point of the finale. With the `ginkgo` clue she has had fewer doses, so she arrives milder (lower INR, more time on the timer) and Elena already knows what to look for. Livia walks in: she is Veridane's CEO, "L. Arden". As a child she was taken into a Veridane gifted programme abroad and shown a forged letter saying her family didn't want her. She secretly funded the care home and chose Valdrana for the pilot because it is home.

## Endings

| Ending | How you reach it | What happens |
|---|---|---|
| **Chiaro** (true ending) | Refuse the €5,000, stay out of debt, keep your licence | The sisters reunite. Six months later Livia launches Chiaro, an honest health-literacy app |
| **The Dividend** | Accept the €5,000 | Nonna survives, but Livia doesn't change. Panacea goes national |
| **Evicted** | Negative balance two evenings in a row | Elena leaves town; the mystery stays unsolved |
| **Suspended** | Three licence violations (mistreatments) | Elena loses the clinic; the pilot is declared a "success" |

## How the finale is decided

- **Nonna's case (Day 7, the last patient):** a 15-minute countdown replaces the clock. Correct = INR measured, the ginkgo-and-turmeric interaction found on the Memory+ label, the ambulance called. If Elena took the jar on Friday or Saturday (clue `ginkgo`), Nonna arrives milder (INR 4.8 instead of 7.2). If the emergency goes badly, Livia calls the ambulance herself and the reunion is "close".
- **Marco's €5,000 (Day 6, at closing):** a real choice. Accepting sets the flag `dividend` and leads to *The Dividend*.
- **The board:** five or more red strings connected over the week give the full *Chiaro* epilogue; fewer give *a long silence* before Chiaro.
- **Evicted / Suspended:** two evenings below zero, or three mistreatments in the week (shown as licence strikes at the end of each day), end the week early, with a "Restart the day" button.

## Status

Built and playable: Day 0 to Day 7, with the finale and all endings.
