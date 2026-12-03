"""Pronto, Dottoressa? - ONE script that shows everything the course asks for about the LLM personas.

E-Health Methods and Applications (054301), Politecnico di Milano, A.Y. 2026/2027, Group 12.

The final requirements ask that the persona code contains, and that we can show:
  1. the name of the Hugging Face model ............................ section 1
  2. the characteristics of the model (temperature, top_p, top_k...) section 2
  3. the system prompt ............................................... section 3
  4. the output structure and how it goes into the game ............. section 4
  5. some example prompts ............................................ section 5
  6. (optional) the full list of the prompts used .................... section 6 -> out/all_prompts.jsonl
  7. the model answering live, in character .......................... section 7 (needs the model)
Everything printed is also written to out/requirements_report.md, a file you can open, show or paste from.

This script does not hold its own copy of the model, the settings or the prompt: it imports them from
persona_llm.py, persona_spec.py and generate_lines.py, so what is shown is exactly what the pipeline uses.

usage:
  python requirements_demo.py                      # all sections + a live run of the model on 3 example prompts
  python requirements_demo.py --no-model           # all sections without the model (offline, a few seconds)
  python requirements_demo.py --live sofia1:complaint daniel6:chip:method alex7:counsel:orders
                                                   # choose which visits/slots the live run uses
  python requirements_demo.py --package --github https://github.com/<user>/<repo> \\
         --report ../../Report_Group12.pdf --exe-dir ../../Builds/Windows
                                                   # also builds out/Group_12_eHealth2627.zip for WeBeep
The first live run downloads the model (about 3 GB). On a laptop without a GPU each answer takes a while;
the free Colab notebook (Second_Opinion_LLM.ipynb) runs it on a GPU.
"""
import argparse
import datetime
import io
import json
import os
import shutil
import sys
import textwrap
import zipfile

import persona_llm as P          # the model id, the generation settings, the system prompt, the output checks
import persona_spec as S         # the persona interview questions and the specification schema
import generate_lines as G       # how a visit in the game data becomes prompts (one per "slot")

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", ".."))          # the Unity project folder
DATA = G.DATA                                                    # Assets/StreamingAssets/Data
OUT = os.path.join(HERE, "out")
PERSONAS = ("sofia", "daniel", "alex")
GROUP = "Group_12_eHealth2627"

# The three slots used by the live run when --live is not given: one per persona, from the start,
# the middle and the end of the week, and one of each kind (an opening line, an answer, a reaction).
DEFAULT_LIVE = ["sofia1:complaint", "daniel6:chip:method", "alex7:counsel:orders"]

# What each generation setting does, in plain words (printed next to its value).
PARAM_MEANING = {
    "do_sample": "sample from the probabilities instead of always taking the most likely word",
    "temperature": "how adventurous the word choice is (0 = always the same, 1 = very varied)",
    "top_p": "nucleus sampling: only the most likely words that together make up this share of probability",
    "top_k": "only the k most likely words are considered at each step",
    "repetition_penalty": "above 1 discourages repeating the same phrase",
    "max_new_tokens": "the longest answer allowed (one or two spoken sentences plus the JSON)",
}

# Why this model (the same reasons as the comment above MODEL_ID in persona_llm.py).
MODEL_WHY = [
    "small enough for a normal laptop or a free Colab GPU (about 3 GB in float16);",
    "follows instructions and returns valid JSON reliably for its size;",
    "Apache-2.0 licence: allowed in a student project, and its outputs can be redistributed in the game;",
    "the same model family used in the course lab, so results are comparable across the group.",
]


# ---------------------------------------------------------------------------
# Small helpers: print to the screen and collect the same text for the .md report
# ---------------------------------------------------------------------------
class Report:
    def __init__(self):
        self.md = io.StringIO()

    def h(self, title):
        bar = "=" * len(title)
        print("\n" + title + "\n" + bar)
        self.md.write("\n## " + title + "\n\n")

    def p(self, text=""):
        print(textwrap.fill(text, 100) if text else "")
        self.md.write(text + "\n\n")

    def kv(self, rows):
        """A two- or three-column table."""
        for r in rows:
            print("  " + " | ".join(str(c) for c in r))
        self.md.write("| " + " | ".join(["Setting", "Value", "Meaning"][:len(rows[0])]) + " |\n")
        self.md.write("|" + "---|" * len(rows[0]) + "\n")
        for r in rows:
            self.md.write("| " + " | ".join(str(c).replace("|", "/") for c in r) + " |\n")
        self.md.write("\n")

    def code(self, text, limit=None):
        lines = text.splitlines()
        if limit and len(lines) > limit:
            lines = lines[:limit] + ["... (%d more lines)" % (len(text.splitlines()) - limit)]
        print("\n".join("    " + l for l in lines))
        self.md.write("```\n" + "\n".join(lines) + "\n```\n\n")


