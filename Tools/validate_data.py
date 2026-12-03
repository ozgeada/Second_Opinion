"""Second Opinion - checks the dialogue-bank JSON before Unity reads it.

Every id a rule, chip, link or tutorial step points at must exist. Run it after
the persona LLMs' lines are approved and make_data.py has written the JSON.

usage: python validate_data.py <folder with common.json, day0.json ...>
exit code 1 when something is wrong.
"""
import json, os, re, sys

LOOKS = {"elena", "bruna", "nonna", "pharm", "bruno", "sofia", "daniel", "alex", "paola", "ada", "benassi",
         "giorgio", "sergio", "marta", "marco", "walkA", "walkB", "walkC",
         "gino", "luca", "davide", "irene", "silvia", "ornella", "nadia", "regular", "carla", "livia"}
APPROACH = {"orders", "summary", "visual", "evidence", "teachback", "options", "demo"}
RATINGS = {"best", "good", "neutral", "poor", "bad"}
EMOS = {"calm", "anxious", "defensive", "annoyed", "relieved", "curious", ""}
OUTS = {"correct", "acceptable", "mistreatment", ""}
EVENTS = {"moved", "desk", "callIn", "stamp", "next", "link", "focus", "report", "ledger", "shop", "bed", "chip:any", "counsel:any"}
EVENT_PREFIX = ("used:", "scene:", "chip:", "examined:", "counsel:", "exam:", "book:")
HIGHLIGHTS = {"hud", "callIn", "trust", "outcome", "inspect", "focus", "book"}
HL_PREFIX = ("chip:", "item:", "appr:", "stamp:", "exam:")
INTER = {"flat": {"photo", "board", "laptop", "fibo", "books", "kitchen", "bed", "door:out"},
         "square": {"bruna", "kiosk", "window", "billboard", "fountain", "stand", "door:flat", "door:care", "door:clinic", "door:pharmacy", "door:bar"},
         "bar": {"nadia", "espresso", "barpaper", "bartv", "bacheca", "regular", "door:out"},
         "clinic": {"poster", "drawer", "chair", "door:out", "benassi"},
         "pharmacy": {"pharm", "solea", "leaflets", "door:out"},
         "care": {"nonna", "nightstand", "door:out"}}
ALL_INTER = set().union(*INTER.values())
ACTIONS = {"newspaper", "chair", "laptop", "board", "bed", "cutscene"}
EFFECTS = {"rested", "journals", "mood", ""}

errors = []


def err(where, msg):
    errors.append(where + ": " + msg)


def tokens_in(text, kind):
    if not text:
        return []
    pat = r"\[\[(\w+)\|[^\]]+\]\]" if kind == "term" else r"\{\{(\w+)\|[^}]+\}\}"
    return re.findall(pat, text)


