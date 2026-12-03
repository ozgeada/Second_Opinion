# Pronto, Dottoressa? · persona LLM pipeline (Group 12)

This folder holds the code that uses an LLM to create the three health-literacy personas (Sofia, Daniel, Alex) for the game. It covers what the course asks for:

| Requirement | Where |
|---|---|
| Hugging Face model name | `persona_llm.py` → `MODEL_ID = "Qwen/Qwen2.5-1.5B-Instruct"` |
| System prompt | `persona_llm.py` → `SYSTEM_TEMPLATE` and `build_system_prompt()`, filled from `personas/*.md` |
| Model characteristics | `persona_llm.py` → `GEN_CONFIG` (temperature 0.7, top_p 0.9, top_k 50, repetition_penalty 1.1, max_new_tokens 160) and `SPEC_CONFIG` for the interview (temperature 0.4) |
| Example prompts | `examples/example_prompts.md`, and every prompt in `examples/all_prompts_dry_run.jsonl` (235 prompts, Days 1–7) |
| Data needed to run | `personas/*.md` and the game data in `Assets/StreamingAssets/Data/*.json` |
| Additional files | `requirements.txt`, this README, `requirements_demo.py` (shows all of the above), `Second_Opinion_LLM.ipynb` (Colab) |

## Show it in one command

```bash
pip install -r requirements.txt
python requirements_demo.py              # everything the course asks for, then a live run of the model
python requirements_demo.py --no-model   # the same without the model: offline, a few seconds
```

`requirements_demo.py` prints, section by section: (1) the Hugging Face model and why it was chosen, (2) the generation settings with what each one does, (3) the system prompt template and the filled prompt for each persona, (4) the output format and the checks, demonstrated on four sample outputs, (5) example prompts from Days 1, 6 and 7, (6) the full prompt list, written to `out/all_prompts.jsonl`, and (7) the model answering three example prompts live, in character, next to the line now in the game. Everything also goes to `out/requirements_report.md`.

`python requirements_demo.py --package --github <repo link> --report <report.pdf> --exe-dir ../../Builds/Windows` also builds `out/Group_12_eHealth2627.zip` for WeBeep: `github.txt`, this code with all the data it needs (same folder layout, so it runs as-is), the prompt list, the report and the game build.

On a laptop without a GPU the live run is slow. The notebook `Second_Opinion_LLM.ipynb` runs the same demo on a free Colab GPU (cell 3).

## What the LLM does, and what it doesn't

The LLM runs **offline**, before the game is built. The game does not call a model.

1. **Persona → specification** (`persona_spec.py`). Each persona is interviewed in character with seven questions, such as where they look for health information and which explanations work for them. A second prompt turns the answers into a fixed JSON schema (`out/persona_specs.json`): preferred and disliked explanation approaches, trust and walk-out triggers, information sources, and what they find hard. The game uses this spec to decide which explanations work for each persona; for example, Alex walks out when the doctor leans on authority.
2. **Persona → NPC lines** (`generate_lines.py`). For each visit with Sofia, Daniel or Alex, the script asks the persona for:
   - the opening complaint;
   - an answer to every question the doctor can ask;
   - a reaction to every piece of evidence;
   - a reaction to each of the seven explanation approaches.

   The scene facts come from the game data, so the persona decides **how** to say something, not **what is medically true**.
3. **Review and merge** (`merge_lines.py`). Generated lines are written to a review file. A team member approves or edits each one, and only approved lines go into the game. Lines that would change or drop a claim marker (`{{c_id|…}}`) are refused, and the game's data validator runs afterwards.

Correct, acceptable and mistreatment outcomes are decided by rules in the game data, never by generated text.

## Run it

You need Python 3.10 or newer. A GPU is optional: on a CPU the model works, slowly.

```bash
pip install -r requirements.txt
python persona_spec.py                 # interview the personas -> out/persona_specs.json
python generate_lines.py --day 3       # lines for Day 3 -> out/day3_lines_review.json
# open the review file, set "approved": true on the lines to keep (edit the text if needed)
python merge_lines.py --day 3          # writes approved lines into day3.json and validates
```

`--dry-run` writes the exact prompts without loading the model, for checking or for the report.

**Easiest: the ready notebook.** Open [colab.research.google.com](https://colab.research.google.com), choose *File → Upload notebook*, pick `Tools/llm/Second_Opinion_LLM.ipynb`, and follow its five cells. It asks for `llm_colab.zip` (in the project root: this folder plus the game data) and gives back `llm_out.zip` with the results.

**By hand on Google Colab:**
1. Upload this folder and `Assets/StreamingAssets/Data`, keeping the same relative paths.
2. Choose *Runtime → Change runtime type → T4 GPU*.
3. Run `!pip install -r requirements.txt`.
4. Run the commands above with `!` in front.

The first run downloads the model, about 3 GB.

## Output checks (`persona_llm.parse_line`)

Each generated line must pass these checks:
- it is valid JSON with `text` and `emo`;
- it fits in a speech bubble (260 characters at most);
- it contains no medical advice (no doses, no "you should take");
- it doesn't break character;
- it keeps every claim marker the rule engine needs.

A line that fails is regenerated, up to three tries.

## Limitations

- **Small model.** A 1.5B model can drift from the persona or flatten a voice. The review step catches this.
- **Repeatability.** Sampling with temperature 0.7 gives different lines on each run. The seed is fixed, but results still vary across hardware.
- **Persona cards.** The personas are only as good as their cards. `personas/*.md` summarise the course's Health Literacy persona set as the team uses it.
- **Status of the current game text.** Some of the dialogue now in the game was drafted by the team using these prompts. Once lines from this pipeline are approved, they replace it.
