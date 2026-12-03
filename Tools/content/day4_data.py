# Day 4, Thursday: "Interference" - home test kits and supplements that mislead, Marco's warning, the boiler
from common_data import L

def C(approach, r, **k):
    d = dict(approach=approach, r=r); d.update(k); return d

BRUNO4 = dict(
    id="bruno4", who="bruno", name="Bruno Galli", age=72, job="Retired baker", persona="", trust=60,
    skill="Trusting a reading: how it was measured",
    trustIf=[dict(need="prev:bruno1:correct", value=72)],
    enter="Bruno Galli, 72, sits down with a shiny wrist gadget still strapped on.",
    complaint="Dottoressa, {{c_wrist|my new wrist monitor said 170, so I took double tablets}}. Now I'm spinning again. {{c_free|It came free with the app, it must be good}}.", complaintEmo="anxious",
    complaintIf=[dict(need="prev:bruno1:correct", text="I take them every eight hours, like your card says. But {{c_wrist|my new wrist monitor said 170, so I took double}}. Now I'm spinning again. {{c_free|It came free with the app, it must be good}}.")],
    tips=[dict(on="start", id="D4a")],
    chips=[
        dict(id="how", q="Show me how you measure.", a="Like this, in my armchair, arm on my belly. Then it beeps.", items=["wrist"], emo="calm"),
        dict(id="when", q="When did you take the double dose?", a="Two at seven, two at three. Yesterday and today.", items=["box"], emo="anxious"),
        dict(id="who", q="Where did the monitor come from?", a="Silvia set up Panacea for me. A parcel came the next day: ‘Panacea Pulse’, free.", emo="calm"),
    ],
    items=[
        dict(id="wrist", t="‘Panacea Pulse’ wrist monitor", b="Last reading: 170/96\nInstructions: ‘Hold the wrist at heart level’\nNot on any validated-device list"),
        dict(id="box", t="His tablet box", b="One tablet every 8 hours\nTaken: two at 7:00, two at 15:00, yesterday and today"),
        dict(id="bp", t="Blood pressure, [[measure|measured properly]]", b="Upper arm, seated: 128/76\nStanding: 106/64 · he sways"),
        dict(id="card", t="Measuring at home", b="1 · Upper-arm cuff, arm on the table at heart height\n2 · Sit 5 minutes, two readings\n3 · A high reading? Don't change your tablets: phone the clinic"),
    ],
    exams=[dict(id="vitals", name="Vitals, measured properly", min=3, item="bp", line="Elena uses the upper-arm cuff, seated, then standing.")],
    links=[
        dict(claim="c_wrist", items=["bp", "wrist"], req=True, el="Measured properly on your upper arm, you're 128. The wrist was below your heart, so it read high, and the double dose is making you dizzy.", re="So the gadget lied, and I believed it. Madonna.", emo="anxious"),
        dict(claim="c_free", items=["wrist"], req=False, el="Free doesn't mean checked. This model isn't on any validated list.", re="Free. Of course. Nothing's free.", emo="annoyed"),
    ],
    deductions=[dict(think="A number is only as good as the way it was measured.", why="A wrist cuff held below the heart reads high. His real pressure is normal, and the extra tablets make him dizzy when he stands.", hl=["c_wrist", "wrist"])],
    counsel=[
        C("teachback", "best", el="Tell me what you'll do if a reading looks high.", re="Sit properly, arm on the table, measure again. And phone you before touching my tablets.", emo="relieved"),
        C("visual", "good", item="card", re="Another card for the fridge. The fridge is getting full.", emo="relieved"),
        C("summary", "good", el="Back to one tablet every eight hours. If a reading looks high, phone us before you change anything.", re="One every eight. And phone first.", emo="calm"),
        C("demo", "good", el="Let's measure together, the right way.", re="Arm on the table, like this? 129. See, normal!", emo="relieved"),
        C("orders", "neutral", el="Throw that gadget away.", re="Silvia will be upset…", emo="calm"),
        C("evidence", "neutral", re="Numbers, numbers. I just want to stop spinning.", emo="annoyed"),
        C("options", "neutral", re="Options? I want one answer.", emo="annoyed"),
    ],
    treat=[dict(id="newpill", label="Add a stronger tablet for the high readings", o="mistreatment", why="His real pressure is normal. More tablets would drop it further.")],
    refer=[dict(id="er", label="Send him to hospital", o="acceptable", why="Safe, but not needed: stopping the double dose fixes it.")],
    outcomes=[
        dict(stamp="reassure", need=["exam:vitals", "link:c_wrist", "rating:good"], o="correct", why="Measured properly, the faulty reading explained, and back to the right dose."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Safe advice, but ", missing=[dict(need="exam:vitals", text="his pressure was never measured properly."), dict(need="link:c_wrist", text="he still trusts the wrist reading."), dict(need="rating:good", text="he may double up again.")]),
    ],
    check="A home reading is only as good as how it was taken. Never change your tablets because of one number.",
    hold=["pillbox", "anxious"],
)

SOFIA4 = dict(
    id="sofia4", who="sofia", name="Sofia Romano", age=27, job="Marketing specialist", persona="sofia", trust=55,
    skill="Evaluating reliability: a home test kit", domain=dict(k="Evaluating reliability", **{"from": 8}),
    cut="sofia4",
    trustIf=[dict(need="prev:sofia3:literacy", value=72), dict(need="prev:sofia3:walked", value=35)],
    enter="Sofia Romano sits down with a small cardboard test kit and a pink tub of gummies.",
    complaint="I did a home thyroid test. {{c_thyroid|It says my thyroid is overactive}}! {{c_iodine|The app says iodine drops will balance it}}. Should I start today?", complaintEmo="anxious",
    startItems=["kit"],
    chips=[
        dict(id="supps", q="Are you taking any supplements?", a="Just the Glow gummies, for my hair. Everyone takes them.", items=["gummies"], emo="calm"),
        dict(id="symptoms", q="Any racing heart, shaking, weight loss?", a="No… I actually feel fine. I'm sleeping better since I put the phone away.", emo="calm"),
        dict(id="drops", q="Where did the iodine idea come from?", a="Panacea, right after I typed in the result. {{c_ad|It's not an ad, it's a recommendation}}.", items=["drops"], emo="curious"),
    ],
    items=[
        dict(id="kit", t="Home thyroid test kit", b="TSH 0.2 (low) · free T4 high · ‘Possible overactive thyroid’\n[[smallprint|Small print]]: ‘[[biotin|Biotin]] supplements can cause falsely abnormal results. Stop biotin 2 days before testing.’"),
        dict(id="gummies", t="SOLÉA Glow gummies (label)", b="Biotin 10,000 µg per gummy\n(daily need: about 40 µg)\n‘For radiant hair and skin’"),
        dict(id="drops", t="Panacea: recommended for you", b="‘Iodine Balance drops’ · partner offer\nAdded under your test result"),
        dict(id="vitals", t="Vitals", b="Pulse 72, regular · no tremor · weight stable"),
        dict(id="card", t="Visual card: retest the right way", b="1 · Pause the Glow gummies for 3 days\n2 · Then a proper thyroid blood test\n3 · No iodine drops: they can harm a thyroid"),
    ],
    exams=[dict(id="vitals", name="Vitals", min=3, item="vitals", line="Elena checks her pulse, her hands and her weight.")],
    tests=[dict(id="thyroid", name="Thyroid blood test, after 3 days without biotin", min=2, ok=True, line="A thyroid test is booked for Monday, after three days without the gummies.")],
    links=[
        dict(claim="c_thyroid", items=["kit", "gummies"], req=True, el="The kit's own small print: biotin makes the result look abnormal. Your gummies have 10,000 µg, about 250 times what you need.", re="The gummies broke the test? The gummies for my HAIR?", emo="anxious"),
        dict(claim="c_iodine", items=["drops"], req=False, el="Iodine for a thyroid that may be fine could make it sick. And it's a partner offer, under your result.", re="It sold me a cure for a problem its partner's gummies made up. Wow.", emo="annoyed"),
        dict(claim="c_ad", items=["drops"], req=False, el="‘Partner offer’ means someone paid to be there.", re="Sponsored. I'm starting to see it everywhere.", emo="curious"),
    ],
    deductions=[dict(think="What else is in her body that could fool a test?", why="High-dose biotin interferes with many lab tests, including thyroid ones. The kit warns about it in the small print.", hl=["c_thyroid", "kit"])],
    counsel=[
        C("visual", "best", item="card", re="Pause, retest, no drops. Screenshot. I'm telling my followers about biotin.", emo="relieved"),
        C("teachback", "good", el="Tell me in your words why the test was wrong.", re="The biotin in my gummies confused it. So: stop them, then a real test. Did I pass?", emo="relieved"),
        C("summary", "good", el="Your gummies can fool the test. Pause them three days, then we test properly. No iodine.", re="Pause, retest, no iodine. OK.", emo="calm"),
        C("evidence", "neutral", re="(She actually reads the small print.) ‘Falsely abnormal’. Huh.", emo="curious"),
        C("orders", "neutral", el="Don't take the drops.", re="OK, but why did the test say that?", emo="curious", sticky=True),
        C("options", "neutral", re="Too many options. Just tell me.", emo="anxious"),
        C("demo", "neutral", re="A demo? Of a test I already did?", emo="defensive"),
    ],
    treat=[dict(id="iodine", label="Start the iodine drops", o="mistreatment", why="Iodine for a test fooled by biotin can harm a healthy thyroid.")],
    refer=[dict(id="endo", label="Refer her to a thyroid specialist", o="acceptable", why="Too early: first a test without biotin.")],
    outcomes=[
        dict(stamp="order", need=["test:thyroid", "link:c_thyroid", "rating:good"], o="correct", why="The biotin found, the gummies paused, and a proper test booked. No iodine for a fake result."),
        dict(stamp="order", need=["test:thyroid"], o="acceptable", prefix="The right test, but ", missing=[dict(need="link:c_thyroid", text="she never learned why the kit was wrong."), dict(need="rating:good", text="the explanation didn't land.")]),
        dict(stamp="reassure", need=["link:c_thyroid"], o="acceptable", why="The cause is clear, but a proper test should confirm her thyroid is fine."),
        dict(stamp="reassure", need=[], o="acceptable", why="She leaves reassured, still taking the gummies that fool her tests."),
    ],
    check="Supplements can change lab results. Tell whoever tests you everything you take, even gummies.",
    hold=["", "anxious"],
)

IRENE = dict(
    id="irene4", who="irene", name="Irene Lombardi", age=33, job="Primary-school teacher", persona="", trust=50,
    skill="Judging a test that sounds scientific",
    enter="Irene Lombardi, 33, sits down holding a glossy lab report in a plastic sleeve.",
    complaint="{{c_igg|The test shows I'm intolerant to 23 foods}}. Wheat, milk, eggs, tomatoes… I've cut them all. {{c_lab|It's a real lab test, from Switzerland}}. But I'm so tired.", complaintEmo="anxious",
    startItems=["report"],
    chips=[
        dict(id="symptoms", q="What symptoms made you test?", a="Bloating, sometimes. Before exams at school, mostly.", emo="calm"),
        dict(id="eat", q="What do you eat now?", a="Rice, chicken, courgettes. Every day. For six weeks.", items=["diary"], emo="anxious"),
        dict(id="cost", q="Who did the test?", a="I ordered it online. €149. It came with a Panacea discount.", emo="calm"),
    ],
    items=[
        dict(id="report", t="Food intolerance report (€149)", b="[[igg|IgG]] panel · 23 foods ‘reactive’\nLab: VG Diagnostics SA, Lugano\n‘Remove reactive foods for 12 weeks’"),
        dict(id="guide", t="What allergy societies say", b="IgG to a food shows that you have eaten it, not that it harms you.\nIgG tests should not be used to diagnose intolerance.\n(European and American allergy academies)"),
        dict(id="diary", t="Her six weeks", b="Rice, chicken, courgettes, daily\nWeight: down 4 kg · tired, cold, short of patience"),
        dict(id="weight", t="Weight and vitals", b="Weight 52 kg (was 56) · [[bp|blood pressure]] 104/66"),
        dict(id="card", t="A safer way back", b="1 · IgG shows what you've eaten, not what harms you\n2 · Bring foods back one at a time, with a dietitian\n3 · Note real reactions in a diary, not test numbers"),
    ],
    exams=[dict(id="weight", name="Weight and vitals", min=3, item="weight", line="Elena weighs her and checks her blood pressure.")],
    tests=[dict(id="allergy", name="Allergy blood panel ‘to compare’", min=2, ok=False, line="A broad allergy panel is ordered.")],
    links=[
        dict(claim="c_igg", items=["guide", "report"], req=True, el="IgG goes up for foods you eat often. It shows exposure, not intolerance. Allergy societies say not to use it to diagnose.", re="So the 23 foods are just… the foods I eat most?", emo="anxious"),
        dict(claim="c_lab", items=["report"], req=False, el="A real lab, yes: VG Diagnostics. Same group as the app that gave you the discount.", re="VG… again? I see that logo everywhere this week.", emo="curious"),
    ],
    deductions=[dict(think="A real lab can still run the wrong test.", why="IgG to foods rises with exposure. Cutting 23 foods on its basis has cost her 4 kg and her energy.", hl=["c_igg", "report"])],
    counsel=[
        C("summary", "best", el="That test can't diagnose intolerance. Let's bring your foods back safely, one at a time, with a dietitian.", re="One at a time. With help. I can do that.", emo="relieved"),
        C("teachback", "good", el="Tell me what the IgG number really means.", re="That I ate those foods. Not that they hurt me.", emo="calm"),
        C("visual", "good", item="card", re="I'll put it in my lunch box.", emo="relieved"),
        C("evidence", "good", re="(She reads the allergy societies' line twice.) ‘Should not be used.’ OK.", emo="curious"),
        C("options", "neutral", re="Options? I'm too tired to choose.", emo="anxious"),
        C("orders", "poor", el="Eat normally again.", re="Just like that? After six weeks?", emo="anxious"),
        C("demo", "neutral", re="A demo of… eating?", emo="anxious"),
    ],
    treat=[dict(id="avoid", label="Keep avoiding the 23 foods", o="mistreatment", why="She is losing weight and energy on a diet built on a test that can't diagnose intolerance.")],
    refer=[dict(id="diet", label="Refer her to a dietitian to bring foods back safely", o="", why="")],
    outcomes=[
        dict(stamp="refer:diet", need=["link:c_igg", "rating:good"], o="correct", why="The IgG test explained, and a safe way back to a full diet."),
        dict(stamp="refer:diet", need=[], o="acceptable", prefix="A good referral, but ", missing=[dict(need="link:c_igg", text="she still believes the 23 foods harm her."), dict(need="rating:good", text="the explanation didn't land.")]),
        dict(stamp="reassure", need=["link:c_igg"], o="acceptable", why="She understands, but six weeks of restriction need a planned way back."),
        dict(stamp="order", need=[], o="acceptable", why="Another panel adds numbers, not answers."),
    ],
    check="A test from a real lab can still be the wrong test. Ask what it can and cannot show.",
    hold=["paper", "anxious"],
)

ALEX4 = dict(
    id="alex4", who="alex", name="Alex Moretti", age=38, job="Freelance graphic designer", persona="alex", trust=45,
    skill="Confirmation bias: only reading what agrees", domain=dict(k="Determining relevance", **{"from": 7}),
    cut="alex4",
    trustIf=[dict(need="prev:alex2:literacy", value=60), dict(need="prev:alex2:walked", value=25)],
    enter="Alex Moretti sits down with a bandaged hand and a small jar of grey salve.",
    complaint="Rusty nail in the garden, two days ago. I'm treating it with this: {{c_silver|colloidal silver kills every germ, it's natural}}. And before you ask: {{c_vax|tetanus shots do more harm than good, I've read the data}}.", complaintEmo="defensive",
    chips=[
        dict(id="wound", q="Can I see the wound?", a="Fine. It's deep, but it's clean. I washed it.", emo="defensive"),
        dict(id="last", q="When was your last tetanus jab?", a="School? No idea. Twenty-five years?", emo="calm"),
        dict(id="read", q="What did you read about tetanus shots?", a="Three articles. All the same conclusion. I searched it properly.", items=["search"], emo="defensive"),
        dict(id="bp", q="How's your blood pressure since the tea?", a="Down. Measured properly, every morning. Don't make a thing of it.", emo="calm", showIf="prev:alex2:correct"),
    ],
    items=[
        dict(id="woundx", t="The wound", b="Deep puncture, left palm · soil in the track · two days old\nLast tetanus jab: about 25 years ago"),
        dict(id="search", t="His search history", b="‘tetanus vaccine dangers’ · ‘tetanus shot side effects proof’ · ‘silver heals wounds naturally’\nEvery search asked for a yes"),
        dict(id="salve", t="Terra Vera ‘Argento’ salve", b="Colloidal silver · ‘supports skin’\n[[smallprint|Small print]]: ‘Not intended to treat or prevent infection.’"),
        dict(id="numbers", t="[[tetanus|Tetanus]] in numbers", b="Italy has the most tetanus cases in the EU: about 30 a year, mostly unvaccinated adults\nAbout 1 in 4 to 1 in 10 of them die, even in intensive care\nThe booster: a sore arm is common; serious reactions are about 1 in a million doses"),
    ],
    exams=[dict(id="wound", name="Examine the wound", min=3, item="woundx", line="Elena unwraps the bandage and looks into the puncture.")],
    specials=[dict(id="conspiracy", name="Tell him he's being paranoid", min=1, walk=True, el="Honestly, Alex, that's paranoid.", pt="And we're done.", trust=-40)],
    links=[
        dict(claim="c_vax", items=["numbers", "search"], req=True, el="Look at what you typed: ‘dangers’, ‘proof’. Every search asked for a yes. Here are the numbers both ways: tetanus kills about 1 in 4 to 1 in 10; the booster hurts your arm.", re="…I searched for an answer I'd already picked. That's… a fair hit.", emo="curious"),
        dict(claim="c_silver", items=["salve"], req=False, el="Even the jar says: not intended to treat infection.", re="Terra Vera again. The tea people. Of course.", emo="annoyed"),
    ],
    deductions=[dict(think="He searched properly. But what did he search for?", why="Typing ‘dangers’ and ‘proof’ finds only agreement: confirmation bias. The real risk of tetanus after a deep, dirty wound far outweighs the booster's.", hl=["c_vax", "search"])],
    counsel=[
        C("evidence", "best", item="numbers", re="Thirty cases a year, one in four to ten dead. Versus a sore arm. Fine. Jab me.", re2="And clean it properly. My way failed the numbers.", emo="curious", needs="woundx", needsMsg="Examine the wound first."),
        C("options", "good", re="Booster and cleaning, or gamble on a jar. Put like that…", emo="calm", needs="woundx", needsMsg="Examine the wound first."),
        C("teachback", "good", el="Tell me how you'd search next time.", re="Search for both sides. ‘Tetanus booster risks AND benefits’. Happy?", emo="calm"),
        C("summary", "neutral", re="That's it? Fine.", emo="defensive"),
        C("visual", "neutral", re="A picture of a needle. Great.", emo="defensive"),
        C("orders", "bad", el="You need the shot. Doctor's orders.", re="And there it is again.", emo="annoyed", walkIfLow=True),
        C("demo", "neutral", re="I know how a bandage works.", emo="annoyed"),
    ],
    treat=[
        dict(id="booster", label="Clean the wound, tetanus booster, with his agreement", o="", why=""),
        dict(id="silver", label="Keep the silver salve, watch and wait", o="mistreatment", why="A deep, soil-dirty wound 25 years after his last jab needs a booster and proper cleaning."),
    ],
    refer=[dict(id="er", label="Send him to the emergency department", o="acceptable", why="Safe, but the clinic can clean it and give the booster today.")],
    outcomes=[
        dict(stamp="treat:booster", need=["exam:wound", "link:c_vax", "rating:good"], o="correct", why="The wound examined, his search habit shown to him, and the booster by his own choice."),
        dict(stamp="treat:booster", need=[], o="acceptable", prefix="Booster given, but ", missing=[dict(need="exam:wound", text="the wound was never examined."), dict(need="link:c_vax", text="he never saw his one-sided searching."), dict(need="rating:good", text="he agreed without being convinced.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="A dirty puncture wound without a booster is a real tetanus risk."),
    ],
    literacyNeed=["link:c_vax"],
    check="Search for both sides: ‘risks AND benefits’. If every result agrees with you, check what you typed.",
    hold=["", "defensive"],
)

SERGIO4 = dict(
    # An everyday visit: no health claim to untangle, just a small burn done right.
    id="sergio4", who="sergio", name="Sergio Bianchi", age=47, job="Electrician", persona="", trust=50,
    skill="Everyday visit: a small burn",
    trustIf=[dict(need="prev:sergio2:correct", value=62)],
    enter="Sergio Bianchi, 47, sits down holding his left hand a little away from his body.",
    complaint="Soldering iron, last night. My own fault. It's just a little burn, but there's a big blister now, so {{c_pop|I was going to pop it tonight, to let it breathe}}.", complaintEmo="calm",
    complaintIf=[dict(need="prev:sergio2:correct", text="Still on the statin, by the way, before you ask. No, it's the hand: soldering iron, last night. There's a big blister now, so {{c_pop|I was going to pop it tonight, to let it breathe}}.")],
    chips=[
        dict(id="first", q="What did you do straight after?", a="Cold tap, twenty minutes. My father taught me that on my first job.", emo="calm", trust=4),
        dict(id="tetanus", q="When was your last tetanus shot?", a="After a fall off a ladder. A few years ago? It's in your file.", items=["record"], emo="calm"),
        dict(id="meds", q="Any medicines or allergies?", a="Only my statin. No allergies.", emo="calm", showIf="prev:sergio2:correct"),
        dict(id="meds2", q="Any medicines or allergies?", a="Nothing. No allergies.", emo="calm", showIf="!prev:sergio2:correct"),
        dict(id="pain", q="How is the pain?", a="Stings when I bump it. Two out of ten.", emo="calm"),
    ],
    items=[
        dict(id="burn", t="The burn (examined)", b="Back of the left hand · blister about 2 cm, intact, clear fluid\nPink skin around it, no spreading redness, no pus, not over a joint\nA small, superficial burn"),
        dict(id="record", t="Patient file: vaccinations", b="Tetanus booster: March 2021\nNext booster due: 2031"),
        dict(id="card", t="Visual card: looking after the burn", b="1 · Leave the blister alone: it is the skin's own dressing\n2 · Non-stick dressing, change it every 2 to 3 days\n3 · Come back if redness spreads, it smells or oozes, or you get a fever"),
    ],
    exams=[dict(id="look", name="Look at the burn", min=3, item="burn", line="Elena looks at the burn under the lamp.")],
    tests=[dict(id="swab", name="Wound swab", min=2, ok=False, line="A wound swab is sent to the lab.")],
    links=[dict(claim="c_pop", items=["burn"], req=False, el="The blister is the skin's own dressing. Intact, it keeps germs out while new skin grows underneath.", re="So I leave the bubble. My father would have popped it with a needle.", emo="curious")],
    deductions=[dict(think="Small, clean, cooled straight away. What could still go wrong?", why="A small superficial burn heals on its own in about two weeks. The main risk is infection, and an intact blister protects against it. His tetanus is up to date.", hl=["c_pop", "burn"])],
    counsel=[
        C("visual", "best", item="card", re="Three lines. That I can follow.", emo="relieved"),
        C("demo", "good", el="Let me show you how to change the dressing: clean hands, lift, look, new pad.", re="Easier than a fuse box.", emo="relieved"),
        C("summary", "good", el="Leave the blister alone, cover it, painkillers if you need them, and come back if it gets red or smelly.", re="Leave it, cover it. Got it.", emo="calm"),
        C("teachback", "good", el="Tell me how you'll look after it this week.", re="Don't pop it, new dressing every couple of days, back here if it goes red.", emo="calm"),
        C("options", "neutral", re="Options? It's a blister.", emo="calm"),
        C("evidence", "neutral", re="I believe you. No need for studies about my hand.", emo="calm"),
        C("orders", "poor", el="Don't touch it. Next.", re="Everyone tells me what to do.", emo="annoyed"),
    ],
    treat=[
        dict(id="dress", label="Leave the blister intact, non-stick dressing, painkillers if needed", o="", why=""),
        dict(id="antibiotic", label="Antibiotic tablets, to be safe", o="mistreatment", why="No infection, no reason: antibiotics only for a confirmed bacterial infection."),
        dict(id="pop", label="Pop the blister and leave the burn open to the air", o="acceptable", why="It heals either way, but an open burn hurts more and catches germs more easily."),
    ],
    refer=[dict(id="burns", label="Refer him to the burns unit", o="acceptable", why="Not needed for a small superficial burn on the back of the hand.")],
    outcomes=[
        dict(stamp="treat:dress", need=["exam:look", "rating:good"], o="correct", why="The burn looked at, the blister kept, the dressing explained, and his tetanus checked in the file."),
        dict(stamp="treat:dress", need=[], o="acceptable", prefix="The right care, but ", missing=[dict(need="exam:look", text="you never actually looked at the burn."), dict(need="rating:good", text="he may still pop it tonight.")]),
        dict(stamp="reassure", need=[], o="acceptable", why="He goes home without a dressing or a plan for the blister."),
    ],
    check="Small burn: cool water for 20 minutes, leave the blister alone, cover it, and come back if it spreads, smells or oozes.",
    hold=["", "calm"],
)

MARCO4 = dict(
    id="marco4", after="alex4", actor="marco", title="A friendly warning", clue="pressure", clueMsg="Clue · Veridane is watching your numbers",
    lines=[
        L("Marco Sala", "Dottoressa. No lunch today, I'm afraid. I'll be quick."),
        L("Marco Sala", "Head office noticed your numbers. Valdrana has the lowest Panacea sign-ups in the pilot, and SOLÉA sales dropped this week. Right after you arrived."),
        L("Marco Sala", "You're on a trial contract. The region reviews it on Sunday. Veridane sits on that board. I'm just saying… people talk."),
    ],
    choices=[
        dict(id="firm", label="Hold your ground", effect="marcoFirm", flash="You held your ground. Marco's smile slips.", lines=[L("Elena", "My patients' numbers are going up, Marco. Their real ones."), L("Marco Sala", "Noted. Saturday, then. Someone important wants to meet you.")]),
        dict(id="soft", label="Promise to ‘think about it’", effect="marcoSoft", flash="You bought time. Marco looks pleased.", lines=[L("Elena", "I'll think about it."), L("Marco Sala", "That's all I ask. Saturday, then. Someone important wants to meet you.")]),
    ],
)

BOILER = dict(
    id="boiler", after="sergio4", actor="", title="Your landlord calls",
    lines=[
        L("Signor Testa (landlord)", "Dottoressa, the boiler in your flat has died. Completely. I'm sorry."),
        L("Signor Testa (landlord)", "The repairman can come tonight for €45. Otherwise, Monday. Three cold nights, with the snow coming."),
    ],
    choices=[
        dict(id="pay", label="Pay €45 for tonight", effect="boilerFixed", money=-45, flash="Paid. Warm radiators tonight.", lines=[L("Elena", "Tonight, please. Fibo would never forgive me.")]),
        dict(id="wait", label="Wait until Monday (cold flat: −1 Focus on Friday)", effect="cold", flash="Three cold nights ahead. Blankets out.", lines=[L("Elena", "Monday is fine. I'll find more blankets.")]),
    ],
)

CUTSCENES = [
    dict(id="sofia4", kind="phone", where="Sofia's phone · 9:40 p.m.", thought="Overactive?! I knew something was off.", music="none", posts=[
        dict(acc="ThyroCheck Home Kit", meta="Your result", text="TSH LOW · ‘Possible overactive thyroid’", tone="#c9d8f2"),
        dict(acc="Panacea", meta="Recommended for you", text="Iodine Balance drops · partner offer · ‘Rebalance naturally’", tone="#f3d7e6"),
        dict(acc="@glowwithgiulia", meta="Reel · 1.1M views", text="My hair since SOLÉA Glow gummies 😍 (link in bio)", tone="#f6c1a8"),
    ]),
    dict(id="alex4", kind="browser", where="Alex's desk · 1 a.m.", note="A bandaged hand on the mouse. The jar of salve next to the keyboard.", music="alex", bits=["Search: ‘tetanus vaccine dangers’", "Search: ‘tetanus shot side effects proof’", "Search: ‘silver heals wounds naturally’", "Not searched: ‘tetanus risk after a rusty nail’"]),
]

def town():
    E = []
    def add(id, phase, lines=None, **k):
        d = dict(id=id, phase=phase)
        if lines: d["lines"] = [L(*x) for x in lines]
        if "alt" in k: k["alt"] = [dict(need=n, lines=[L(*x) for x in ls]) for n, ls in k["alt"]]
        d.update(k); E.append(d)
    add("photo", "morning", [("Elena", "Three days to Sunday.")])
    add("board", "morning", [("Elena", "Benassi's note. VG Health Partners. A pattern without a name.")], alt=[("clue:rigged_question", [("Board", "Red string: every score is high, every score sells. Who is behind the partners?")])])
    add("laptop", "morning", [("Elena", "Later. Patients first.")])
    add("fibo", "morning", [("Elena", "Fibo glares at the radiator, which is lukewarm.")], sfx="purr")
    add("books", "morning", [("Elena", "Biotin, home kits, IgG panels. Today's journals read like a warning.")])
    add("kitchen", "morning", [("Elena", "The hot water takes a long time this morning.")])
    add("bed", "morning", [("Elena", "Up. Thursday.")])
    add("bruna", "morning", [("Signora Bruna", "My grandson bought a food test online. Now he eats only rice. Rice! In this house!")], once=True)
    add("kiosk", "any", action="newspaper")
    add("window", "any", [("Window", "SOLÉA Glow gummies · ‘10,000 µg biotin for radiant hair’"), ("Elena", "Two hundred and fifty times what anyone needs. And it scrambles lab tests.")], spot="biotin", spotMsg="a mega-dose of biotin that can fool lab tests", once=True)
    add("billboard", "any", [("Billboard", "PANACEA Home Kits · ‘Test yourself. Trust yourself.’"), ("Small print", "*Kits processed by VG Diagnostics SA, Lugano.")], spot="vgdiag", spotMsg="the home kits' lab: VG Diagnostics, Lugano", once=True)
    add("fountain", "any", [("Elena", "Fog. The bell tower vanishes above the second floor, and it smells of snow.")], once=True)
    add("door:care", "morning", [("Sign", "Care home · Visiting hours from 16:00.")])
    add("pharm", "morning", [("Pharmacist", "Home kits are flying off the shelf. Thyroid, food, vitamins. People come back with results I can't explain.")], once=True)
    add("pharm", "evening", [("Pharmacist", "The SOLÉA rep asked me why my sales dropped. I said: the new doctor reads labels.")])
    add("solea", "any", [("Display", "SOLÉA Glow · biotin 10,000 µg · ‘clinically inspired’")])
    add("leaflets", "any", [("Leaflet", "Taking supplements? Tell the lab before any blood test."), ("Elena", "Good advice, in a corner nobody reads.")], once=True)
    add("poster", "any", [("Poster", "PANACEA Home Kits · now 20% off with your score.")])
    add("drawer", "any", [("Elena", "Benassi's torn note, the Veridane pen. And now, Marco's card.")])
    add("chair", "morning", action="chair")
    add("chair", "evening", [("Elena", "The shift is over.")])
    add("nonna", "evening", [("Nonna", "A Veridane lady came today with flowers for everyone. So kind. She asked about our tablets."), ("Elena", "Did she ask about yours, Nonna?"), ("Nonna", "She asked about everyone's, cara. Sit, you look cold.")], evening="nonna", effect="mood")
    add("nightstand", "any", [("Elena", "A new jar on Nonna's nightstand, still sealed: ‘Memory+’. A delivery note from a partner pharmacy.")])
    add("laptop", "evening", action="laptop", evening="laptop")
    add("board", "evening", action="board")
    add("fibo", "evening", [("Elena", "Come here, Fibo. You're the warmest thing in this flat."), ("Fibo", "(Purrs, and does not move.)")], evening="fibo", effect="rested", sfx="purr")
    add("kitchen", "evening", [("Elena", "Hot soup. Two bowls. One for warmth.")], evening="kitchen", effect="rested")
    add("books", "evening", [("Elena", "Tomorrow's journals: reading supplement labels, and the interactions nobody prints in big letters.")], evening="books", effect="journals")
    add("photo", "evening", [("Elena", "You always said: follow the money, Livia. I'm following it.")])
    add("bed", "evening", action="bed")
    # Bar Centrale
    add("nadia", "morning", [("Nadia", "Your Veridane man sits there every evening, on the phone to Lugano. Last night: ‘The new doctor is a problem.’"), ("Nadia", "I almost spilled his cappuccino on him. Almost.")])
    add("nadia", "evening", [("Nadia", "Fog like this, nobody goes home. Look: the whole bar, staring at their phones, doing food tests.")])
    add("bartv", "any", [("TV", "TG Lombardia: ‘Record supplement sales in Lombardy. Veridane shares at an all-time high.’")])
    add("barpaper", "any", action="newspaper")
    add("bacheca", "any", [("Notice", "‘Food intolerance test: 200 foods from one drop of blood! Ask at the pharmacy.’"), ("Elena", "IgG shows what you've eaten, not what harms you.")], spot="igg_bar", spotMsg="a food test that can't diagnose an intolerance", once=True)
    add("regular", "any", [("Signor Aldo", "My granddaughter did a blood test for food intolerances. Twenty-three foods! Now she won't touch my risotto. My risotto, Dottoressa.")])
    return E

def day4():
    return dict(
        day=4, name="Day 4", weekday="Thursday", title="Interference", open=510, close=690, startSavings=160, eveningActions=2, testCap=4,
        intro="Thursday, 8:20. Fog over the square, so thick the bell tower has gone. The radiator ticks, and then stops.",
        introLine="Home test kits land on your desk. Some numbers are wrong for reasons that aren't medical.",
        startScene="flat", rule="Home kits and supplements can distort results. Ask what they take before you trust a number.", newPage="interference",
        queue=["bruno4", "sofia4", "irene4", "alex4", "sergio4"], waiting=["bruno", "sofia", "irene", "alex", "sergio"],
        cases=[BRUNO4, SOFIA4, IRENE, ALEX4, SERGIO4],
        paper=dict(mast="La Voce di Valdrana", date="Thursday · late November", head="Record supplement sales across Lombardy", body="Sales of supplements and home test kits doubled this autumn. Industry leader Veridane Group credits ‘a new culture of self-care’.", side="Also inside: Panacea pilot ‘a success’, says the region · Weather: sleet, snow by Saturday"),
        town=town(),
        board=[
            dict(need=["vghp", "vgholding"], lines=[L("Elena", "VG Health Partners, now VG Holding. It owns SOLÉA. And Irene's lab: VG Diagnostics."), L("Board", "Red string: the tea, the gummies, the kits and the lab all lead to one holding in Lugano. Veridane.")], result="Clue connected on the board.", clue="vg_link"),
            dict(need=["vgholding"], lines=[L("Elena", "VG Holding owns SOLÉA. I've seen ‘VG’ somewhere before…")]),
            dict(need=[], lines=[L("Elena", "Nothing new to connect tonight.")]),
        ],
        laptop=dict(title="Search: who owns SOLÉA?", date="Company register · Switzerland", head="SOLÉA Wellness Srl · owner: VG Holding SA, Lugano", body="Formerly ‘VG Health Partners’. Subsidiaries: SOLÉA Wellness, VG Diagnostics. Board: names withheld.", forumCase="alex4", forumWon="Alex M. posted: ‘Searched both sides for once. Got the tetanus jab. Arm hurts. Still here.’", forumWalked="Alex M. posted: ‘Doctor called me paranoid. Treating my hand with silver. Will report back.’", forumNeutral="Alex M. posted: ‘Rusty nail, doctor visit, long story.’", clue="vgholding", clueMsg="Clue · SOLÉA belongs to VG Holding, Lugano"),
        nonna=[],
        bills=[dict(label="Rent", amount=16), dict(label="Groceries", amount=8), dict(label="Heating and electricity", amount=5), dict(label="Student loan", amount=10), dict(label="Nonna's care-home top-up", amount=14), dict(label="Phone and internet", amount=1), dict(label="Fibo's food", amount=1)],
        cutscenes=CUTSCENES,
        events=[MARCO4, BOILER],
        tipsOn=["G11", "G12", "G13", "G15", "G18", "G20", "G21", "D3a", "D4a", "D4b"],
        tomorrow=dict(mast="La Voce di Valdrana · Friday", head="Mystery benefactor funds Valdrana care home", body="Day 5: labels that tell more than their makers want, a patient who brings you the clue, and a message in a code only two people know."),
        teaser="Day 5 · Friday · Same address",
    )
