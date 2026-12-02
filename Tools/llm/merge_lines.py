"""Second Opinion - puts approved persona lines into the game data.

A team member opens out/day<N>_lines_review.json, reads each generated line next to the current one,
and sets "approved": true for the lines to keep (the text may be edited by hand first). This script then
writes only those lines into Assets/StreamingAssets/Data/day<N>.json and runs the data validator.

Lines that would change a claim id, or that lost the {{claim|...}} markup a rule depends on, are refused,
so an LLM line can never break a game rule.

usage: python merge_lines.py --day 3
"""
import argparse
import json
import os
import re
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
DATA = os.path.normpath(os.path.join(HERE, "..", "..", "Assets", "StreamingAssets", "Data"))
OUT = os.path.join(HERE, "out")


def claim_ids(t):
    return set(re.findall(r"\{\{(\w+)\|", t or ""))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--day", type=int, required=True)
    a = ap.parse_args()
    path = os.path.join(DATA, "day%d.json" % a.day)
    day = json.load(open(path, encoding="utf-8"))
    review = json.load(open(os.path.join(OUT, "day%d_lines_review.json" % a.day), encoding="utf-8"))
    cases = {c["id"]: c for c in day["cases"]}
    merged = refused = 0
    for r in review:
        if not r.get("approved") or not r.get("generated"):
            continue
        c, slot, new = cases[r["case"]], r["slot"], r["generated"]
        kind, _, key = slot.partition(":")
        if kind == "complaint":
            target, field = c, "complaint"
        elif kind == "chip":
            target, field = next(x for x in c["chips"] if x["id"] == key), "a"
        elif kind == "link":
            target, field = next(x for x in c["links"] if x["claim"] == key), "re"
        else:
            target, field = next(x for x in c["counsel"] if x["approach"] == key), "re"
        if claim_ids(target.get(field)) != claim_ids(new["text"]):
            print("refused (claim markup changed):", r["case"], slot)
            refused += 1
            continue
        target[field] = new["text"]
        if field == "complaint":
            c["complaintEmo"] = new.get("emo", c.get("complaintEmo", "calm"))
        elif "emo" in target:
            target["emo"] = new.get("emo", target["emo"])
        merged += 1
    json.dump(day, open(path, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    print("merged %d lines, refused %d, into %s" % (merged, refused, path))
    sys.exit(subprocess.call([sys.executable, os.path.join(HERE, "..", "validate_data.py"), DATA]))


if __name__ == "__main__":
    main()
