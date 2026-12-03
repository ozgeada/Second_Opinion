# Day 5, Friday: "Same address" - reading labels, the personas bring the clues, one factory behind every brand
from common_data import L

def C(approach, r, **k):
    d = dict(approach=approach, r=r); d.update(k); return d

PAOLA5 = dict(
    # An everyday visit: a flu jab on a heavy day. Paola remembers Monday.
    id="paola5", who="paola", name="Paola Ricci", age=44, job="Accountant", persona="", trust=55,
    skill="Everyday visit: the flu jab",
    trustIf=[dict(need="prev:paola1:correct", value=70)],
    enter="Paola Ricci, 44, sits down and is already rolling up her left sleeve.",
    complaint="Just the flu jab today, Dottoressa. Only, I've got a bit of a cold, {{c_cold|so maybe I can't have it today?}}", complaintEmo="calm",
    complaintIf=[dict(need="prev:paola1:correct", text="No tumours this week, I promise. I slept, I stopped googling at night. I've come for the flu jab. Only, I've got a bit of a cold, {{c_cold|so maybe I can't have it today?}}")],
    chips=[
        dict(id="fever", q="Any fever, or do you feel properly ill?", a="No fever. A runny nose since Tuesday, that's all.", emo="calm"),
        dict(id="allergy", q="Any allergies, or a bad reaction to a vaccine before?", a="Never. I had the jab last year, just a sore arm.", emo="calm"),
        dict(id="meds", q="Do you take any medicines?", a="Only the pill.", emo="calm"),
        dict(id="why", q="What made you come for it?", a="My mother is eighty. I see her every Sunday.", emo="relieved", trust=4),
    ],
    items=[
        dict(id="temp", t="Temperature and quick check", b="36.7 °C · throat a little red · chest clear\nA mild cold, no fever"),
        dict(id="card", t="Visual card: after the jab", b="1 · Sore arm or a mild temperature for a day or two is normal\n2 · Paracetamol is fine if you need it\n3 · Call us if you have trouble breathing or a high fever"),
    ],
    exams=[dict(id="temp", name="Temperature and quick check", min=3, item="temp", line="Elena takes her temperature and listens to her chest.")],
    tests=[dict(id="flutest", name="Flu swab first", min=2, ok=False, line="A flu swab is sent to the lab.")],
    links=[dict(claim="c_cold", items=["temp"], req=False, el="A runny nose without a fever is no reason to wait. We only postpone the jab if you're properly ill with a temperature.", re="Oh good. I was ready to come back next week.", emo="relieved")],
    deductions=[dict(think="A cold, or an illness with a fever? Only one of them is a reason to wait.", why="A mild illness without fever is not a reason to postpone a flu vaccine. Moderate or severe illness with a fever is.", hl=["c_cold"])],
    counsel=[
        C("summary", "best", el="Sore arm for a day or two, maybe a slight temperature. Paracetamol is fine. Anything more, you call me.", re="Sore arm, paracetamol, call you. Easy.", emo="relieved"),
        C("visual", "good", item="card", re="For the fridge. Next to Monday's card.", emo="relieved"),
        C("teachback", "good", el="Tell me what's normal after the jab, and when you'd call.", re="Sore arm, maybe a bit warm. Call if I can't breathe or the fever's high.", emo="calm"),
        C("evidence", "neutral", re="(She skims the leaflet.) Fine, fine.", emo="calm"),
        C("options", "neutral", re="I already chose. That's why I'm here.", emo="calm"),
        C("orders", "neutral", el="Sleeve up.", re="Already up.", emo="calm"),
        C("demo", "neutral", re="A demo? Of a needle?", emo="curious"),
    ],
    treat=[
        dict(id="jab", label="Give the flu vaccine today, and say what to expect", o="", why=""),
        dict(id="wait", label="Postpone the jab for two weeks, until the cold is gone", o="acceptable", why="Safe, but a cold without fever is no reason to wait, and the flu season won't."),
    ],
    refer=[],
    outcomes=[
        dict(stamp="treat:jab", need=["exam:temp", "rating:good"], o="correct", why="No fever checked first, the jab given, and she knows what a normal reaction looks like."),
        dict(stamp="treat:jab", need=[], o="acceptable", prefix="Jab given, but ", missing=[dict(need="exam:temp", text="you didn't check for a fever first."), dict(need="rating:good", text="she doesn't know what's normal afterwards.")]),
        dict(stamp="reassure", need=[], o="acceptable", why="She leaves without the jab she came for."),
    ],
    check="A cold without fever doesn't stop a flu jab. A sore arm for a day or two is normal.",
    hold=["", "calm"],
)

