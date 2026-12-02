# Second Opinion · Unity 6 (6000.3.12f1)

A cozy 3D clinic game about health claims, trust and the small print, made for **E-Health Methods and Applications (054301)** at Politecnico di Milano. You are Dr. Elena Marini, the new doctor in rainy Valdrana.

In each visit you:

1. Listen to the patient.
2. Find what doesn't add up: a claim against the evidence on your desk.
3. Explain it in a way this person can take in.
4. Stamp a decision and get paid.

In the evenings you pay the bills, connect clues about your missing sister and choose how to rest.

This build contains:

| Day | Content |
|---|---|
| **Day 0 · Sunday "Handover"** | A ~10-minute tutorial with Dr. Benassi and 2 practice patients |
| **Day 1 · Monday "First Shift"** | 5 patients, including the three LLM personas Sofia, Daniel and Alex |
| **Day 2 · Tuesday "Samples"** | 5 patients, yesterday's choices come back, a new antibiotic rule and a Veridane rep's offer |
| **Day 3 · Wednesday "Pilot"** | The Panacea app goes live: app reports and scores at the desk, 4 lab tests a day, a heart attack the app called reflux, Benassi's torn note |
| **Day 4 · Thursday "Interference"** | Home kits and supplements that fool tests (biotin, IgG panels, a wrist cuff), Marco's warning, the broken boiler |
| **Day 5 · Friday "Same address"** | Label reading and interactions, the personas bring the clues, one factory behind every brand, a message in the sisters' code |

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
   - **Play a day**: any day from 0 to 5.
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
| **Space** at the desk | Inspect mode: click a claim (orange pill), then the item that contradicts it |
| Blue "i" pills | Explain a medical term |
| Esc | Close a window, or pause |

## Build the .exe

Use the menu **Second Opinion → Build Windows (.exe)**. The game is written to `Builds/Windows/SecondOpinion.exe`. Copy the whole `Builds/Windows` folder, because the exe needs its `_Data` folder.

## How it is built

Everything is created from code when the game starts, so there are no hand-made scenes or prefabs to break.

| Part | Where | What it does |
|---|---|---|
| 3D places | `Scripts/World/Scenes.cs`, `MeshBuilder.cs`, `SignArt.cs`, `WorldView.cs` | The square, Elena's flat, the clinic, the pharmacy and the care home, built from low-poly polygons. Also builds the signs, warm point lights, light halos, rain particles, fog and a gradient sky |
| People | `Scripts/People/Character.cs` | Low-poly characters with a skeleton, blinking, talking mouths, emotions, umbrellas, phones and pill boxes |
| Town | `Scripts/Town/TownController.cs`, `UI/TownUI.cs` | Walking, grid paths, doors, markers, the "E" prompt, the goal arrow, dialogue |
| Desk | `Scripts/Desk/Desk.cs` | Questions, exams, tests, inspect links, deductions (Focus), the 7 explanation approaches, stamps, fees, walk-outs, Daniel's portal minigame and Marco's visit |
| Rules | `Scripts/Data/Rules.cs` | Tokens decide correct / acceptable / mistreatment and persona literacy. The LLM text never decides |
| Flow | `Scripts/Core/Game.cs` | Title, intake, day card, morning, shift, report, bills, shop, evening, bed, save |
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

## Content pipeline (the course's LLM part)

The persona LLM code is in **`Tools/llm/`**: Hugging Face model `Qwen/Qwen2.5-1.5B-Instruct`, the system prompt, the sampling settings (temperature, top_p, top_k), example prompts and the review-and-merge step. See `Tools/llm/README.md`.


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
| `github.txt` with the Unity project link | Push this folder to GitHub (the `.gitignore` is ready) and give access to the GitHub users ETauro and chiarapiazzy |
| LLM-based personas code (HF model, system prompt, temperature / top_p / top_k, example prompts, commented) | **Next step**. The fields the LLM fills are listed in `Docs/Data_Format.md` |
| Data files (MD / RAG) | `Assets/StreamingAssets/Data/*.json`, `Tools/content/*.py`, `Docs/*.md` |
| Report PDF (max 5 pages): I. LLM development, II. Game design | The day schemes and `Docs/Data_Format.md` are the base for section II |
| `.exe` | Second Opinion → Build Windows (.exe) |

## Troubleshooting

- **Pink surfaces:** the shaders didn't compile. Check the Console, and that `Assets/Resources/Shaders` exists.
- **No keyboard or mouse response:** go to Project Settings → Player → Active Input Handling, choose **Both**, then restart Unity.
- **"The game data could not be loaded":** `Assets/StreamingAssets/Data` must contain `common.json` and `day0.json`–`day2.json`.
- **Red errors in the Console:** copy them and send them over, and they will be fixed.

Medical content is simplified for a game, with sources in the Handbook pages and term cards.