def check_case(c, day, terms, pages, tips, prev_cases):
    w = "day%d/%s" % (day, c["id"])
    items = {i["id"] for i in c.get("items", [])}
    chips = {ch["id"] for ch in c.get("chips", [])}
    exams = {e["id"] for e in c.get("exams", [])}
    tests = {t["id"] for t in c.get("tests", [])}
    specials = {s["id"] for s in c.get("specials", [])}
    claims = set(tokens_in(c.get("complaint", ""), "claim"))
    for ch in c.get("chips", []):
        claims |= set(tokens_in(ch.get("a", ""), "claim"))
        for it in ch.get("items", []):
            if it not in items: err(w, "chip %s gives unknown item %s" % (ch["id"], it))
        if ch.get("emo", "") not in EMOS: err(w, "chip %s emo %s" % (ch["id"], ch.get("emo")))
    for ci in c.get("complaintIf", []):
        claims |= set(tokens_in(ci.get("text", ""), "claim"))
    if c.get("who") not in LOOKS: err(w, "unknown look " + str(c.get("who")))
    for it in c.get("startItems", []):
        if it not in items: err(w, "start item %s unknown" % it)
    for si in c.get("startIf", []):
        for it in si.get("items", []):
            if it not in items: err(w, "startIf item %s unknown" % it)
    for e in c.get("exams", []):
        if e.get("item") not in items: err(w, "exam %s item %s unknown" % (e["id"], e.get("item")))
        for o in e.get("overrides", []):
            if o["item"] not in items: err(w, "override item %s unknown" % o["item"])
    for t in c.get("tests", []):
        if "ok" not in t: err(w, "test %s has no ok flag" % t["id"])
    for s in c.get("specials", []):
        if s.get("item") and s["item"] not in items: err(w, "special %s item unknown" % s["id"])
        if s.get("o", "") not in OUTS: err(w, "special %s outcome %s" % (s["id"], s.get("o")))
    for l in c.get("links", []):
        if l["claim"] not in claims: err(w, "link claim %s is not marked in any line" % l["claim"])
        for it in l["items"]:
            if it not in items: err(w, "link %s item %s unknown" % (l["claim"], it))
    for d in c.get("deductions", []):
        for h in d.get("hl", []):
            if h not in claims and h not in items: err(w, "deduction highlight %s unknown" % h)
    seen = set()
    for co in c.get("counsel", []):
        a = co["approach"]
        if a not in APPROACH: err(w, "counsel approach %s" % a)
        if a in seen: err(w, "counsel approach %s twice" % a)
        seen.add(a)
        if co["r"] not in RATINGS: err(w, "counsel %s rating %s" % (a, co["r"]))
        if co.get("item") and co["item"] not in items: err(w, "counsel %s item unknown" % a)
        if co.get("needs") and co["needs"] not in items: err(w, "counsel %s needs unknown item" % a)
        for n in co.get("needsAny", []):
            if n not in items: err(w, "counsel %s needsAny unknown item %s" % (a, n))
        if co.get("needsChip") and co["needsChip"] not in chips: err(w, "counsel %s needsChip unknown" % a)
        if co.get("emo", "") not in EMOS: err(w, "counsel %s emo" % a)
    if seen != APPROACH: err(w, "counsel misses approaches %s" % sorted(APPROACH - seen))
    treat_ids = {o["id"] for o in c.get("treat", [])}

    def tok_ok(tok):
        neg = tok.startswith("!")
        tok = tok[1:] if neg else tok
        for alt in tok.split("|"):
            kind, _, rest = alt.partition(":")
            if kind == "chip" and rest not in chips: return False
            if kind == "exam" and rest not in exams: return False
            if kind == "test" and rest not in tests: return False
            if kind == "special" and rest not in specials: return False
            if kind in ("item", "has") and rest not in items: return False
            if kind == "link" and rest not in claims: return False
            if kind == "book" and rest not in pages: return False
            if kind == "rating" and rest not in ("good", "best"): return False
            if kind == "portal" and rest != "ok": return False
            if kind == "prev" and rest.split(":")[0] not in prev_cases: return False
            if kind not in ("chip", "exam", "test", "special", "item", "has", "link", "book", "rating", "portal", "prev", "flag", "clue"): return False
        return True

    for r in c.get("outcomes", []):
        st = r["stamp"]
        k, _, opt = st.partition(":")
        if k not in ("treat", "order", "refer", "reassure"): err(w, "outcome stamp %s" % st)
        if k == "treat" and opt and opt not in treat_ids: err(w, "outcome stamp option %s unknown" % st)
        if r.get("o", "") not in OUTS or not r.get("o"): err(w, "outcome rule needs o")
        for n in r.get("need", []):
            if not tok_ok(n): err(w, "outcome token %s" % n)
        for m in r.get("missing", []):
            if not tok_ok(m["need"]): err(w, "missing token %s" % m["need"])
        if not r.get("why") and not r.get("prefix"): err(w, "outcome rule %s needs why or prefix" % st)
    for o in c.get("treat", []):
        if not o.get("o"):
            if not any(r["stamp"] == "treat:" + o["id"] for r in c.get("outcomes", [])):
                err(w, "treat option %s has no outcome rule" % o["id"])
    for n in c.get("literacyNeed", []):
        if not tok_ok(n): err(w, "literacy token %s" % n)
    for x in c.get("trustIf", []) + c.get("enterIf", []) + c.get("startIf", []) + c.get("complaintIf", []):
        if not tok_ok(x["need"]): err(w, "condition token %s" % x["need"])
    for ch in c.get("chips", []):
        if ch.get("showIf") and not tok_ok(ch["showIf"]): err(w, "chip showIf %s" % ch["showIf"])
    for t in c.get("tests", []) + c.get("exams", []) + c.get("specials", []):
        if t.get("showIf") and not tok_ok(t["showIf"]): err(w, "showIf %s" % t["showIf"])
    for h in c.get("tips", []):
        if h["id"] not in tips: err(w, "tip %s unknown" % h["id"])
    for b in c.get("bookItems", []):
        if b["page"] not in pages or b["item"] not in items: err(w, "bookItem %s" % b)
    # every [[term]] used anywhere in the case
    blob = json.dumps(c, ensure_ascii=False)
    for t in tokens_in(blob, "term"):
        if t not in terms: err(w, "term %s unknown" % t)
    if c.get("persona") and not c.get("domain"): err(w, "persona case without domain")
    if not c.get("check"): err(w, "no check card")
    return claims