SOFIA5 = dict(
    id="sofia5", who="sofia", name="Sofia Romano", age=27, job="Marketing specialist", persona="sofia", trust=60,
    skill="Evaluating reliability: spotting a campaign", domain=dict(k="Evaluating reliability", **{"from": 9}),
    cut="sofia5",
    trustIf=[dict(need="prev:sofia4:literacy", value=78), dict(need="prev:sofia4:walked", value=40)],
    enter="Sofia Romano sits down with six screenshots laid out on her phone like playing cards.",
    complaint="Look. Six creators I follow posted about SOLÉA Glow this week. Same words. {{c_coinc|Maybe it's just a trend?}} Also, {{c_glow|the gummies are great for my hair}}, so I'm still taking them.", complaintEmo="curious",
    complaintIf=[dict(need="prev:sofia4:literacy", text="I paused the gummies like you said. Then I found this. Six creators, same words. {{c_coinc|It could still be a coincidence, right?}} And honestly, {{c_glow|the gummies were great for my hair}}.")],
    chips=[
        dict(id="when", q="When were they posted?", a="All on Tuesday. All around seven in the evening.", items=["posts"], emo="curious"),
        dict(id="agency", q="Do the posts have anything in common?", a="A tiny watermark. ‘Bright Lane’. I looked it up.", items=["agency"], emo="curious"),
        dict(id="label", q="Can I see the gummies' label again?", a="Here. I actually read it this time.", items=["label"], emo="calm"),
        dict(id="iron", q="How's your iron?", a="Taking the tablets. No dizziness. I'm boring now.", emo="relieved", showIf="prev:sofia2:correct"),
    ],
    items=[
        dict(id="posts", t="Six posts, one sentence", b="‘My skin has never felt so alive ✨ #SOLÉAGlow’\nSix accounts · all Tuesday, 18:58 to 19:04\nNone marked #ad"),
        dict(id="agency", t="Bright Lane Media (company page)", b="‘Creator campaigns for wellness brands.’\nClients: SOLÉA, Terra Vera, Panacea\n‘A VG Holding company’"),
        dict(id="label", t="SOLÉA Glow gummies (label)", b="Biotin 10,000 µg · zinc · sugar\nMade by: SOLÉA Wellness Srl, Via dell'Industria 14, Lugano\n[[smallprint|Small print]]: ‘May interfere with laboratory tests.’"),
        dict(id="card", t="Visual card: a campaign checklist", b="1 · Same words, same hour → a brief from one agency\n2 · No #ad does not mean unpaid\n3 · Biotin helps hair only if you lack it, and it fools lab tests"),
    ],
    specials=[dict(id="flagads", name="Show her how to report undisclosed ads", min=2, el="Undisclosed ads can be reported to the consumer authority. It takes two minutes.", pt="Reported. All six. That felt amazing.", line="Sofia files a report about the six unmarked posts.")],
    links=[
        dict(claim="c_coinc", items=["posts", "agency"], req=True, el="Same sentence, same six minutes, same agency, and the agency belongs to VG Holding. That's a paid campaign without #ad.", re="I KNEW it. I work in marketing, I should have seen this on Monday.", emo="annoyed"),
        dict(claim="c_glow", items=["label"], req=False, el="Biotin helps hair only if you lack it, which is rare. And the label itself says it fools lab tests.", re="So my hair was just… my hair.", emo="curious"),
    ],
    deductions=[dict(think="Six voices or one script?", why="Identical words posted within minutes point to one brief. The watermark leads to an agency owned by VG Holding.", hl=["c_coinc", "posts"])],
    counsel=[
        C("teachback", "best", el="You found this. Tell me how you'd spot the next one.", re="Same words, same time, a watermark, no #ad. Then who owns the agency. I'm basically a detective now.", emo="relieved"),
        C("visual", "good", item="card", re="Screenshot. This one's going in my highlights.", emo="relieved"),
        C("evidence", "good", re="(She reads the agency page to the end, for once.) VG Holding. Again.", emo="curious"),
        C("summary", "good", el="It's a paid campaign without #ad, from an agency owned by the same group. And you don't need the gummies.", re="Campaign, no gummies. Got it.", emo="calm"),
        C("orders", "neutral", el="Unfollow them all.", re="Already did. That's not the point, though.", emo="defensive"),
        C("options", "neutral", re="Options? I already know what I think.", emo="calm"),
        C("demo", "neutral", re="A demo? I'm the one who found it.", emo="defensive"),
    ],
    treat=[dict(id="more", label="Suggest a higher-dose hair supplement", o="mistreatment", why="More biotin for hair she doesn't need it for, from the same campaign, and more test interference.")],
    refer=[dict(id="derm", label="Refer her to a dermatologist", o="acceptable", why="Her hair is fine. Nothing to refer.")],
    outcomes=[
        dict(stamp="reassure", need=["link:c_coinc", "rating:good"], o="correct", why="She brought the clue, and left knowing exactly how to read the next campaign."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Kind, but ", missing=[dict(need="link:c_coinc", text="the campaign behind the posts was never named."), dict(need="rating:good", text="the explanation didn't land.")]),
    ],
    literacyNeed=["link:c_coinc"],
    check="Many voices with one script are one voice. Look for identical words, timing, watermarks and who owns the agency.",
    hold=["phone", "curious"],
)

SILVIA = dict(
    id="silvia5", who="silvia", name="Silvia Galli", age=46, job="Office manager", persona="", trust=55,
    skill="Reading a supplement label: interactions",
    enter="Silvia Galli, 46, sits down with a supplement box and her father's medicine list. ‘I'm Bruno Galli's daughter.’",
    complaint="Panacea enrolled Papà in a ‘mood programme’ and sent him this. {{c_herbal|It's herbal, so it can't interact}} with his tablets, can it? {{c_checked|The app checked it against his medicines}}.", complaintEmo="anxious",
    startItems=["box"],
    chips=[
        dict(id="meds", q="What does your father take?", a="His pressure tablets, every eight hours. Here's the list.", items=["meds"], emo="calm"),
        dict(id="since", q="How has he been since he started it?", a="Low, still. And his pressure is up, I measure it on his arm now, properly.", items=["diary"], emo="anxious"),
        dict(id="appcheck", q="What exactly did the app check?", a="It said ‘no interactions found’. There's an asterisk.", items=["appnote"], emo="curious"),
        dict(id="mood", q="How is his mood, really?", a="Since Mamma died, he's lonely. He wouldn't say it to an app.", emo="calm"),
    ],
    items=[
        dict(id="box", t="‘Mood+’ (label)", b="[[stjohns|St John's wort]] 900 mg daily\nMade by: SOLÉA Wellness Srl, Via dell'Industria 14, Lugano\n[[smallprint|Small print]]: ‘Ask your doctor if you take other medicines. May reduce the effect of some heart, blood-pressure and blood-thinning medicines.’"),
        dict(id="meds", t="Bruno's medicine list", b="Nifedipine (a blood-pressure tablet), every 8 hours"),
        dict(id="appnote", t="Panacea interaction check", b="‘No interactions found*’\n*‘Checks only medicines bought through partner pharmacies.’"),
        dict(id="diary", t="Silvia's diary of Bruno's pressure (upper arm)", b="Before Mood+: 126/78 · after 10 days: 148/90"),
        dict(id="card", t="Plain summary for the family", b="1 · Stop Mood+: it weakens his pressure tablet\n2 · Keep his tablets, every 8 hours\n3 · For his mood: a talk with us, and company. Not a box."),
    ],
    links=[
        dict(claim="c_herbal", items=["box", "diary"], req=True, el="St John's wort is herbal and still interacts: it makes his pressure tablet work less well. The label says it, and your diary shows it.", re="It's on the box. In the small print. And I measured it myself.", emo="anxious"),
        dict(claim="c_checked", items=["appnote"], req=False, el="Read the asterisk: it only checks medicines bought from partner pharmacies. His tablet comes from the town pharmacy.", re="So it checked nothing. And said ‘no interactions’.", emo="annoyed"),
    ],
    deductions=[dict(think="Herbal doesn't mean inert. Read the small print, then the diary.", why="St John's wort speeds up how the body clears some medicines, including his blood-pressure tablet. His pressure rose after he started it.", hl=["c_herbal", "box"])],
    counsel=[
        C("summary", "best", el="Stop Mood+: it weakens his pressure tablet. Keep the tablets every eight hours. And bring him in: his mood needs a person, not a box.", re="Stop the box, keep the tablets, and bring him in. I can do that.", emo="relieved"),
        C("evidence", "good", re="(She reads the label, then her own diary.) Ten days. 126 to 148.", emo="curious"),
        C("teachback", "good", el="Tell me how you'll check the next thing someone sends him.", re="Read the label for ‘other medicines’, and ask you or the pharmacist. Not the app.", emo="calm"),
        C("visual", "good", item="card", re="A card for the fridge. Papà loves your cards.", emo="relieved"),
        C("options", "neutral", re="Options? He just needs the right thing.", emo="anxious"),
        C("orders", "neutral", el="Bin it.", re="OK… and his mood?", emo="anxious", sticky=True),
        C("demo", "neutral", re="A demo? It's a box of pills.", emo="calm"),
    ],
    treat=[
        dict(id="stop", label="Stop Mood+, keep his tablets, book Bruno for a talk about his mood", o="", why=""),
        dict(id="double", label="Raise his pressure tablets and keep Mood+", o="mistreatment", why="Chasing an interaction with more medicine, instead of removing the cause."),
    ],
    refer=[dict(id="psych", label="Refer Bruno to a psychiatrist", o="acceptable", why="Maybe later. First remove the supplement and talk to him.")],
    outcomes=[
        dict(stamp="treat:stop", need=["link:c_herbal", "rating:good"], o="correct", why="The interaction read off the label and proven by her own diary, the supplement stopped, and his loneliness taken seriously."),
        dict(stamp="treat:stop", need=[], o="acceptable", prefix="The right plan, but ", missing=[dict(need="link:c_herbal", text="she still thinks herbal can't interact."), dict(need="rating:good", text="the family won't know how to check the next box.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="He stays on a supplement that weakens his blood-pressure tablet."),
    ],
    check="Herbal can interact. Read ‘other medicines’ on every label, and ask a pharmacist, not an app.",
    hold=["pillbox", "anxious"],
)

ALEX5 = dict(
    id="alex5", who="alex", name="Alex Moretti", age=38, job="Freelance graphic designer", persona="alex", trust=50,
    skill="Judging case by case, not all-or-nothing", domain=dict(k="Determining relevance", **{"from": 8}),
    cut="alex5",
    trustIf=[dict(need="prev:alex4:literacy", value=66), dict(need="prev:alex4:walked", value=25)],
    enter="Alex Moretti puts two boxes on the desk, side by side, before he sits down.",
    complaint="Terra Vera. SOLÉA. {{c_tv|Terra Vera was supposed to be the anti-pharma one}}. Same address. So {{c_allfake|everything is fake: doctors, pharma, naturals, all of it. Nothing can be trusted}}.", complaintEmo="annoyed",
    startItems=["boxes"],
    startIf=[dict(need="prev:alex2:test:diary2", items=["diary"])],
    chips=[
        dict(id="find", q="How did you find it?", a="Graphic designer. I zoom in on labels for fun. Same street, same number.", emo="annoyed"),
        dict(id="bp", q="How's your blood pressure?", a="Down since I stopped the tea. 156 to 138. Measured properly. Don't gloat.", emo="calm", showIf="has:diary"),
        dict(id="bp2", q="Are you measuring at home?", a="On and off. I don't trust anything right now, remember?", emo="defensive", showIf="!has:diary"),
        dict(id="who", q="Who did you tell?", a="My followers. Twenty thousand. And UNFILTERED's comment section, which deleted it.", emo="annoyed"),
    ],
    items=[
        dict(id="boxes", t="Two labels, side by side", b="Terra Vera ‘Pressure Balance’ · Made by: Via dell'Industria 14, Lugano\nSOLÉA Gut Reset · Made by: Via dell'Industria 14, Lugano"),
        dict(id="diary", t="His diary, without the tea", b="Week 1: 152 → 146 · Week 2: 142 → 138\nMeasured properly, every morning"),
        dict(id="bpnow", t="Blood pressure, [[measure|measured properly]]", b="1st: 138/86 · 2nd: 136/84"),
        dict(id="card", t="How to judge a claim, case by case", b="1 · Who makes it, and who pays? (the label, the sponsor)\n2 · What do my own numbers say, measured properly?\n3 · What does a source with nothing to sell say?\nNot ‘trust all’ or ‘trust nothing’: check each one."),
    ],
    exams=[dict(id="vitals", name="Vitals, measured properly", min=3, item="bpnow", line="Elena seats him, waits five minutes, and takes two readings.")],
    links=[
        dict(claim="c_allfake", items=["bpnow", "diary"], req=True, el="Your own numbers, measured properly, went from 156 to 138 when you stopped the tea. That's evidence you can trust, and you collected it.", re="My numbers. Measured by me. OK. Not everything is fake.", emo="curious"),
        dict(claim="c_tv", items=["boxes"], req=False, el="You found it: the ‘pharma’ brand and the ‘anti-pharma’ brand are one company. They sell both sides.", re="They sell the fight. And we buy both teams' shirts.", emo="annoyed"),
    ],
    deductions=[dict(think="One betrayal, so trust nothing? What evidence did he collect himself?", why="‘Everything is fake’ is as uncritical as ‘everything is true’. His own diary, measured properly, is real evidence.", hl=["c_allfake"])],
    counsel=[
        C("evidence", "best", item="card", re="Who pays, my numbers, a source with nothing to sell. Case by case. Fine. That's actually… a method.", emo="curious", needs="bpnow", needsMsg="Measure his blood pressure first."),
        C("options", "good", re="Keep measuring, keep off the tea, decide on tablets in a month with real numbers. Deal.", emo="calm", needs="bpnow", needsMsg="Measure his blood pressure first."),
        C("teachback", "good", el="Tell me how you'll judge the next claim.", re="Label, sponsor, my own numbers, and someone with nothing to sell. Even you.", emo="calm"),
        C("summary", "neutral", re="Short. Fine.", emo="defensive"),
        C("visual", "neutral", re="I designed better cards than this.", emo="defensive"),
        C("orders", "bad", el="Trust your doctor and forget the rest.", re="That's exactly the ‘trust us’ I'm done with.", emo="annoyed", walkIfLow=True),
        C("demo", "neutral", re="A demo of reading? I found the address.", emo="annoyed"),
    ],
    specials=[dict(id="conspiracy", name="Tell him he's overreacting", min=1, walk=True, el="You're overreacting, Alex.", pt="Twenty thousand people disagree. Bye.", trust=-40)],
    treat=[dict(id="pills", label="Start blood-pressure tablets today", o="acceptable", why="Not needed yet: his numbers are falling without the tea; recheck in a month.")],
    refer=[dict(id="cardio", label="Refer him to a cardiologist", o="acceptable", why="Not needed: his pressure is improving.")],
    outcomes=[
        dict(stamp="reassure", need=["exam:vitals", "link:c_allfake", "rating:good"], o="correct", why="From ‘everything is fake’ to a method: his own measured numbers, case by case."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Fine for now, but ", missing=[dict(need="exam:vitals", text="his pressure wasn't measured."), dict(need="link:c_allfake", text="he still trusts nothing at all."), dict(need="rating:good", text="the method didn't land.")]),
    ],
    literacyNeed=["link:c_allfake"],
    check="Not ‘trust everything’ and not ‘trust nothing’. Check who pays, and what your own measured numbers say.",
    hold=["paper", "annoyed"],
)

ORNELLA = dict(
    id="ornella5", who="ornella", name="Ornella Rizzi", age=70, job="Retired seamstress", persona="", trust=55,
    skill="Warning signs that pass",
    enter="Ornella Rizzi, 70, sits down, flexing her right hand as if testing it.",
    complaint="Yesterday my arm went weak for twenty minutes. I couldn't hold the needle. {{c_fatigue|Panacea said it's fatigue, rest and try Energy+}}. And {{c_gone|it went away, so it's nothing}}.", complaintEmo="calm",
    chips=[
        dict(id="what", q="Tell me exactly what happened.", a="Right arm heavy, my mouth felt funny, my words came out wrong for a minute. Then it all went away.", emo="anxious"),
        dict(id="when", q="When was it?", a="Yesterday at four. I thought, I'm old, I'm tired.", emo="calm"),
        dict(id="heart", q="Do you know of any heart rhythm trouble?", a="The old doctor said ‘a bit irregular’ once. I never went back.", emo="calm"),
        dict(id="app", q="What did the app ask?", a="How I slept, how much I walk. It suggested Energy+. Veridane, I think.", items=["appcheck"], emo="curious"),
    ],
    items=[
        dict(id="appcheck", t="Panacea symptom check", b="‘Likely: fatigue · Risk: LOW’\nSuggested: Veridane Energy+\n[[smallprint|Small print]]: ‘Not for sudden weakness or speech problems. Call 112.’"),
        dict(id="exam", t="Exam and vitals", b="Strength and speech normal now · [[bp|blood pressure]] 168/94\nPulse 96, irregularly irregular: possible atrial fibrillation"),
        dict(id="fast", t="[[tia|Mini-stroke]] warning signs: FAST", b="Face drooping · Arm weakness · Speech trouble · Time to call 112\nEven if it passes: a mini-stroke can come before a stroke"),
    ],
    exams=[dict(id="exam", name="Exam, vitals and pulse", min=4, item="exam", line="Elena checks her face, arms and speech, then feels her pulse: irregular."), ],
    links=[
        dict(claim="c_gone", items=["fast"], req=True, el="Weakness and wrong words that pass can be a mini-stroke, a warning before a bigger one. It needs checking today.", re="Today? But I feel fine now.", emo="anxious"),
        dict(claim="c_fatigue", items=["appcheck"], req=False, el="Its own small print: not for sudden weakness or speech problems.", re="And it sold me Energy+.", emo="annoyed"),
    ],
    deductions=[dict(think="It passed. Does that make it harmless?", why="Sudden one-sided weakness and speech trouble that resolve are a mini-stroke until proven otherwise. With an irregular pulse, the stroke risk is high.", hl=["c_gone", "c_fatigue"])],
    counsel=[
        C("summary", "best", el="What you had yesterday could be a mini-stroke. It passed, but it's a warning. You need a same-day stroke assessment. I'm arranging it now.", re="Now? All right. My daughter can drive me.", emo="anxious"),
        C("orders", "good", el="You're going to the stroke unit today. I'll call ahead.", re="Yes, Dottoressa.", emo="anxious"),
        C("teachback", "good", el="Tell me what you'll do if it comes back.", re="Face, arm, speech: I call 112 at once. Not the app.", emo="calm"),
        C("visual", "good", item="fast", re="FAST. I'll stitch it on a cushion.", emo="calm"),
        C("evidence", "neutral", re="I believe you. Just tell me where to go.", emo="anxious"),
        C("options", "poor", re="Options? You're making me nervous.", emo="anxious"),
        C("demo", "poor", re="A demo? Should I be leaving?", emo="anxious"),
    ],
    treat=[dict(id="rest", label="Rest and vitamins, as the app says", o="mistreatment", why="A likely mini-stroke with an irregular pulse needs a same-day assessment, not rest.")],
    refer=[dict(id="stroke", label="Same-day stroke assessment (emergency department)", o="", why="")],
    outcomes=[
        dict(stamp="refer:stroke", need=["exam:exam", "link:c_gone", "rating:good"], o="correct", why="The warning signs recognised, the irregular pulse found, and a same-day stroke assessment."),
        dict(stamp="refer:stroke", need=[], o="correct", why="Sent for a same-day stroke assessment: right. Explaining why helps her act fast next time."),
        dict(stamp="reassure", need=[], o="mistreatment", why="‘It passed’ is not ‘it's nothing’. She goes home at risk of a stroke."),
    ],
    bookItems=[dict(page="redflags", item="fast")],
    check="Weakness, a drooping face or speech trouble, even if it passes: call 112. An app can't rule out a stroke.",
    hold=["", "calm"],
)

CUTSCENES = [
    dict(id="sofia5", kind="phone", where="Sofia's phone · 11:58 p.m.", thought="Wait. I've seen this sentence before.", music="none", posts=[
        dict(acc="@glowwithgiulia", meta="Tue 18:58", text="My skin has never felt so alive ✨ #SOLÉAGlow", tone="#f6c1a8"),
        dict(acc="@cleanwithchiara", meta="Tue 19:01", text="My skin has never felt so alive ✨ #SOLÉAGlow", tone="#f3d7e6"),
        dict(acc="@mia.morning", meta="Tue 19:04", text="My skin has never felt so alive ✨ #SOLÉAGlow", tone="#c9d8f2"),
    ]),
    dict(id="alex5", kind="browser", where="Alex's desk · 2 a.m.", note="Two boxes under the desk lamp. A zoomed-in label on the screen.", music="alex", bits=["Zoom 800%: ‘Via dell'Industria 14, Lugano’", "Zoom 800%: ‘Via dell'Industria 14, Lugano’", "Search: ‘Via dell'Industria 14 Lugano’ → VG Holding SA", "Post drafted: ‘They sell both sides.’"]),
]

def town():
    E = []
    def add(id, phase, lines=None, **k):
        d = dict(id=id, phase=phase)
        if lines: d["lines"] = [L(*x) for x in lines]
        if "alt" in k: k["alt"] = [dict(need=n, lines=[L(*x) for x in ls]) for n, ls in k["alt"]]
        d.update(k); E.append(d)
    add("photo", "morning", [("Elena", "Two days to Sunday, Livia.")])
    add("board", "morning", [("Elena", "VG, everywhere. The tea, the gummies, the lab, the app.")], alt=[("clue:vg_link", [("Board", "Red string: one holding in Lugano behind the tea, the gummies, the kits and the lab.")])])
    add("laptop", "morning", [("Elena", "Later. Patients first.")])
    add("fibo", "morning", [("Elena", "Fibo has moved into my jumper drawer. Smart cat.")], sfx="purr")
    add("books", "morning", [("Elena", "Today's journals: interactions. St John's wort, ginkgo, turmeric… and blood thinners.")])
    add("kitchen", "morning", [("Elena", "Coffee. Hands around the cup.")], alt=[("flag:cold", [("Elena", "Coffee, and my breath in the kitchen. Three cold nights, Fibo.")])])
    add("bed", "morning", [("Elena", "Up. Friday.")])
    add("bruna", "morning", [("Signora Bruna", "Did you read it? Someone paid for the whole care home: new heating, new beds. No name. Like a saint!")], once=True)
    add("kiosk", "any", action="newspaper")
    add("window", "any", [("Window", "SOLÉA Mood+ · ‘Natural calm for seniors’"), ("Elena", "St John's wort for people on five medicines. In big pink letters.")], spot="mood", spotMsg="an interacting herb sold to the most medicated customers", once=True)
    add("billboard", "any", [("Billboard", "Veridane welcomes its CEO to Valdrana · Saturday · Panacea pilot celebration")], spot="ceo", spotMsg="the Veridane CEO is coming to Valdrana", once=True)
    add("fountain", "any", [("Elena", "Snow on the fountain's rim. The first of the year.")], once=True)
    add("door:care", "morning", [("Sign", "Care home · ‘Thank you to our anonymous benefactor’ · Visiting hours from 16:00.")])
    add("pharm", "morning", [("Pharmacist", "Read the back of these boxes, Dottoressa. Different brands, one address. I never noticed.")], once=True)
    add("pharm", "evening", [("Pharmacist", "I've moved Mood+ behind the counter. People have to ask now. And I ask them back.")])
    add("solea", "any", [("Label", "SOLÉA Wellness Srl · Via dell'Industria 14, Lugano"), ("Elena", "The same street as Terra Vera. Alex was right.")], clue="factory_solea", clueMsg="Clue · SOLÉA's factory address", once=True)
    add("leaflets", "any", [("Leaflet", "Herbal remedies can interact with your medicines. Ask us."), ("Elena", "Two sentences that would have saved Bruno ten days.")], once=True)
    add("poster", "any", [("Poster", "PANACEA · Celebrate with us on Saturday!")])
    add("drawer", "any", [("Elena", "Benassi's note: ‘Who profits?’ Everyone with a VG on the label.")])
    add("chair", "morning", action="chair")
    add("chair", "evening", [("Elena", "The shift is over.")])
    add("nonna", "evening", [("Nonna", "Look at my arms, cara. I'm bruising like a peach lately."), ("Elena", "Since when, Nonna?"), ("Nonna", "A week? The tablet says it's age. And it sent me something for my memory.")], evening="nonna", effect="mood")
    add("nightstand", "any", [("Elena", "The jar, opened now: ‘Memory+ · Ginkgo & Turmeric · recommended by Panacea Care’."), ("Elena", "Ginkgo and turmeric, with her warfarin. That's why she bruises."), ("Elena", "No more of these, Nonna. I'm taking the jar."), ("Elena", "A note for the night nurse: no Panacea supplements, and an INR check on Monday. Monday. I hope that's soon enough.")], clue="ginkgo", clueMsg="Clue · Nonna's ‘Memory+’: ginkgo with warfarin", once=True)
    add("laptop", "evening", action="laptop", evening="laptop")
    add("board", "evening", action="board")
    add("fibo", "evening", [("Elena", "Come here, Fibo."), ("Fibo", "(Purrs, and presses his cold nose into your palm.)")], evening="fibo", effect="rested", sfx="purr")
    add("kitchen", "evening", [("Elena", "Risotto, slowly, the way the recipe card says.")], evening="kitchen", effect="rested")
    add("books", "evening", [("Elena", "Saturday's journals: medical devices, smartwatches, and what they can't tell you.")], evening="books", effect="journals")
    add("photo", "evening", [("Elena", "My phone buzzes. Unknown number. Letters that look like nonsense."), ("Elena", "No. Not nonsense. The knight's move. Our code, Livia's and mine, from the chessboard on Nonna's kitchen table."), ("Message", "‘Don't sign anything tomorrow. Look after Nonna. — L’")], clue="knight", clueMsg="Clue · A message in the sisters' childhood code", once=True)
    add("photo", "evening", [("Elena", "L. It can't be. It can't.")])
    add("bed", "evening", action="bed")
    # Bar Centrale
    add("nadia", "morning", [("Nadia", "A woman paid for everyone's coffee this morning. Grey coat, sunglasses, in the snow."), ("Nadia", "She asked about the care home. And about you, Dottoressa. Whether you were… kind.")], clue="stranger", clueMsg="Clue · A woman in a grey coat asking about you")
    add("nadia", "evening", [("Nadia", "Snow on a Friday. Signor Aldo has decided it's a holiday.")])
    add("bartv", "any", [("TV", "TG Lombardia: ‘Mystery benefactor funds the Valdrana care home.’")])
    add("barpaper", "any", action="newspaper")
    add("bacheca", "any", [("Notice", "‘Thank you to our anonymous benefactor!’ signed by the care-home residents."), ("Elena", "Nonna's handwriting, third from the top.")])
    add("regular", "any", [("Signor Aldo", "Natural means no side effects. St John's wort, for everything. My wife takes it with her heart pills."), ("Elena", "Then send your wife to me, Signor Aldo. St John's wort can make heart pills work less well.")], spot="stjohn_bar", spotMsg="‘natural means no side effects’", once=True)
    return E

def day5():
    return dict(
        day=5, name="Day 5", weekday="Friday", title="Same address", open=510, close=690, startSavings=150, eveningActions=2, testCap=4,
        intro="Friday, 8:20. The first snow, settling on the square.",
        introLine="Labels tell more than their makers want. Today, your patients bring you the clues.",
        startScene="flat", rule="Read the label: who makes it, what's in it, how much, and the ‘other medicines’ line.", newPage="ingredients",
        queue=["paola5", "sofia5", "silvia5", "alex5", "ornella5"], waiting=["paola", "sofia", "silvia", "alex", "ornella"],
        cases=[PAOLA5, SOFIA5, SILVIA, ALEX5, ORNELLA],
        paper=dict(mast="La Voce di Valdrana", date="Friday · late November", head="Mystery benefactor funds Valdrana care home", body="New heating, new beds and two extra nurses: an anonymous donor has paid for a full renovation of the town's care home. ‘They asked only that we look after our residents,’ says the director.", side="Also inside: Veridane CEO to visit for Panacea celebration · Weather: snow"),
        town=town(),
        board=[
            dict(need=["factory_solea", "vgholding"], lines=[L("Elena", "SOLÉA, Terra Vera, the lab, the app: one address, one owner. VG Holding is Veridane."), L("Board", "Red string: the ‘pharma’ brand and the ‘anti-pharma’ brand are the same company. They sell both sides of the fight.")], result="Clue connected on the board.", clue="one_company"),
            dict(need=["stranger", "knight"], lines=[L("Elena", "A woman in a grey coat asks Nadia whether I'm kind. The same night, a message in our childhood code, signed ‘L’."), L("Board", "Red string: someone who knows the knight's-move code is here, in Valdrana.")], result="Clue connected on the board.", clue="in_town"),
            dict(need=["factory_solea"], lines=[L("Elena", "Via dell'Industria 14. I need to know who owns that address.")]),
            dict(need=[], lines=[L("Elena", "Nothing new to connect tonight.")]),
        ],
        laptop=dict(title="Search: Via dell'Industria 14, Lugano", date="Company register · Switzerland", head="Registered office: VG Holding SA (Veridane Group)", body="Brands at this address: SOLÉA Wellness, Terra Vera Naturals, VG Diagnostics, Panacea Health, Bright Lane Media. Chief executive: L. Arden.", forumCase="alex5", forumWon="Alex M. posted: ‘Terra Vera and SOLÉA: same factory. They sell both sides. Still checking my own numbers, case by case.’", forumWalked="Alex M. posted: ‘Same factory. Doctors, pharma, naturals: all liars. Trust nobody.’", forumNeutral="Alex M. posted: ‘Look at the back of your supplement box.’", clue="arden", clueMsg="Clue · Veridane's chief executive: L. Arden"),
        nonna=[],
        bills=[dict(label="Rent", amount=16), dict(label="Groceries", amount=8), dict(label="Heating and electricity", amount=5), dict(label="Student loan", amount=10), dict(label="Nonna's care-home top-up", amount=14), dict(label="Phone and internet", amount=1), dict(label="Fibo's food", amount=1)],
        cutscenes=CUTSCENES,
        events=[],
        tipsOn=["G11", "G12", "G13", "G15", "G18", "G20", "G21", "D3a", "D5a"],
        tomorrow=dict(mast="La Voce di Valdrana · Saturday", head="Veridane CEO to visit for the pilot celebration", body="Coming next, Day 6: an audit, an offer of €5,000, and a livestream where someone taps a rhythm only Elena knows."),
        teaser="Day 6 · Saturday · The offer (coming next)",
    )
