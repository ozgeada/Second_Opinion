"""Second Opinion - generates what the three LLM personas say in each visit.

For every visit where the patient is Sofia, Daniel or Alex, the script builds one prompt per "slot":
  * complaint   - the opening line, with the claims the visit is built around ({{claim_id|...}} markup)
  * chip:<id>   - the answer to each question the doctor can ask
  * link:<id>   - the reply when the doctor shows the evidence that contradicts a claim
  * counsel:<a> - the reaction to each of the seven ways of explaining
The scene facts (what the patient believes, what is on the desk, what the doctor said) come from the
game data, so the persona never invents medical facts; the persona only decides HOW to say it.

usage:
  python generate_lines.py --day 3                 # needs the model (GPU or a patient CPU)
  python generate_lines.py --day 3 --dry-run       # no model: writes the exact prompts only
  python generate_lines.py --day 3 --persona sofia # one persona only
Outputs:
  out/day<N>_lines_review.json  lines waiting for a team member to approve ("approved": false)
  out/prompt_log.jsonl          every prompt sent (system + user), with the result and the attempts
"""
import argparse
import json
import os
import re
import time

import persona_llm as P

HERE = os.path.dirname(os.path.abspath(__file__))
DATA = os.path.normpath(os.path.join(HERE, "..", "..", "Assets", "StreamingAssets", "Data"))
OUT = os.path.join(HERE, "out")
PERSONAS = ("sofia", "daniel", "alex")
APPROACH_NAMES = {"orders": "gives short orders ('trust me, do this')", "summary": "gives a plain, short summary",
                  "visual": "hands over a visual card with three steps", "evidence": "shows labels, numbers and studies",
                  "teachback": "asks you to explain the plan back in your own words", "options": "lays out options and risks side by side, with numbers",
                  "demo": "walks you through it step by step, doing it together"}


def strip_markup(t):
    """{{c_x|words}} -> words, [[term|words]] -> words, so the scene reads naturally inside a prompt."""
    t = re.sub(r"\{\{\w+\|([^}]+)\}\}", r"\1", t or "")
    return re.sub(r"\[\[\w+\|([^\]]+)\]\]", r"\1", t)


def scene(case):
    """A short, factual description of the visit, built only from the game data.
    The doctor's own explanation cards (id "card") are left out: the patient hasn't seen them yet."""
    items = "; ".join("%s: %s" % (strip_markup(i["t"]), strip_markup(i["b"]).replace("\n", " / ")) for i in case.get("items", []) if i["id"] != "card")
    return ("Visit: %s, %s, %s. Situation: %s\nWhat you believe at the start: %s\nThings on the desk during the visit: %s"
            % (case["name"], case["age"], case["job"], strip_markup(case["enter"]), strip_markup(case["complaint"]), items))


def claims_in(text):
    return re.findall(r"\{\{(\w+)\|([^}]+)\}\}", text or "")


def slots(case):
    """Yields (slot_id, user_prompt, claim_id_to_keep, current_text) for one visit."""
    sc = scene(case)
    cl = claims_in(case["complaint"])
    keep = " ".join("Include the claim %s as {{%s|...}} (meaning: %s)." % (cid, cid, words) for cid, words in cl)
    yield ("complaint",
           sc + "\n\nTask: say your opening line to the doctor, in your own voice. " + keep,
           [cid for cid, _ in cl], case["complaint"])
    for ch in case.get("chips", []):
        if not ch.get("q") or ch.get("el"):
            continue
        ccl = claims_in(ch.get("a", ""))
        extra = "".join(" Include the claim %s as {{%s|...}} (meaning: %s)." % (cid, cid, words) for cid, words in ccl)
        yield ("chip:" + ch["id"],
               sc + "\n\nThe doctor asks: \"%s\"\nThe true answer, in facts: %s\nTask: answer in your own voice.%s" % (ch["q"], strip_markup(ch.get("a", "")), extra),
               [cid for cid, _ in ccl], ch.get("a", ""))
    for ln in case.get("links", []):
        yield ("link:" + ln["claim"],
               sc + "\n\nThe doctor shows you evidence and says: \"%s\"\nTask: react in one or two sentences, true to your persona." % strip_markup(ln["el"]),
               None, ln.get("re", ""))
    for co in case.get("counsel", []):
        how = APPROACH_NAMES.get(co["approach"], co["approach"])
        said = (" The doctor says: \"%s\"" % strip_markup(co["el"])) if co.get("el") else ""
        yield ("counsel:" + co["approach"],
               sc + "\n\nThe doctor %s.%s\nTask: react in one or two sentences. React the way this persona really would to this kind of explanation, positively or not." % (how, said),
               None, co.get("re", ""))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--day", type=int, required=True)
    ap.add_argument("--persona", choices=PERSONAS)
    ap.add_argument("--dry-run", action="store_true", help="write the prompts without loading the model")
    a = ap.parse_args()
    day = json.load(open(os.path.join(DATA, "day%d.json" % a.day), encoding="utf-8"))
    os.makedirs(OUT, exist_ok=True)
    label = "%s, %s" % (day["weekday"], day["name"])
    review, log = [], open(os.path.join(OUT, "prompt_log.jsonl"), "a", encoding="utf-8")
    for case in day["cases"]:
        pid = case.get("persona")
        if pid not in PERSONAS or (a.persona and pid != a.persona):
            continue
        system = P.build_system_prompt(pid, label)
        for slot, user, claim, current in slots(case):
            entry = {"day": a.day, "case": case["id"], "persona": pid, "slot": slot, "model": P.MODEL_ID, "config": P.GEN_CONFIG,
                     "system": system, "user": user, "time": time.strftime("%Y-%m-%d %H:%M")}
            if a.dry_run:
                entry["result"] = None
            else:
                line, tries, reason = P.generate_line(system, user, need_claim=claim)
                entry.update(result=line, attempts=tries, rejected_because=reason)
                review.append({"case": case["id"], "slot": slot, "current": current, "generated": line, "approved": False})
            log.write(json.dumps(entry, ensure_ascii=False) + "\n")
    log.close()
    if not a.dry_run:
        path = os.path.join(OUT, "day%d_lines_review.json" % a.day)
        json.dump(review, open(path, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
        print("wrote", path, "-", len(review), "lines to review")
    print("prompts logged in", os.path.join(OUT, "prompt_log.jsonl"))


if __name__ == "__main__":
    main()