def main():
    folder = sys.argv[1] if len(sys.argv) > 1 else "."
    common = json.load(open(os.path.join(folder, "common.json"), encoding="utf-8"))
    terms = {t["id"] for t in common["terms"]}
    pages = {p["id"] for p in common["pages"]}
    tips = {t["id"] for t in common["tips"]}
    for p in common["pages"]:
        for t in tokens_in(p["body"], "term"):
            if t not in terms: err("page " + p["id"], "term %s unknown" % t)
    for b in common["blind"]:
        if b["page"] not in pages: err("blind " + b["id"], "page unknown")
    prev_cases = set()
    for d in range(8):
        path = os.path.join(folder, "day%d.json" % d)
        day = json.load(open(path, encoding="utf-8"))
        w = "day%d" % d
        cases = {c["id"]: c for c in day["cases"]}
        for q in day["queue"]:
            if q not in cases: err(w, "queue id %s unknown" % q)
        if len(day.get("waiting", [])) != len(day["queue"]): err(w, "waiting list length differs from queue")
        for i, q in enumerate(day["queue"]):
            if q in cases and day["waiting"][i] != cases[q]["who"]: err(w, "waiting[%d] %s is not %s" % (i, day["waiting"][i], cases[q]["who"]))
        if day.get("newPage") and day["newPage"] not in pages: err(w, "newPage unknown")
        cuts = {c["id"] for c in day.get("cutscenes", [])}
        for c in day["cases"]:
            if c.get("cut") and c["cut"] not in cuts: err(w, "cutscene %s missing" % c["cut"])
            check_case(c, d, terms, pages, tips, prev_cases | set(cases))
        for t in day.get("tipsOn", []):
            if t not in tips: err(w, "tipsOn %s unknown" % t)
        for e in day.get("town", []):
            if e["id"] not in ALL_INTER: err(w, "town entry %s has no interactable" % e["id"])
            if e.get("action") and e["action"] not in ACTIONS: err(w, "town action %s" % e["action"])
            if e.get("action") == "cutscene":
                if e.get("effect") not in cuts: err(w, "town cutscene %s missing" % e.get("effect"))
            elif e.get("effect", "") not in EFFECTS: err(w, "town effect %s" % e.get("effect"))
            if e["phase"] not in ("morning", "evening", "any"): err(w, "town phase %s" % e["phase"])
            if not e.get("lines") and not e.get("action"): err(w, "town entry %s says nothing" % e["id"])
        if day.get("nightCut") and day["nightCut"] not in cuts: err(w, "nightCut %s missing" % day["nightCut"])
        for ev in day.get("events", []):
            if not ev.get("choices"): err(w, "event %s needs at least one choice (the modal has no other button)" % ev["id"])
            if ev["after"] not in cases: err(w, "event %s after unknown case" % ev["id"])
            if ev.get("actor") and ev["actor"] not in LOOKS: err(w, "event actor unknown")
        for s in day.get("tutorial", []):
            u = s.get("until", "")
            for alt in u.split("|"):
                if alt and alt not in EVENTS and not alt.startswith(EVENT_PREFIX): err(w, "tutorial %s until %s" % (s["id"], alt))
            h = s.get("highlight", "")
            if h and h not in HIGHLIGHTS and not h.startswith(HL_PREFIX): err(w, "tutorial %s highlight %s" % (s["id"], h))
            for o in (s.get("objective") or "").split("|"):
                if o and o not in ALL_INTER: err(w, "tutorial %s objective %s" % (s["id"], o))
            if not u and not s.get("button"): err(w, "tutorial step %s can never finish" % s["id"])
        prev_cases |= set(cases)
        if sum(b["amount"] for b in day["bills"]) <= 0: err(w, "no bills")
    if errors:
        print("\n".join(errors))
        print("%d problem(s)" % len(errors))
        sys.exit(1)
    print("Data OK: common + day0..day7, all references resolve.")


if __name__ == "__main__":
    main()
