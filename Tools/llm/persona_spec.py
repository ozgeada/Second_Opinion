"""Second Opinion - interviews each persona LLM and turns the answers into a game specification.

Lab00 asks us to "transform personas into machine-readable states" and to "ask these personas how they
would interact with a game geared towards them". This script does both:
  1. It asks each persona the same seven questions (QUESTIONS below), in character.
  2. It asks the model to fill a fixed JSON schema (SPEC_SCHEMA) from the persona's own answers.
The result, out/persona_specs.json, drives design choices in the game data:
  * preferred / disliked explanation approaches -> the "best" and "poor/bad" counsel ratings per persona
  * trust and walk-out triggers                -> trust changes and walk-outs (e.g. Alex leaves if lectured)
  * information sources and growth             -> what each persona brings to the desk, day by day

usage:
  python persona_spec.py            # needs the model
  python persona_spec.py --dry-run  # writes the prompts only
"""
import argparse
import json
import os

import persona_llm as P

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "out")

QUESTIONS = [
    "Where do you usually look first when you have a health question, and why do you trust it?",
    "A doctor needs to explain something important to you. Which way works best for you: short orders, a plain summary, a picture card, the evidence and numbers, explaining it back in your own words, options side by side, or a step-by-step demo? Which one would annoy you?",
    "What makes you trust a doctor more during a visit? What makes you trust them less?",
    "What would make you get up and leave a visit before it ends?",
    "Imagine a game where you play a doctor who helps patients like you. What would make it interesting to you, and what would bore you?",
    "Which health topics or products are you following online right now?",
    "What is one thing you find hard to do with health information or health services?",
]

SPEC_SCHEMA = {
    "persona": "sofia | daniel | alex",
    "hls_eu_weakest_domain": "string",
    "sources": ["string"],
    "preferred_approaches": ["orders|summary|visual|evidence|teachback|options|demo"],
    "disliked_approaches": ["orders|summary|visual|evidence|teachback|options|demo"],
    "trust_up": ["string"],
    "trust_down": ["string"],
    "walkout_triggers": ["string"],
    "game_wishes": ["string"],
    "hard_tasks": ["string"],
}

INTERVIEW_USER = ("A game designer is interviewing you about your habits, out of the clinic. Answer the question honestly, "
                  "in character, in two to four sentences. Return JSON: {\"text\": \"...\", \"emo\": \"calm\"}.\n\nQuestion: %s")
EXTRACT_SYSTEM = ("You convert interview answers into a JSON specification for a game. Use only what the answers say. "
                  "Return JSON only, matching this schema exactly:\n" + json.dumps(SPEC_SCHEMA, indent=1))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--dry-run", action="store_true")
    a = ap.parse_args()
    os.makedirs(OUT, exist_ok=True)
    specs, log = {}, open(os.path.join(OUT, "prompt_log.jsonl"), "a", encoding="utf-8")
    for pid in ("sofia", "daniel", "alex"):
        system = P.build_system_prompt(pid, "an interview outside the game")
        answers = []
        for q in QUESTIONS:
            user = INTERVIEW_USER % q
            line = None
            if not a.dry_run:
                line, _, _ = P.generate_line(system, user, config=P.SPEC_CONFIG)
            answers.append({"q": q, "a": line["text"] if line else None})
            log.write(json.dumps({"task": "interview", "persona": pid, "model": P.MODEL_ID, "config": P.SPEC_CONFIG, "system": system, "user": user, "result": line}, ensure_ascii=False) + "\n")
        transcript = "\n".join("Q: %s\nA: %s" % (x["q"], x["a"]) for x in answers)
        user = "Persona id: %s\n\nInterview:\n%s" % (pid, transcript)
        spec = None
        if not a.dry_run:
            raw = P.chat(EXTRACT_SYSTEM, user, dict(P.SPEC_CONFIG, temperature=0.2))
            try:
                spec = json.loads(raw[raw.index("{"):raw.rindex("}") + 1])
            except ValueError:
                spec = {"error": "could not parse", "raw": raw}
        log.write(json.dumps({"task": "extract_spec", "persona": pid, "system": EXTRACT_SYSTEM, "user": user, "result": spec}, ensure_ascii=False) + "\n")
        specs[pid] = {"interview": answers, "spec": spec}
    log.close()
    if not a.dry_run:
        path = os.path.join(OUT, "persona_specs.json")
        json.dump(specs, open(path, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
        print("wrote", path)
    print("prompts logged in", os.path.join(OUT, "prompt_log.jsonl"))


if __name__ == "__main__":
    main()