def load_days():
    days = {}
    for d in range(0, 8):
        path = os.path.join(DATA, "day%d.json" % d)
        if os.path.exists(path):
            days[d] = json.load(open(path, encoding="utf-8"))
    return days


def day_label(day):
    return "%s, %s" % (day["weekday"], day["name"])


def find_slot(days, spec):
    """'daniel6:chip:method' -> (day, case, system prompt, user prompt, claims to keep, current in-game line)."""
    case_id, _, slot = spec.partition(":")
    for d, day in days.items():
        for case in day["cases"]:
            if case["id"] != case_id:
                continue
            for sid, user, claim, current in G.slots(case):
                if sid == slot:
                    return d, case, P.build_system_prompt(case["persona"], day_label(day)), user, claim, current
    raise SystemExit("slot not found: %s (examples: %s)" % (spec, ", ".join(DEFAULT_LIVE)))


def all_prompts(days):
    """Every prompt the pipeline sends: the persona interviews (+ the spec extraction) and every game slot, Days 1-7."""
    rows = []
    for pid in PERSONAS:
        system = P.build_system_prompt(pid, "an interview outside the game")
        for q in S.QUESTIONS:
            rows.append({"task": "interview", "persona": pid, "model": P.MODEL_ID, "config": P.SPEC_CONFIG, "system": system, "user": S.INTERVIEW_USER % q})
        rows.append({"task": "extract_spec", "persona": pid, "model": P.MODEL_ID, "config": dict(P.SPEC_CONFIG, temperature=0.2),
                     "system": S.EXTRACT_SYSTEM, "user": "Persona id: %s\n\nInterview:\n<the seven answers above>" % pid})
    for d, day in sorted(days.items()):
        for case in day["cases"]:
            pid = case.get("persona")
            if pid not in PERSONAS:
                continue
            system = P.build_system_prompt(pid, day_label(day))
            for slot, user, claim, current in G.slots(case):
                rows.append({"task": "game_line", "day": d, "case": case["id"], "persona": pid, "slot": slot, "model": P.MODEL_ID,
                             "config": P.GEN_CONFIG, "system": system, "user": user, "keep_claims": claim or [], "current_in_game": current})
    return rows


# ---------------------------------------------------------------------------
# The sections
# ---------------------------------------------------------------------------
def section_model(R):
    R.h("1. The model (Hugging Face)")
    R.p("Model: %s  ->  https://huggingface.co/%s" % (P.MODEL_ID, P.MODEL_ID))
    R.p("Why this model:")
    for w in MODEL_WHY:
        R.p("  - " + w)
    R.p("How it is used: offline, before the game is built. The game itself does not call a model, so the .exe "
        "runs without internet, without a GPU, and with the same safe, reviewed lines for every player.")


def section_settings(R):
    R.h("2. The model's characteristics (generation settings)")
    R.p("Game lines (GEN_CONFIG in persona_llm.py):")
    R.kv([(k, v, PARAM_MEANING.get(k, "")) for k, v in P.GEN_CONFIG.items()])
    R.p("Persona interview (SPEC_CONFIG): the same, but temperature %s and max_new_tokens %s for longer, steadier answers; "
        "the step that turns the answers into JSON uses temperature 0.2." % (P.SPEC_CONFIG["temperature"], P.SPEC_CONFIG["max_new_tokens"]))
    R.p("Random seed: %d (fixed, so a run can be repeated)." % P.SEED)


