# Pronto, Dottoressa? · Unity 6 (6000.3.12f1)

*A cozy week as the new doctor of a little Italian town, where the trickiest thing to cure is a convincing wrong claim.*

Made for **E-Health Methods and Applications (054301)**, Politecnico di Milano, A.Y. 2026/2027, **Group 12**. You are Dr. Elena Marini, the new doctor in Valdrana, a small town in the Lombard pre-Alps. (The Unity project, folders and code namespace are still called `SecondOpinion`, the working title.)

In each visit you:

1. Listen to the patient.
2. Find what doesn't add up: a claim against the evidence on your desk.
3. Explain it in a way this person can take in.
4. Stamp a decision and get paid.

In the evenings you pay the bills, connect clues about your missing sister and choose how to rest.

What else is in the world:

- **Valdrana's Piazza del Duomo:** a church and bell tower (its clock keeps the game's time), the clinic ("Ambulatorio"), the pharmacy, the town hall ("Municipio di Valdrana"), Bar Centrale, the care home and Elena's building, with the hill town behind and the valley below the parapet. La Voce's kiosk (today's headline on a board) and the Panacea billboard stand in front of the town hall. Scroll the wheel all the way out (or press **V**) for a bird's-eye view of the whole town.
- **Bar Centrale:** go inside for Nadia the barista, Signor Aldo, the TV, today's paper and the notice board. An espresso (€1) gives +1 Focus for the morning's shift. The bar's gossip hides claims to spot, and the story passes through it: Benassi's last morning, Marco's phone calls, a woman in a grey coat, and on Saturday evening the Veridane livestream.
- **Weather that changes:** Sunday sun, Monday rain, a grey Tuesday after the rain, a cold bright Wednesday, Thursday fog, Friday's first snow. Now and then a townsperson mentions it.
- **Two kinds of finds:** *claims* (orange markers) are misleading health claims on signs, windows, labels and in the bar's gossip; the HUD counts how many you have spotted out of all placed so far (for example 2 / 3). *Clues* (pink markers) belong to the mystery of Livia and Veridane; they go on the cork board at home and are counted separately.
- **Everyday patients** among the health-literacy cases (a small burn, a flu jab), as in a real clinic.
- **A private consulting room:** a wall with a door and a privacy curtain separate it from the waiting room. At the desk you see the patient through Elena's eyes.
- **Home life:** Fibo the cat naps, wanders the flat, comes to Elena, and curls up on the bed when she goes to sleep. The evening shop furnishes Elena's flat and Nonna's room at the care home, and patients leave thank-you gifts after a good day.

This build contains:

| Day | Content |
|---|---|
| **Day 0 · Sunday "Handover"** | A ~10-minute tutorial with Dr. Benassi and 2 practice patients |
| **Day 1 · Monday "First Shift"** | 5 patients, including the three LLM personas Sofia, Daniel and Alex |
| **Day 2 · Tuesday "Samples"** | 5 patients, yesterday's choices come back, a new antibiotic rule and a Veridane rep's offer |
| **Day 3 · Wednesday "Pilot"** | The Panacea app goes live: app reports and scores at the desk, 4 lab tests a day, a heart attack the app called reflux, Benassi's torn note |
| **Day 4 · Thursday "Interference"** | Home kits and supplements that fool tests (biotin, IgG panels, a wrist cuff), an everyday burn, Marco's warning, the broken boiler |
| **Day 5 · Friday "Same address"** | A flu jab, label reading and interactions, the personas bring the clues, one factory behind every brand, a message in the sisters' code |
| **Day 6 · Saturday "The offer"** | A smartwatch that hid high blood pressure, shared antibiotics and a rash, a barista's sore thumb, Dr. Benassi's colchicine overdose and his copy of the "upsell module", Daniel's proof, an audit, Marco's €5,000 (a real choice) and the livestream |
| **Day 7 · Sunday "Second Opinion"** | Panacea Health Day in the square. Sofia, Alex, Daniel and Paola show what they learned; Nonna is the last patient, a 15-minute emergency; then the reveal, the reunion and one of the endings (Chiaro, a long silence, The Dividend; Evicted and Suspended can end the week early) |

## Open and play

1. Install **Unity 6000.3.12f1** with Unity Hub (Windows Build Support is included for Windows).
2. In Unity Hub, choose **Add → Add project from disk** and select this folder (`Second_Opinion`, or the folder you cloned). Open it with 6000.3.12f1.
3. On the first open, Unity imports everything (a few minutes). Then the editor script:
   - creates `Assets/Scenes/Main.unity`;
   - adds that scene to the build;
   - sets the Linear colour space.

   If a dialog says *Active Input Handling was set to Both, restart?*, click **Restart now**.
4. Press **Play**. The main menu offers:
   - **New game**: six short intake questions, then Day 0.
   - **New game, skip the tutorial**.
   - **Play a day**: a day opens only after you have finished the day before it (Day 0 and Day 1 are always open; saves and unlocks from older test builds are ignored, so a fresh start shows only these two). For testing, **Ctrl+Shift+U** on the title screen opens every day until you press it again; **Second Opinion → Delete saved game** locks the days again.
   - **Continue**, after a day has been completed.

If anything looks wrong, use the menu **Second Opinion → Set up project (scene, settings)** and press Play again.

## Share it on GitHub

**Upload (once, from the PC where the project was opened in Unity):**

1. Install [Git for Windows](https://git-scm.com/download/win) if it isn't installed.
2. On github.com, create a new **empty** repository (no README, no .gitignore). Copy its address, e.g. `https://github.com/<user>/second-opinion.git`.
3. Close Unity, then double-click `push_to_github.bat` in this folder and paste the address. The first time, Git opens a browser window to sign in to GitHub.

`.gitignore` keeps Unity's generated folders (`Library`, `Temp`, `Logs`, `UserSettings`, `Builds`) out of the repository; the `.meta` files are uploaded, as Unity needs them.

**Play from the repository (group mates):**

1. Clone the repository: GitHub Desktop → *File → Clone repository*, or `git clone <address>`.
2. Unity Hub → **Add → Add project from disk** → choose the cloned folder → open with **6000.3.12f1**.
3. Wait for the first import. The main scene opens by itself; press **Play**.

## Controls

| Input | Action |
|---|---|
| WASD / arrow keys (Shift to run) | Walk |
| Click the floor | Walk there |
| Click a glowing marker, or press **E** / Enter near it | Use it |
| Drag with the mouse · wheel · Q / R · C | Turn the camera · zoom · rotate · zoom toggle |
| Wheel all the way out, or **V** (outdoors) | Bird's-eye view of the whole town, and back |
| **H** | Hide or show the small card (bottom right) with the camera keys and what the marker colours mean |
| **Space** at the desk | Inspect mode: click a claim (orange pill), then the item that contradicts it |
| Blue "i" pills | Explain a medical term |
| Esc | Close a window, or pause |
| Ctrl+Shift+U (title screen) | Testing only: open every day |

## Build the .exe

Use the menu **Second Opinion → Build Windows (.exe)**. The game is written to `Builds/Windows/ProntoDottoressa.exe`. Copy the whole `Builds/Windows` folder, because the exe needs its `_Data` folder. (Run **Second Opinion → Set up project** once first, so the window title says "Pronto, Dottoressa".)

## How it is built

Everything is created from code when the game starts, so there are no hand-made scenes or prefabs to break.

| Part | Where | What it does |
|---|---|---|
| 3D places | `Scripts/World/Scenes.cs`, `MeshBuilder.cs`, `SignArt.cs`, `WorldView.cs` | The piazza and the town around it, Elena's flat, the clinic, the pharmacy, Bar Centrale and the care home, built from low-poly polygons. Also the signs, lights, halos, rain and snow, fog, the weather of each day (`Weather` in `Scenes.cs`), the clocks and Fibo |
| People | `Scripts/People/Character.cs` | Low-poly characters with a skeleton, blinking, talking mouths, emotions, umbrellas, phones and pill boxes |
| Town | `Scripts/Town/TownController.cs`, `UI/TownUI.cs` | Walking, grid paths, doors, markers, the "E" prompt, the goal arrow, dialogue |
| Desk | `Scripts/Desk/Desk.cs` | Questions, exams, tests, inspect links, deductions (Focus), the 7 explanation approaches, stamps, fees, walk-outs, Daniel's portal minigame, visitors (Marco, Livia) and the timed emergency on Day 7 |
| Rules | `Scripts/Data/Rules.cs` | Tokens decide correct / acceptable / mistreatment and persona literacy. The LLM text never decides |
| Flow | `Scripts/Core/Game.cs` | Title, intake, day card, morning, shift, report, bills, shop (flat and Nonna's room), evening, bedtime, gifts, save, licence strikes, and the Day 7 finale and endings. Day locking is `Progress` in `GameState.cs` |
| Tutorial | `Scripts/Tutorial/Tutorial.cs` | Day 0 steps from `day0.json`, each waiting for a game event |
| Sound | `Scripts/Audio/Synth.cs` | All music and effects are synthesised live (no audio files): a piano for the flat, an accordion waltz for the square, lo-fi for the desk, strings for the care home, rain, stamps, chimes, a church bell and thunder |
| Shaders | `Assets/Resources/Shaders` | LowPoly (vertex colours, rain on the windows), Glow, Rain, SkyGradient. Built-in Render Pipeline |
| Data | `Assets/StreamingAssets/Data/*.json` | The approved dialogue banks (see `Docs/Data_Format.md`) |

Day schemes with diagrams, patient tables, timings and the economy:

- `Docs/Storyline.md` (the whole story, characters, the week and the endings)
- `Docs/Day0_Scheme.md`
- `Docs/Day1_Scheme.md`
- `Docs/Day2_Scheme.md`
- `Docs/Day3_Scheme.md`, `Docs/Day4_Scheme.md`, `Docs/Day5_Scheme.md`
- `Docs/Day6_Scheme.md`, `Docs/Day7_Scheme.md` (the finale and the endings)

## The three personas

Sofia, Daniel and Alex are the course's Health Literacy personas. Their cards in `Tools/llm/personas/*.md` are the single source for who they are; the LLM prompts, the game data and `Docs/Storyline.md` all follow them.

| Persona | Weakest HLS-EU domain | Best explanation | What loses them |
|---|---|---|---|
| **Sofia Romano**, 27, marketing specialist | Evaluating reliability (6/12) | Visual card | Long evidence: she drifts back to her phone |
| **Daniel Conti**, 48, maths teacher | Operational and navigation skills (6/12) | Options and risks, evidence; step-by-step demo for portals | Vague reassurance, "just install the app" |
| **Alex Moretti**, 38, graphic designer | Determining relevance (6/12) | Show the evidence | Doctor's orders or "conspiracy": he walks out |

## Content pipeline (the course's LLM part)

The persona LLM code is in **`Tools/llm/`**: Hugging Face model `Qwen/Qwen2.5-1.5B-Instruct`, the system prompt, the sampling settings (temperature 0.7, top_p 0.9, top_k 50, repetition penalty 1.1), example prompts and the review-and-merge step. See `Tools/llm/README.md`. The quickest way to run it is the Colab notebook `Second_Opinion_LLM.ipynb` with `llm_colab.zip`.

**The LLM runs offline, not inside the .exe.** It writes the persona lines before the build; the game reads the approved JSON. This keeps the .exe small, makes it run on any laptop without a GPU or internet, and lets the team check every medical line before players see it. The LLM is still a required part of the submission: its code goes in the zip, and `github.txt` should say that the LLM is used offline to generate the dialogue banks, not at runtime.

The pipeline runs in this order:

1. The persona LLMs draft lines offline.
2. The team approves them into `Tools/content/*.py`.
3. `Tools/content/make_data.py` turns them into JSON.
4. `Tools/validate_data.py` checks every reference.
5. Unity reads the JSON.

Commands:

```
python Tools/content/make_data.py Assets/StreamingAssets/Data
python Tools/validate_data.py Assets/StreamingAssets/Data
```

## Fit with the project requirements

| Required in the zip `Group_XX_eHealth2627` | Here |
|---|---|
| `github.txt` with the Unity project link | Push this folder to GitHub (the `.gitignore` is ready) and give access to the GitHub users ETauro and chiarapiazzy. Add one line saying the LLM is used offline, not inside the game |
| LLM-based personas code (HF model, system prompt, temperature / top_p / top_k, example prompts, commented) | `Tools/llm/`: `persona_llm.py` (model, system prompt, settings), `persona_spec.py`, `generate_lines.py`, `merge_lines.py`, `examples/`. **`python Tools/llm/requirements_demo.py` shows all of it in one run** (add `--package` to build the WeBeep zip) |
| All data needed to run the code | `Tools/llm/personas/*.md`, `Assets/StreamingAssets/Data/*.json` |
| Additional files (requirements, readme) | `Tools/llm/requirements.txt`, `Tools/llm/README.md`, `Second_Opinion_LLM.ipynb` |
| Full list of prompts (optional) | `Tools/llm/examples/all_prompts_dry_run.jsonl` |
| Report PDF (max 5 pages, Times New Roman 12): I. LLM development, II. Game design | `Tools/llm/README.md` is the base for section I; `Docs/Storyline.md`, the day schemes and `Docs/Data_Format.md` for section II |
| `.exe` | Second Opinion → Build Windows (.exe); zip the whole `Builds/Windows` folder |

## Troubleshooting

- **Pink surfaces:** the shaders didn't compile. Check the Console, and that `Assets/Resources/Shaders` exists.
- **No keyboard or mouse response:** go to Project Settings → Player → Active Input Handling, choose **Both**, then restart Unity.
- **"The game data could not be loaded":** `Assets/StreamingAssets/Data` must contain `common.json` and `day0.json` to `day7.json`. If they are missing, run the two commands under *Content pipeline*.
- **Red errors in the Console:** copy them and send them over, and they will be fixed.

Medical content is simplified for a game, with sources in the Handbook pages and term cards.
