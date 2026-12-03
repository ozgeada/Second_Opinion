# Day 0, Sunday: "Handover" - the guided tutorial with Dr. Benassi
from common_data import L

def C(approach, r, **k):
    d = dict(approach=approach, r=r); d.update(k); return d

BRUNA = dict(
    id="bruna0", who="bruna", name="Bruna Riva", age=76, job="Your landlady", persona="", trust=55,
    skill="Sharing medicines",
    enter="Signora Bruna, 76, your new landlady, sits down and pats your hand.",
    complaint="Dottoressa, I sleep like a baby since my neighbour gave me {{c_herbal|her little herbal pills}}. Only, last night I bumped into the wardrobe. Silly me.",
    complaintEmo="calm",
    chips=[
        dict(id="pills", q="What pills exactly?", a="These. Anna swears by them. I take one, sometimes two.", items=["blister"], emo="calm"),
        dict(id="wardrobe", q="How did you bump into the wardrobe?", a="Going to the bathroom in the night. My legs felt like cotton wool.", emo="anxious"),
        dict(id="habits", q="How do you sleep without them?", a="I nap after lunch, and I have a little espresso after dinner. Then I lie awake.", emo="calm"),
        dict(id="other", q="Any other medicines?", a="My blood-pressure tablet in the morning. That's all.", emo="calm"),
    ],
    items=[
        dict(id="blister", t="Blister pack (from her neighbour)", b="Zolpidem 10 mg · [[sedative|sleeping tablet]]\nPrescription only\nDispensed for: Anna Conti\nMay cause drowsiness and falls in older adults"),
        dict(id="vitals", t="Vitals", b="[[bp|Blood pressure]] 128/76 · [[pulse|pulse]] 70\nSteady on her feet this afternoon"),
        dict(id="card", t="Visual card: sleep without borrowed pills", b="1 · No pills from Anna: they were prescribed for her, not for you\n2 · No espresso after 3 p.m., and a short nap at most\n3 · A night light on the way to the bathroom"),
    ],
    exams=[dict(id="vitals", name="Vitals", min=3, item="vitals", line="Elena checks her blood pressure and pulse.")],
    links=[dict(claim="c_herbal", items=["blister"], req=False, el="These aren't herbal. It's a prescription sleeping tablet, made out to Anna.", re="Prescription? Anna said they were natural! Madonna santa.", emo="anxious")],
    deductions=[dict(think="‘Herbal’, she says. Read the blister.", why="Borrowed prescription sleeping pills can make older people unsteady at night. That explains the wardrobe.", hl=["c_herbal", "blister"])],
    counsel=[
        C("visual", "best", item="card", re="A card for my fridge! Now I'll remember.", emo="relieved"),
        C("teachback", "good", el="So I know I explained it well, tell me what you'll do tonight.", re="No pills from Anna. No espresso after dinner. And a little light for the bathroom.", emo="relieved"),
        C("summary", "good", el="Those pills were Anna's prescription, and they make you unsteady at night. Let's fix your sleep instead.", re="Anna's pills go back to Anna. Va bene.", emo="calm"),
        C("orders", "poor", el="Just stop taking them.", re="Hmm. Dr. Benassi used to explain things.", emo="annoyed"),
        C("evidence", "neutral", re="So many numbers… I only want to sleep.", emo="calm"),
        C("options", "neutral", re="Options? I just want to sleep, cara.", emo="calm"),
        C("demo", "neutral", re="A demonstration? Of sleeping?", emo="curious"),
    ],
    treat=[dict(id="pills", label="Prescribe her own sleeping pills", o="mistreatment", why="Sleeping pills raise her risk of falling at night; her sleep habits are the problem.")],
    refer=[dict(id="sleep", label="Refer her to a sleep clinic", o="acceptable", why="Safe, but simple sleep habits come first.")],
    outcomes=[
        dict(stamp="reassure", need=["item:blister", "rating:good"], o="correct", why="The borrowed pills found, the stumble explained, and a plan she can keep."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Safe advice, but ", missing=[dict(need="item:blister", text="you never looked at the pills."), dict(need="rating:good", text="the advice did not stick.")]),
        dict(stamp="order", need=[], o="acceptable", why="No test was needed: the cause was on the desk."),
    ],
    check="A pill that helped a neighbour was prescribed for the neighbour. Ask your own doctor.",
    hold=["", "calm"],
)

ADA = dict(
    id="ada0", who="ada", name="Ada Ferraro", age=79, job="Widow, retired seamstress", persona="", trust=50,
    skill="Reading labels",
    enter="Ada Ferraro, 79, sets a pill box on the desk and folds her hands.",
    complaint="I feel so dizzy, Dottoressa, and so slow. But I take {{c_mine|my heart pills, from my box, every morning}}. {{c_fine|Otherwise I'm fine}}.",
    complaintEmo="anxious",
    startItems=["box"],
    chips=[
        dict(id="when", q="When did the dizziness start?", a="Two weeks ago. When I finished my old box and opened this one.", emo="anxious"),
        dict(id="house", q="Did anyone else at home take heart pills?", a="My Giuseppe, God rest him. His things are still in the cupboard.", emo="calm"),
        dict(id="own", q="Can I see your own prescription?", a="This one? It came from the pharmacy last month. I haven't opened it yet.", items=["own"], emo="curious"),
        dict(id="falls", q="Any falls?", a="No. I hold on to the furniture.", emo="calm"),
    ],
    items=[
        dict(id="box", t="The box she takes from", b="Bisoprolol 10 mg · 1 tablet a day\nDispensed for: Giuseppe Ferraro\nDispensed: March 2024"),
        dict(id="own", t="Her own prescription", b="Bisoprolol 2.5 mg · 1 tablet a day\nDispensed for: Ada Ferraro\nStill sealed"),
        dict(id="vitals", t="Vitals", b="[[pulse|Pulse]] 52 · [[bp|blood pressure]] 102/64\nAlert, no chest pain"),
        dict(id="card", t="Visual card: one box, one name", b="1 · Only the box with YOUR name\n2 · 2.5 mg, one tablet a day\n3 · Giuseppe's box goes back to the pharmacy"),
    ],
    exams=[dict(id="vitals", name="Vitals", min=3, item="vitals", line="Elena takes her pulse and blood pressure.")],
    links=[
        dict(claim="c_mine", items=["box"], req=True, el="This box says Giuseppe Ferraro, 10 mg. Your own pills are 2.5 mg, and still sealed.", re="Giuseppe's? Oh no. They look exactly the same.", emo="anxious"),
        dict(claim="c_fine", items=["vitals"], req=False, el="Your pulse is 52. Four times your dose slows the heart, and that is the dizziness.", re="So it's the pills, not my age.", emo="curious"),
    ],
    deductions=[dict(think="Two boxes, one brand. Read the names and the strengths.", why="Taking her late husband's 10 mg tablets instead of her own 2.5 mg means four times her dose. That slows the pulse and makes her dizzy.", hl=["c_mine", "box"])],
    counsel=[
        C("teachback", "best", el="Tell me which box you'll take tomorrow.", re="The one with my name. 2.5. One a day. And Giuseppe's goes back to the pharmacy.", emo="relieved"),
        C("visual", "good", item="card", re="Big letters. Thank you, cara.", emo="relieved"),
        C("summary", "good", el="You've been taking Giuseppe's stronger tablets. Switch to your own 2.5 mg box, one a day.", re="My own box. Yes. I understand.", emo="calm"),
        C("demo", "good", el="Let's sort your boxes together, right now.", re="There. Mine on the left, his in the bag.", emo="relieved"),
        C("evidence", "neutral", re="I believe you, Dottoressa. Just tell me which box.", emo="calm"),
        C("options", "neutral", re="Options? I just want the right pills.", emo="anxious"),
        C("orders", "neutral", el="Take these, not those.", re="These… or those? I'm confused now.", emo="anxious", sticky=True),
    ],
    treat=[
        dict(id="own", label="Back to her own 2.5 mg tablets, with a pill organiser", o="", why=""),
        dict(id="stopall", label="Stop all heart pills", o="mistreatment", why="She still needs her own low dose; stopping everything leaves her heart untreated."),
    ],
    refer=[dict(id="er", label="Send her to hospital", o="acceptable", why="Safe with a slow pulse, but she is alert and stable: fixing the dose comes first.")],
    outcomes=[
        dict(stamp="treat:own", need=["link:c_mine", "exam:vitals", "rating:good"], o="correct", why="The mix-up found, her pulse checked, and a plan she can say back to you."),
        dict(stamp="treat:own", need=[], o="acceptable", prefix="The right switch, but ", missing=[dict(need="exam:vitals", text="her slow pulse was never checked."), dict(need="link:c_mine", text="she never saw the mix-up herself."), dict(need="rating:good", text="the explanation did not stick.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="She would keep taking four times her dose."),
        dict(stamp="order", need=[], o="acceptable", why="No test was needed: the boxes told the story."),
    ],
    bookItems=[],
    check="Read the name and the strength on every box, even if it looks like yours.",
    hold=["pillbox", "anxious"],
)

T = lambda id, who, text, until="", **k: dict(id=id, who=who, text=text, until=until, **k)
TUTORIAL = [
    T("move", "Tip", "Walk with W A S D, or click the floor where you want to go. Drag the mouse to turn the camera, scroll to zoom.", "moved"),
    T("photo", "Tip", "Glowing diamonds mark things you can use. Walk up to the photo on the shelf and press E, or click it.", "used:photo", objective="photo"),
    T("clue", "Tip", "That photo is a clue. Clues collect during the day; in the evening you pin and connect them on your cork board.", "", button=True),
    T("out", "Tip", "Dr. Benassi is waiting at the clinic. Walk out through the door.", "scene:square", objective="door:out"),
    T("spot", "Tip", "Valdrana is full of health claims. Read the billboard, and check its small print.", "used:billboard", objective="billboard"),
    T("spot2", "Tip", "Spotted! Small print often takes back what the big print promises. Look for it on ads, labels and posts. Your count of spotted claims shows at the top.", "", button=True),
    T("clinic", "Tip", "Now the clinic, across the square. Walk into its door.", "scene:clinic", objective="door:clinic"),
    T("benassi", "Tip", "Talk to Dr. Benassi.", "used:benassi", objective="benassi"),
    T("sit", "Dr. Benassi", "Sit at the desk. Two of my regulars are waiting. I'll watch.", "desk", objective="chair"),
    T("hud", "Dr. Benassi", "Up top: the clock, your Focus and what you've earned. Every action costs minutes. Reading is always free.", "", button=True, highlight="hud"),
    T("call", "Dr. Benassi", "Call in Signora Bruna.", "callIn", highlight="callIn"),
    T("ask", "Dr. Benassi", "Listen first. Ask her about the pills: ‘What pills exactly?’ Each question costs 3 minutes.", "chip:pills", highlight="chip:pills"),
    T("item", "Dr. Benassi", "She put a blister pack on your desk. Click it to read it (1 minute).", "examined:blister", highlight="item:blister"),
    T("trust", "Dr. Benassi", "See the trust bar? It rises when you listen and explain well, and falls when you lecture or rush. Ask one more question.", "chip:any", highlight="trust"),
    T("explain", "Dr. Benassi", "Now explain. People take in different approaches. Bruna likes short, pictured advice: try the Visual card.", "counsel:any", highlight="appr:visual"),
    T("stamp", "Dr. Benassi", "Decide. No new medicine is needed, just a plan: stamp Reassure and educate.", "stamp", highlight="stamp:reassure"),
    T("money", "Dr. Benassi", "That is how you are paid: a visit fee, a bonus for handling it right, and a little more when the patient leaves satisfied. Mistakes cost money.", "next", highlight="outcome"),
    T("call2", "Dr. Benassi", "Signora Ferraro next. Call her in.", "callIn", highlight="callIn"),
    T("inspect", "Dr. Benassi", "Some claims don't match the evidence. Press Space or click Inspect, click her words ‘my heart pills, from my box’ in the notes, then click the pill box on your desk.", "link", highlight="inspect"),
    T("disc", "Dr. Benassi", "A discrepancy! When patients see the contradiction for themselves, their minds change. A wrong link wastes 2 minutes.", "", button=True),
    T("vitals", "Dr. Benassi", "Check her vitals (3 minutes). Exams give instant results.", "exam:vitals", highlight="exam:vitals"),
    T("focus", "Dr. Benassi", "Stuck on a case? Spend 1 Focus on a Deduction: your sharp mind points at what matters. It costs no time, and you get 3 a day. Try it.", "focus", highlight="focus"),
    T("book", "Dr. Benassi", "The Handbook is your rulebook. Open ‘Reading a medicine label’. During a visit, a new page costs 1 minute.", "book:labels", highlight="book"),
    T("teach", "Dr. Benassi", "Explain with Teach-back: she says the plan back to you, so you know it landed.", "counsel:any", highlight="appr:teachback"),
    T("treat", "Dr. Benassi", "This time she needs a change of medicine: stamp Treat and choose her own 2.5 mg tablets.", "stamp", highlight="stamp:treat"),
    T("done", "Dr. Benassi", "Good. You listen, you show, you check. They'll trust you. Close the clinic when you're ready.", "report"),
    T("bills", "Tip", "Every evening your bills come out of your savings: rent, food, heating, Nonna's care. Savings below €0 on two evenings in a row means eviction.", "ledger"),
    T("shop", "Tip", "Spare money can buy small comforts. With three of them, Elena wakes up rested (+1 Focus). Or save it.", "shop"),
    T("home", "Tip", "Evening. Walk home and pin today's clue on your cork board.", "used:board", objective="door:flat|board"),
    T("evening", "Tip", "Evening actions shape tomorrow. Tonight you have one: rest with Fibo (+1 Focus) or read the journals. Then go to bed.", "bed", objective="bed"),
]

def town():
    E = []
    def add(id, phase, lines=None, **k):
        d = dict(id=id, phase=phase);
        if lines: d["lines"] = [L(*x) for x in lines]
        d.update(k); E.append(d)
    # flat, morning
    add("photo", "morning", [("Elena", "Livia. Eighteen years, and I still look for her in every crowd.")], clue="photo", clueMsg="Clue · Livia's photo", once=True)
    add("board", "morning", [("Elena", "Empty for now. Tonight I'll start pinning.")])
    add("laptop", "morning", [("Elena", "Unpacked, at least.")])
    add("fibo", "morning", [("Elena", "Fibo inspects the new flat. He approves of the radiator.")], sfx="purr")
    add("books", "morning", [("Elena", "Medical journals, still in boxes.")])
    add("kitchen", "morning", [("Elena", "Boxes. Coffee at the clinic, then.")])
    add("bed", "morning", [("Elena", "Not yet. Dr. Benassi is waiting.")])
    # square
    add("bruna", "morning", [("Signora Bruna", "Welcome, Dottoressa! I'm Bruna, your landlady. Dr. Benassi asked me to drop by the clinic later. I'll see you there.")], once=True)
    add("kiosk", "any", [("La Voce", "Closed on Sundays.")])
    add("window", "any", [("Window", "SOLÉA Wellness. Closed on Sundays, but the posters never sleep.")])
    add("fountain", "any", [("Elena", "Afternoon sun on the fountain. Valdrana in November, at its kindest.")])
    add("billboard", "any", [("Billboard", "PANACEA is coming. Your health, scored. Free for residents*"), ("Small print", "*With a Panacea account and data sharing switched on."), ("Elena", "Free, if you pay with your data.")], spot="billboard", spotMsg="‘free’ that costs your data", once=True)
    # clinic
    add("benassi", "morning", [("Dr. Benassi", "Dottoressa Marini. Forty years at that desk, and from tomorrow it's yours."), ("Dr. Benassi", "Two of my regulars are waiting. Sit down and show me how you work. I'll watch from here.")])
    add("poster", "any", [("Poster", "PANACEA is coming. Your health, scored."), ("Small print", "A regional e-health pilot.")])
    add("drawer", "any", [("Elena", "Locked. Dr. Benassi still has the key.")])
    add("chair", "morning", action="chair")
    add("chair", "evening", [("Elena", "The clinic is closed. Home, then.")])
    # pharmacy
    add("pharm", "any", [("Pharmacist", "Benvenuta, Dottoressa! Sunday hours, just till one. Come by any time.")])
    add("solea", "any", [("Display", "SOLÉA Wellness. ‘Glow from within.’ ‘Clinically inspired.’"), ("Elena", "No study, no dose, nothing I could check.")])
    add("leaflets", "any", [("Leaflet", "Ask your pharmacist before combining remedies.")])
    # evening, flat
    add("board", "evening", action="board")
    add("fibo", "evening", [("Elena", "Come here, Fibo."), ("Fibo", "(Purrs on Elena's lap.)")], evening="fibo", effect="rested", sfx="purr")
    add("books", "evening", [("Elena", "Tomorrow's page, in the journals already: red flags for headaches.")], evening="books", effect="journals")
    add("kitchen", "evening", [("Elena", "Bread, cheese, and a box for a table. Home.")])
    add("laptop", "evening", [("Elena", "Not tonight. Tomorrow is a big day.")])
    add("photo", "evening", [("Elena", "Goodnight, Livia.")])
    add("bed", "evening", action="bed")
    add("door:care", "any", [("Sign", "Care home · Visiting hours till 18:00 on Sundays. Tomorrow, then.")])
    # Bar Centrale
    add("nadia", "any", [("Nadia", "Benvenuta! You're the new doctor? Dr. Benassi had his ristretto here every morning for forty years. Two sugars, standing up."), ("Nadia", "I'm Nadia. First coffee's on the house; after that one euro, like everybody. And if you want to know what Valdrana is saying, stand at this counter.")])
    add("bartv", "any", [("TV", "Football: Como–Lecco, nil–nil. Signor Aldo has opinions.")])
    add("barpaper", "any", [("La Voce", "Closed on Sundays. Saturday's paper, read by half the town.")])
    add("bacheca", "any", [("Notice", "‘PANACEA is coming · free for residents’, pinned right over the choir rota."), ("Elena", "Over the choir. Bold.")])
    add("regular", "any", [("Signor Aldo", "The new doctor! Will you also tell me to stop eating salt? Benassi did, for forty years. I never listened. I'm seventy-three."), ("Elena", "Then I'll start with your blood pressure, Signor Aldo. Another day.")])
    return E

def day0():
    return dict(
        day=0, name="Day 0", weekday="Sunday", title="Handover", open=840, close=900, startSavings=50, eveningActions=1,
        intro="Sunday afternoon. Your first day in Valdrana. Dr. Benassi hands over the clinic, and two of his regulars are waiting.",
        introLine="Learn the clinic in about ten minutes. You can skip Day 0 from the main menu.",
        startScene="flat", rule="", newPage="labels",
        queue=["bruna0", "ada0"], waiting=["bruna", "ada"], coach="benassi", shop=True,
        cases=[BRUNA, ADA],
        paper=None,
        town=town(),
        board=[dict(need=["photo"], lines=[L("Elena", "Livia, eleven years old, the summer before the fair."), L("Board", "First pin: Livia Marini. Missing since November 2008.")], result="First pin on the board: Livia.", clue="board0")],
        laptop=None, nonna=[],
        bills=[dict(label="Groceries", amount=8), dict(label="Heating and electricity", amount=4), dict(label="Phone and internet", amount=1), dict(label="Fibo's food", amount=1)],
        tutorial=TUTORIAL,
        tipsOn=[],
        tomorrow=dict(mast="La Voce di Valdrana · Monday", head="New doctor arrives in Valdrana", body="Tomorrow: your first real shift. Five patients, the clock running, and Dr. Benassi gone fishing."),
        teaser="Day 1 · Monday · First Shift",
    )