def section_system_prompt(R, days):
    R.h("3. The system prompt")
    R.p("Built from four blocks: WHO you are (the persona card in personas/<id>.md), WHERE you are (the clinic and the day), "
        "RULES (stay in character, no medical advice, no invented medical facts) and OUTPUT (JSON only, with the claim "
        "markup the game's rules need). The template, as in persona_llm.py:")
    R.code(P.SYSTEM_TEMPLATE)
    for pid in PERSONAS:
        R.p("Filled in for %s (Monday, Day 1):" % pid.capitalize())
        R.code(P.build_system_prompt(pid, day_label(days[1])) if 1 in days else P.build_system_prompt(pid, "Monday, Day 1"), limit=12)


def section_output(R):
    R.h("4. Output structure, checks, and how it goes into the game")
    R.p('The model must answer with JSON only: {"text": "<what the patient says>", "emo": "<calm|anxious|defensive|annoyed|relieved|curious>"}. '
        'Inside "text", the words of a claim the game\'s rules depend on are wrapped as {{claim_id|words}}; in the game they become '
        'the orange claim pills the player links to evidence. "emo" sets the patient\'s face and speech-bubble colour.')
    R.p("Every answer goes through persona_llm.parse_line(); a failed answer is regenerated, up to 3 tries. Demonstration on four made-up raw outputs:")
    samples = [
        ("a good line", '{"text": "Honestly? {{c_trend|It\'s literally everywhere}}, so it must work.", "emo": "curious"}', "c_trend"),
        ("claim markup missing", '{"text": "Everyone is doing it, so it works.", "emo": "curious"}', "c_trend"),
        ("medical advice", '{"text": "You should take 500 mg of it every day.", "emo": "calm"}', None),
        ("not JSON", "Sure! Here is what Sofia would say: it works.", None),
    ]
    rows = []
    for name, raw, claim in samples:
        line, why = P.parse_line(raw, claim)
        rows.append((name, "accepted" if line else "rejected", why or "-"))
    for r in rows:
        print("  %-22s %-9s %s" % r)
    R.md.write("| Raw output | Result | Reason |\n|---|---|---|\n" + "".join("| %s | %s | %s |\n" % r for r in rows) + "\n")
    R.p("Into the game: generate_lines.py writes the accepted lines to out/day<N>_lines_review.json; a team member approves "
        "or edits each line; merge_lines.py copies only approved lines into Assets/StreamingAssets/Data/day<N>.json and refuses any line "
        "that changed or dropped a claim marker, then runs the data validator. Unity reads those JSON files. Whether a visit is "
        "correct, acceptable or a mistreatment is decided by rules in the data, never by generated text.")


def section_examples(R, days):
    R.h("5. Example prompts")
    R.p("Interview (persona -> game specification), one of the seven questions, in character:")
    R.code(S.INTERVIEW_USER % S.QUESTIONS[1])
    for spec in ("sofia1:complaint", "daniel6:chip:method", "alex7:counsel:orders"):
        try:
            d, case, system, user, claim, current = find_slot(days, spec)
        except SystemExit:
            continue
        R.p("Game line: %s, Day %d, slot %s (the system prompt is the one from section 3 for this persona and day):" % (case["name"], d, spec.split(":", 1)[1]))
        R.code(user, limit=14)
        if claim:
            R.p("Claims the answer must keep: " + ", ".join(claim))


def section_full_list(R, days):
    R.h("6. Full list of the prompts (optional deliverable)")
    rows = all_prompts(days)
    os.makedirs(OUT, exist_ok=True)
    path = os.path.join(OUT, "all_prompts.jsonl")
    with open(path, "w", encoding="utf-8") as f:
        for r in rows:
            f.write(json.dumps(r, ensure_ascii=False) + "\n")
    n_int = sum(1 for r in rows if r["task"] == "interview")
    n_ext = sum(1 for r in rows if r["task"] == "extract_spec")
    n_game = sum(1 for r in rows if r["task"] == "game_line")
    R.p("%d prompts: %d interview questions, %d specification extractions, %d game lines. Written to %s"
        % (len(rows), n_int, n_ext, n_game, os.path.relpath(path, ROOT)))
    per = {}
    for r in rows:
        if r["task"] == "game_line":
            per.setdefault((r["day"], r["persona"]), 0)
            per[(r["day"], r["persona"])] += 1
    R.p("Game-line prompts per day and persona: " + ", ".join("Day %d %s: %d" % (d, p, n) for (d, p), n in sorted(per.items())))
    # where the personas appear in the game, and the health-literacy domain each visit trains
    visits = []
    for d, day in sorted(days.items()):
        for c in day["cases"]:
            if c.get("persona") in PERSONAS:
                dom = c.get("domain") or {}
                visits.append("Day %d %s (%s, level %s/12)" % (d, c["name"].split()[0], dom.get("k", "-"), dom.get("from", "-")))
    R.p("Persona visits in the game: " + "; ".join(visits))


def section_live(R, days, specs):
    R.h("7. Live run: the model answers in character")
    try:
        import torch  # noqa: F401  (only to give a clear message if the libraries are missing)
        import transformers  # noqa: F401
    except ImportError:
        R.p("Skipped: torch and transformers are not installed here. Run `pip install -r requirements.txt`, or use the Colab "
            "notebook Second_Opinion_LLM.ipynb, then run this script again without --no-model.")
        return
    R.p("Loading %s (the first time this downloads about 3 GB)..." % P.MODEL_ID)
    results = []
    for spec in specs:
        d, case, system, user, claim, current = find_slot(days, spec)
        try:
            raw = P.chat(system, user)                                  # one raw answer, to show what the model returns
            line, why = P.parse_line(raw, claim)
            tries = 1
            if not line:                                               # the pipeline's normal retry, up to 3 tries in total
                line, tries, why = P.generate_line(system, user, need_claim=claim, tries=2)
                tries += 1
        except Exception as e:                                         # never let the demo crash in front of an audience
            R.p("%s: the model call failed (%s). The other sections are still valid." % (spec, e))
            continue
        R.p("%s, Day %d, %s" % (case["name"], d, spec.split(":", 1)[1]))
        R.p("  Raw model output: " + raw.replace("\n", " ")[:400])
        R.p("  Accepted line (%s, attempt %d): %s" % ((line or {}).get("emo", "-"), tries, (line or {}).get("text", "none: " + str(why))))
        R.p("  Line currently in the game: " + G.strip_markup(current))
        results.append({"slot": spec, "day": d, "persona": case["persona"], "system": system, "user": user, "raw": raw, "accepted": line, "attempts": tries, "current_in_game": current})
    os.makedirs(OUT, exist_ok=True)
    json.dump(results, open(os.path.join(OUT, "live_examples.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    R.p("Saved to Tools/llm/out/live_examples.json")


# ---------------------------------------------------------------------------
# The submission zip (Group_12_eHealth2627.zip)
# ---------------------------------------------------------------------------
def copytree_filtered(src, dst):
    shutil.copytree(src, dst, ignore=shutil.ignore_patterns("out", "__pycache__", "*.pyc", ".ipynb_checkpoints"))


def build_package(R, a):
    R.h("8. The submission folder for WeBeep")
    pkg = os.path.join(OUT, GROUP)
    if os.path.exists(pkg):
        shutil.rmtree(pkg)
    os.makedirs(pkg)
    # (1) github.txt: the game repository, and a line saying where the LLM is used
    link = a.github or "https://github.com/<user>/<repository>   <- replace with the game's repository"
    with open(os.path.join(pkg, "github.txt"), "w", encoding="utf-8") as f:
        f.write("Unity game (Pronto, Dottoressa?): %s\n" % link)
        f.write("Collaborators with access: ETauro, chiarapiazzy\n\n")
        f.write("The LLM is NOT included inside the Unity game. It is used offline, before the build, to create the three\n")
        f.write("personas (Sofia, Daniel, Alex) and their dialogue lines; the reviewed lines are stored in\n")
        f.write("Assets/StreamingAssets/Data/*.json, which the game reads. The LLM code is in this zip (LLM_personas/)\n")
        f.write("and in the repository under Tools/llm.\n")
    # (2) the LLM code + (3) all the data it needs, with the same relative paths, so it runs as-is
    code = os.path.join(pkg, "LLM_personas")
    copytree_filtered(HERE, os.path.join(code, "Tools", "llm"))
    shutil.copy(os.path.join(ROOT, "Tools", "validate_data.py"), os.path.join(code, "Tools", "validate_data.py"))
    shutil.copytree(DATA, os.path.join(code, "Assets", "StreamingAssets", "Data"), ignore=shutil.ignore_patterns("*.meta"))
    with open(os.path.join(code, "README.md"), "w", encoding="utf-8") as f:
        f.write("# LLM personas (Group 12)\n\nStart with `Tools/llm/README.md`.\n\n```bash\ncd Tools/llm\npip install -r requirements.txt\n"
                "python requirements_demo.py            # model, settings, system prompt, examples, live run\n"
                "python persona_spec.py                 # interview the personas\npython generate_lines.py --day 6       # lines for one day\n"
                "python merge_lines.py --day 6          # approved lines into the game data\n```\n")
    # (4) the full list of prompts (optional) and this report
    shutil.copy(os.path.join(OUT, "all_prompts.jsonl"), os.path.join(pkg, "all_prompts.jsonl"))
    # (5) the report
    if a.report and os.path.exists(a.report):
        shutil.copy(a.report, os.path.join(pkg, "Report_Group12.pdf"))
        rep = "added"
    else:
        open(os.path.join(pkg, "PUT_THE_REPORT_PDF_HERE.txt"), "w").write("Max 5 pages, Times New Roman 12: I. LLM development, II. Game design.\n")
        rep = "missing (pass --report path/to/report.pdf)"
    # (6) the executable: the whole Builds/Windows folder (the .exe needs its _Data folder next to it)
    if a.exe_dir and os.path.isdir(a.exe_dir):
        copytree_filtered(a.exe_dir, os.path.join(pkg, "Game_Windows"))
        exe = "added"
    else:
        open(os.path.join(pkg, "PUT_THE_GAME_BUILD_HERE.txt"), "w").write("Unity: Second Opinion -> Build Windows (.exe), then pass --exe-dir Builds/Windows.\n")
        exe = "missing (build it in Unity, then pass --exe-dir)"
    zpath = os.path.join(OUT, GROUP + ".zip")
    with zipfile.ZipFile(zpath, "w", zipfile.ZIP_DEFLATED) as z:
        for base, _, files in os.walk(pkg):
            for fn in files:
                full = os.path.join(base, fn)
                z.write(full, os.path.join(GROUP, os.path.relpath(full, pkg)))
    R.p("github.txt: %s · LLM code and data: added · prompt list: added · report: %s · game: %s" % ("link added" if a.github else "PLACEHOLDER link, pass --github", rep, exe))
    R.p("Zip: " + os.path.relpath(zpath, ROOT))


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--no-model", action="store_true", help="skip the live run (no download, works offline)")
    ap.add_argument("--live", nargs="+", default=DEFAULT_LIVE, help="slots for the live run, e.g. sofia1:complaint")
    ap.add_argument("--package", action="store_true", help="also build out/Group_12_eHealth2627.zip")
    ap.add_argument("--github", help="the game's GitHub link, for github.txt")
    ap.add_argument("--report", help="path to the report PDF")
    ap.add_argument("--exe-dir", help="path to the Unity Windows build folder (Builds/Windows)")
    a = ap.parse_args()

    days = load_days()
    if not days:
        raise SystemExit("No game data found in %s" % DATA)
    R = Report()
    title = "Pronto, Dottoressa? - LLM personas: what the course requires"
    print(title + "\nE-Health Methods and Applications (054301) · Politecnico di Milano · A.Y. 2026/2027 · Group 12")
    R.md.write("# " + title + "\n\nE-Health Methods and Applications (054301) · Politecnico di Milano · A.Y. 2026/2027 · Group 12 · generated "
               + datetime.date.today().isoformat() + "\n")
    section_model(R)
    section_settings(R)
    section_system_prompt(R, days)
    section_output(R)
    section_examples(R, days)
    section_full_list(R, days)
    if a.no_model:
        R.h("7. Live run: the model answers in character")
        R.p("Skipped (--no-model). Run without --no-model to see the model answer live.")
    else:
        section_live(R, days, a.live)
    if a.package:
        build_package(R, a)
    os.makedirs(OUT, exist_ok=True)
    path = os.path.join(OUT, "requirements_report.md")
    open(path, "w", encoding="utf-8").write(R.md.getvalue())
    print("\nAll of the above is also in " + os.path.relpath(path, ROOT))


if __name__ == "__main__":
    main()
