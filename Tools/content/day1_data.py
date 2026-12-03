# Day 1, Monday: "First Shift" (ported from the web demo)
from common_data import L

def C(approach, r, **k):
    d = dict(approach=approach, r=r); d.update(k); return d

BRUNO = dict(
    id="bruno1", who="bruno", name="Bruno Galli", age=72, job="Retired baker", persona="", trust=60,
    skill="Reading medicine instructions",
    enter="Bruno Galli, 72, sits down slowly, a pill box in his hand.",
    complaint="Dottoressa, these new pills make my head spin. Maybe they are bad pills?", complaintEmo="calm",
    tips=[dict(on="start", id="G5"), dict(on="chipItems", id="G6"), dict(on="inspect", id="G7"), dict(on="examine:pillbox", id="G7"), dict(on="link", id="G8"), dict(on="exam", id="G9"), dict(on="counsel", id="G10")],
    chips=[
        dict(id="when", q="When do you take them?", a="All three with my breakfast coffee. Get it over with, {{c_box|like the box says}}.", emo="calm"),
        dict(id="box", q="Can I see the box?", a="Here. The writing is very small.", items=["pillbox"], emo="calm"),
        dict(id="worst", q="When is it worst?", a="When I get up from the chair. Then it passes.", emo="anxious"),
        dict(id="other", q="Any other medicines?", a="No, only these.", emo="calm"),
    ],
    items=[
        dict(id="pillbox", t="Pill box", b="New [[bp|blood-pressure]] tablets\nTake 1 tablet every 8 hours\nDo not exceed the stated dose"),
        dict(id="vitals", t="Vitals", b="[[bp|Blood pressure]] 104/62 sitting · pulse 78\nHe sways when he stands up"),
        dict(id="card", t="Pill-schedule card", b="7:00 morning · one tablet\n15:00 afternoon · one tablet\n23:00 bedtime · one tablet\nIf you feel faint, sit down and call the clinic."),
    ],
    exams=[dict(id="vitals", name="Vitals", min=3, item="vitals", line="Elena checks his blood pressure and pulse.")],
    links=[dict(claim="c_box", items=["pillbox"], req=True, el="The box says one tablet every eight hours, not three at once.", re="Every eight… Madonna. I thought it meant all in the morning.", emo="anxious")],
    deductions=[dict(think="‘Like the box says’? Read the box.", why="Three doses at once can drop blood pressure too far, and that makes people dizzy when they stand.", hl=["c_box", "pillbox"])],
    counsel=[
        C("teachback", "best", el="So I know I explained it well, tell me how you'll take them tomorrow.", re="One at seven with my coffee, one at three, one at eleven before bed.", emo="relieved"),
        C("visual", "good", item="card", re="A card! My granddaughter would laugh. It's good.", emo="relieved"),
        C("summary", "good", el="One tablet every eight hours: morning, afternoon, bedtime. Never all at once.", re="One at a time, then. Not all at once.", emo="calm"),
        C("orders", "neutral", el="Just take them as I say.", re="Fine, fine.", emo="calm"),
        C("evidence", "neutral", re="Numbers, numbers… I just want to stop spinning.", emo="annoyed"),
        C("options", "neutral", re="Options? I just want to stop spinning.", emo="annoyed"),
        C("demo", "neutral", re="We go through the whole box? All right…", emo="calm"),
    ],
    treat=[dict(id="stop", label="Tell him to stop the tablets", o="mistreatment", why="Stopping leaves his blood pressure untreated."), dict(id="newpill", label="Add a pill for the dizziness", o="mistreatment", why="The dizziness comes from the triple dose, not from a missing pill.")],
    refer=[dict(id="er", label="Send him to hospital", o="acceptable", why="Safe, but not needed: the cause is the dosing.")],
    outcomes=[
        dict(stamp="reassure", need=["exam:vitals", "link:c_box", "rating:good"], o="correct", why="Vitals checked, the dosing mistake found and explained."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Safe advice, but ", missing=[dict(need="exam:vitals", text="his vitals were not checked."), dict(need="link:c_box", text="the dosing mistake was never shown to him."), dict(need="rating:good", text="the explanation did not stick.")]),
        dict(stamp="order", need=[], o="acceptable", why="No test was needed: the cause is the dosing."),
    ],
    check="Read the ‘how often’ line on a label, not only the dose.",
    hold=["pillbox", "calm"],
)

SOFIA = dict(
    id="sofia1", who="sofia", name="Sofia Romano", age=27, job="Marketing specialist", persona="sofia", trust=55,
    skill="Evaluating reliability", domain=dict(k="Evaluating reliability", **{"from": 6}),
    cut="sofia1",
    enter="Sofia Romano, 27, sits down, still scrolling her phone.",
    complaint="I'm exhausted all the time. It's [[adrenal|adrenal fatigue]], {{c_every|literally everyone's talking about it}}. Can you just prescribe the adrenal pills?", complaintEmo="calm",
    tips=[dict(on="start", id="G12"), dict(on="inspectIdle", id="G13"), dict(on="link", id="G14"), dict(on="counsel", id="G15")],
    chips=[
        dict(id="sleep", q="How many hours do you sleep?", a="{{c_sleep|Eight hours, every night}}. Well, in bed, anyway.", emo="defensive"),
        dict(id="phone", q="May I see your phone's screen-time report?", a="Sure. It's not like I'm addicted or anything.", items=["screen"], emo="defensive"),
        dict(id="periods", q="Any changes in your periods?", a="They've been really heavy lately, like a whole week. Is that connected?", emo="curious"),
        dict(id="food", q="What do you usually eat?", a="Smoothies and salads. I cut red meat after a reel about toxins.", emo="calm"),
        dict(id="source", q="Where did you read about adrenal fatigue?", a="A reel with two million views. Two million people can't be wrong, right?", items=["post"], emo="curious"),
    ],
    items=[
        dict(id="screen", t="Screen time (her phone)", b="Daily average 6 h 12 min\nLast use: 1:40 a.m.\nFirst pickup: 7:12 a.m."),
        dict(id="post", t="Saved post", b="@glowwithgiulia · 840K followers\n‘Tired ALL the time? Your adrenals are burned out.’\nUse code GLOW15 for 15% off SOLÉA Adrenal Balance"),
        dict(id="exam", t="Quick exam", b="Pale inner eyelids · pulse 88"),
        dict(id="card", t="Visual 3-step card", b="1 · Phone out of the bedroom by 23:00\n2 · Blood test today: iron and blood count\n3 · Skip the adrenal pills: no test can find ‘adrenal fatigue’"),
    ],
    exams=[dict(id="exam", name="Quick exam", min=3, item="exam", line="Elena looks at her eyelids and takes her pulse.")],
    tests=[
        dict(id="iron", name="Blood count + ferritin", min=2, ok=True, line="Blood taken for a [[bloodcount|blood count]] and [[ferritin|ferritin]]. Results tomorrow."),
        dict(id="hormone", name="Full hormone panel", min=2, ok=False, line="A full hormone panel is ordered."),
        dict(id="saliva", name="Adrenal saliva test", min=2, ok=False, line="An adrenal saliva test is ordered."),
    ],
    links=[
        dict(claim="c_sleep", items=["screen"], req=True, el="Your phone was in use at 1:40 and picked up again at 7:12. That's under six hours.", re="OK… in bed isn't the same as asleep, is it.", emo="defensive"),
        dict(claim="c_every", items=["post"], req=False, el="The account that told you about adrenal fatigue sells the cure, with a discount code.", re="Huh. I never looked at the code part.", emo="curious"),
    ],
    deductions=[
        dict(think="She says eight hours. Her phone says otherwise.", why="Scrolling until 1:40 and waking at 7:12 is under six hours of sleep. Heavy periods can also drain iron. Both cause tiredness.", hl=["c_sleep", "screen"]),
        dict(think="Rule out the label she walked in with.", why="‘Adrenal fatigue’ is not a recognised diagnosis, and no test can detect it. Look for the real cause instead.", hl=[]),
    ],
    counsel=[
        C("visual", "best", item="card", re="Can I take a photo of this? It's actually super clear.", emo="relieved"),
        C("summary", "good", el="Less phone at night, a blood test for iron today, and no adrenal pills.", re="OK. Less phone, blood test, no pills. Got it.", emo="calm"),
        C("teachback", "good", el="Tell me in your own words what we're doing.", re="So… phone out by eleven, blood test, no pills. Did I pass?", emo="relieved"),
        C("options", "neutral", re="Mm-hm. (She skims it.)", emo="calm"),
        C("orders", "neutral", el="Just trust me: no adrenal pills.", re="OK, if you say so.", emo="defensive", sticky=True),
        C("evidence", "poor", re="Sorry, one sec… (She starts scrolling. The words are lost.)", emo="annoyed"),
        C("demo", "poor", re="Do we really need to do this step by step?", emo="annoyed"),
    ],
    treat=[dict(id="adrenal", label="Approve the adrenal supplement", o="mistreatment", why="It treats a diagnosis that does not exist and misses the iron."), dict(id="energy", label="Prescribe something for energy", o="mistreatment", why="It hides the cause: short sleep and likely low iron.")],
    refer=[dict(id="endo", label="Refer her to an endocrinologist", o="acceptable", why="Safe, but the likely causes can be checked here today.")],
    outcomes=[
        dict(stamp="order", need=["test:iron", "rating:good"], o="correct", why="Blood count and ferritin ordered, sleep advice given, no adrenal pills."),
        dict(stamp="order", need=["test:iron"], o="acceptable", why="The right test, but the advice did not land."),
        dict(stamp="order", need=[], o="acceptable", why="A test was ordered, but not the one for iron."),
        dict(stamp="reassure", need=[], o="acceptable", why="Sleep advice helps, but without a blood test the low iron is missed."),
    ],
    check="Views are not evidence. Ask who says it, how they know, and what they sell.",
    hold=["phone", "calm"],
)

DANIEL = dict(
    id="daniel1", who="daniel", name="Daniel Conti", age=48, job="Maths teacher", persona="daniel", trust=50,
    skill="Operational and navigation", domain=dict(k="Operational and navigation", **{"from": 6}),
    cut="daniel1",
    enter="Daniel Conti, 48, sits down and opens a folder of printed letters.",
    complaint="Good morning. I received a text: my blood results are {{c_app|‘ready in the Panacea app’}}. I am not installing an app that wants my contacts and my microphone to show me a blood test.", complaintEmo="calm",
    tips=[dict(on="unlock:portal", id="G16"), dict(on="portal", id="G17")],
    startItems=["sms"],
    chips=[
        dict(id="test", q="What was the test for?", a="My yearly check. Sugar and cholesterol, I believe.", emo="calm"),
        dict(id="portal", q="Have you tried the region's web portal?", a="Twice. A code by text, then another code, then a page asking me to ‘share with partners’. I gave up.", emo="annoyed", unlock="portal"),
        dict(id="family", q="Any diabetes in your family?", a="My father, in his sixties.", emo="calm"),
        dict(id="worry", q="What worries you most?", a="Not the number. Being made to trade my data for my own result.", emo="curious", trust=5),
    ],
    items=[
        dict(id="sms", t="Text message", b="From: PANACEA\nYour blood results are ready in the Panacea app. Install now to view."),
        dict(id="results", t="Results · regional portal", b="[[hba1c|HbA1c]] 6.1% (43 mmol/mol)\n[[prediabetes|Prediabetes]] range: 5.7 to 6.4%"),
        dict(id="printed", t="Results · printed copy", b="[[hba1c|HbA1c]] 6.1% (43 mmol/mol)\n[[prediabetes|Prediabetes]] range: 5.7 to 6.4%"),
        dict(id="card", t="Options and risks", b="Your HbA1c is 6.1%; prediabetes is 5.7 to 6.4%.\nDiabetes Prevention Program: 3,234 adults, about 3 years.\nNew diabetes per 100 people a year:\n· no programme 11.0\n· a tablet (metformin) 7.8\n· lifestyle, 7% weight loss + 150 min activity a week: 4.8"),
    ],
    specials=[
        dict(id="print", name="Print his results", min=2, line="Elena prints his results on paper.", item="printed", once=True),
        dict(id="push", name="Tell him: install the app, accept everything", min=1, end=True, el="Just install the app and accept everything. It's quicker.", pt="Then I'll go without my results. Good day.", trust=-20, label="Told to install the app", o="mistreatment", why="Pushing the app sent him home without his results, and with less trust."),
    ],
    links=[dict(claim="c_app", items=["results"], req=False, el="The text said the app. The same results were on the regional portal all along.", re="So the app was never needed. Noted.", emo="curious")],
    deductions=[dict(think="He doesn't need the app. He needs a way in that respects his no.", why="The regional portal holds the same results, and pre-ticked sharing boxes can be unticked.", hl=["sms"])],
    counsel=[
        C("options", "best", item="card", el="Here are your choices side by side, with numbers.", re="Numbers I can work with. The lifestyle route, then. When do we check again?", el2="We'll book a recheck in a year, or sooner if anything changes.", emo="relieved", needsAny=["results", "printed"], needsMsg="He has no results in front of him yet."),
        C("evidence", "good", re="A proper trial. Good. (He reads every line.)", emo="curious", needsAny=["results", "printed"], needsMsg="He has no results in front of him yet."),
        C("summary", "good", el="Your sugar is a little high: not diabetes, but a warning. More activity and a recheck in a year.", re="Clear. Thank you.", emo="calm", needsAny=["results", "printed"], needsMsg="He has no results in front of him yet."),
        C("visual", "good", re="Tidy. I'll keep this.", emo="calm", needsAny=["results", "printed"], needsMsg="He has no results in front of him yet."),
        C("teachback", "good", el="Tell me the plan in your own words.", re="More activity, a recheck in a year, and the portal for my results. Correct?", emo="calm", needsAny=["results", "printed"], needsMsg="He has no results in front of him yet."),
        C("orders", "poor", el="Just follow my advice.", re="If you say so. (He does not write it down.)", emo="annoyed", needsAny=["results", "printed"], needsMsg="He has no results in front of him yet."),
        C("demo", "best", minigame="portal", needsChip="portal", needsChipMsg="First find out where he got stuck: ask about the portal.", re="That's all it took? Thank you for not making me install anything.", emo="relieved"),
    ],
    treat=[dict(id="metformin", label="Start metformin today", o="acceptable", why="Safe, but he never got to weigh the options.")],
    refer=[dict(id="diab", label="Refer to a diabetes clinic", o="acceptable", why="Not needed at 6.1%; a plan here is enough.")],
    outcomes=[
        dict(stamp="reassure", need=["portal:ok", "rating:good"], o="correct", why="Results through the portal with sharing unticked, options and a plan."),
        dict(stamp="reassure", need=["portal:ok"], o="acceptable", why="His results, safely. The plan was never explained well."),
        dict(stamp="reassure", need=["special:print"], o="acceptable", why="Paper results are safe, but his digital skills stay where they were."),
        dict(stamp="reassure", need=[], o="acceptable", why="He leaves reassured, but without seeing his results."),
        dict(stamp="order", need=[], o="acceptable", why="No new test was needed: his results already exist."),
    ],
    literacyNeed=["portal:ok"],
    check="You can get your own results without handing over your contacts: use the official portal, untick sharing, or ask for paper.",
    hold=["letter", "calm"],
)

ALEX = dict(
    id="alex1", who="alex", name="Alex Moretti", age=38, job="Freelance graphic designer", persona="alex", trust=35,
    skill="Determining relevance", domain=dict(k="Determining relevance", **{"from": 6}),
    cut="alex1",
    enter="Alex Moretti, 38, sits down with a printout and his arms crossed.",
    complaint="My insurance form needs a [[bp|blood-pressure]] number. Before you start: who pays you? Because I've read how they moved the ‘normal’ line so half the country ‘needs’ pills.", complaintEmo="defensive",
    tips=[dict(on="start", id="G18")],
    startItems=["form"],
    chips=[
        dict(id="pays", q="Answer him: who pays me", el="The regional health agency, per visit. No company pays me.", a="Huh. A straight answer. Fine.", emo="curious", trust=8),
        dict(id="home", q="Have you measured it anywhere else?", a="The pharmacy machine, once. 150-something. {{c_fine|Those machines are rubbish}}.", emo="defensive"),
        dict(id="printout", q="Can I see what you read?", a="{{c_indep|Independent research}}. Not pharma-funded, unlike your journals.", items=["printout"], emo="defensive"),
        dict(id="coffee", q="Coffee, salt, exercise?", a="Three espressos before noon. Cycling at weekends. Last coffee at seven.", emo="calm"),
        dict(id="family", q="Anyone in the family with high pressure?", a="My dad. Five pills by sixty. I'm not going down that road.", emo="annoyed"),
    ],
    items=[
        dict(id="form", t="Insurance form", b="Blood pressure: ________\nTo be measured by a doctor."),
        dict(id="printout", t="Printout: ‘They Moved the Line’", b="UNFILTERED blog · ‘Independent research, no pharma money.’\n…\nShop Terra Vera Naturals · code UNFILTERED for 10% off"),
        dict(id="bp", t="Blood pressure, [[measure|measured properly]]", b="Seated, 5 min rest, bare arm at chest height\n1st: 154/96 · 2nd, a minute later: 150/94"),
        dict(id="card", t="The evidence", b="1 · The line moved in the US: in 2017 its guideline called 130/80 high instead of 140/90, and said that alone does not mean pills.\n2 · Europe kept 140/90 in 2024, and added ‘elevated’ for 120 to 139 over 70 to 89.\n3 · Today, measured properly: 154/96 and 150/94, above both lines.\n4 · One visit is not a diagnosis: a week of home readings first."),
    ],
    exams=[dict(id="vitals", name="Vitals, measured properly", min=3, item="bp", line="Elena seats him properly, waits five minutes, and takes two readings a minute apart.", overrides=[dict(item="form", b="Blood pressure: 154/96 and 150/94\nMeasured properly by Dr. Marini.")])],
    tests=[dict(id="diary", name="Home blood-pressure diary, 1 week", min=2, ok=True, line="Elena gives him a one-week home blood-pressure diary.")],
    specials=[dict(id="conspiracy", name="Dismiss it as a conspiracy theory", min=1, walk=True, el="Honestly? That's a conspiracy theory.", pt="Right. I'm done here.", trust=-40)],
    links=[
        dict(claim="c_indep", items=["printout"], req=True, el="Your ‘independent’ page ends with a shop and a discount code for Terra Vera.", re="Fine. Everyone has to fund their work somehow.", emo="defensive"),
        dict(claim="c_fine", items=["bp"], req=True, el="Two careful readings after five minutes' rest: 154/96, then 150/94. The machine wasn't the problem.", re="Same ballpark twice. OK. That's harder to argue with.", emo="curious"),
    ],
    deductions=[dict(think="Who profits from the page he trusts? And what do careful readings say?", why="A page that sells remedies has a reason to doubt medicines. Two readings after 5 minutes' rest beat one reading on a pharmacy machine.", hl=["c_indep", "printout"])],
    counsel=[
        C("evidence", "best", item="card", re="So the line moved in America, and I'm over the European one anyway.", re2="Fine. A week of readings. My machine, my numbers.", emo="curious", needs="bp", needsMsg="Measure his blood pressure properly first."),
        C("options", "good", re="Choices. Good. I'll take the readings first.", emo="calm", needs="bp", needsMsg="Measure his blood pressure properly first."),
        C("teachback", "good", el="Tell me the plan in your own words.", re="A week of readings, then we talk. And no pills today. Right?", emo="calm", needs="bp", needsMsg="Measure his blood pressure properly first."),
        C("summary", "neutral", re="That's it? Fine.", emo="defensive"),
        C("visual", "neutral", re="A picture card. Cute.", emo="defensive"),
        C("orders", "bad", el="Trust me, I'm the doctor.", re="That's exactly what they'd say.", emo="annoyed", walkIfLow=True),
        C("demo", "neutral", re="I know how to use a cuff, thanks.", emo="annoyed"),
    ],
    treat=[dict(id="pills", label="Start blood-pressure tablets today", o="acceptable", why="One visit is not a diagnosis, and he refuses the tablets.", trust=-10)],
    refer=[dict(id="cardio", label="Refer to a cardiologist", o="acceptable", why="Not needed yet: home readings come first.")],
    outcomes=[
        dict(stamp="reassure", need=[], o="mistreatment", why="His pressure is high. Writing it down as fine is false reassurance."),
        dict(stamp="order", need=["test:diary", "exam:vitals", "link:c_indep", "link:c_fine", "rating:good"], o="correct", why="Measured properly, both discrepancies shown, the evidence, and a home diary."),
        dict(stamp="order", need=[], o="acceptable", prefix="The home diary is right, but ", missing=[dict(need="exam:vitals", text="his pressure was never measured properly."), dict(need="link:c_indep", text="his belief was never challenged with evidence."), dict(need="link:c_fine", text="his belief was never challenged with evidence."), dict(need="rating:good", text="the explanation did not land.")]),
    ],
    check="Before you act on a claim, ask whether it fits your own numbers.",
    hold=["", "defensive"],
)

PAOLA = dict(
    id="paola1", who="paola", name="Paola Ricci", age=44, job="Accountant", persona="", trust=45,
    skill="Information searching",
    enter="Paola Ricci, 44, sits down, rubbing her temples.",
    complaint="I've had a headache for two weeks. I put my symptoms into a checker and it said {{c_tumour|brain tumour}}. I haven't slept since.", complaintEmo="anxious",
    tips=[dict(on="start", id="G19")], noGuide=True,
    chips=[
        dict(id="describe", q="Describe the headache.", a="Like a tight band around my head, both sides. Worse at the end of the day at my desk.", emo="anxious"),
        dict(id="redflags", q="Any fever, weakness, numbness, vision changes, or a sudden worst-ever headache?", a="No. Nothing like that.", emo="anxious"),
        dict(id="checker", q="What exactly did the checker say?", a="It listed three things. {{c_checker|Number three was a brain tumour}}. That's the only one I remember.", items=["checker"], emo="anxious"),
        dict(id="work", q="How are work and sleep?", a="Quarter-end. Twelve-hour days, coffee all day, five hours of sleep.", emo="anxious"),
    ],
    items=[
        dict(id="checker", t="Symptom checker", b="Possible causes:\n1. [[tension|Tension headache]]\n2. Migraine\n3. Brain tumour"),
        dict(id="exam", t="Quick exam", b="Neurological check normal · no fever\n[[bp|Blood pressure]] 116/68 · tender neck and shoulder muscles"),
        dict(id="redflags", t="Handbook: Red flags", b="Sudden worst-ever headache · weakness or numbness · fever · a new headache after 50 · vision changes · worse when coughing or straining"),
        dict(id="card", t="Visual card", b="1 · No warning signs today\n2 · Sleep, breaks, less coffee\n3 · Come back at once if: a sudden, very severe headache, weakness or numbness, blurred or double vision, or a fever"),
    ],
    exams=[dict(id="exam", name="Quick exam", min=3, item="exam", line="Elena checks her nerves, temperature and blood pressure.")],
    tests=[dict(id="scan", name="Brain scan, ‘to be sure’", min=2, ok=False, line="A brain scan is booked.")],
    links=[
        dict(claim="c_tumour", items=["exam", "redflags"], req=True, el="No red flags, and your exam is normal. This doesn't look like a tumour.", re="Then why did it say it?", el2="A checker lists what's possible, not what's likely for you.", emo="anxious"),
        dict(claim="c_checker", items=["checker"], req=False, el="Look again: it listed tension headache first.", re="I only saw the scary one.", emo="relieved"),
    ],
    deductions=[dict(think="Before anything else, hold her story up against the Red flags page.", why="Red flags are the signs that a headache needs urgent tests: a sudden worst-ever onset, weakness or numbness, fever, a new headache after 50. She has none.", hl=["c_tumour"])],
    counsel=[
        C("summary", "best", el="None of the warning signs are there, and your exam is normal. This is a [[tension|tension-type headache]], common with stress, short sleep and a lot of coffee. Come back at once if you get a sudden, very severe headache, weakness or numbness, blurred or double vision, or a fever.", re="So it's not… OK. OK. I can breathe.", emo="relieved"),
        C("evidence", "good", re="(She reads the Red flags list herself.) None of these. None.", emo="relieved"),
        C("teachback", "good", el="Tell me when you'd come back.", re="If it's sudden and awful, or weakness, vision trouble or fever. Otherwise: sleep, less coffee.", emo="relieved"),
        C("visual", "good", item="card", re="I'll stick this on my monitor.", emo="relieved"),
        C("orders", "neutral", el="It's nothing. Stop googling.", re="OK… I'll try not to google it.", emo="anxious"),
        C("options", "neutral", re="Options? I just want to know it's not a tumour.", emo="anxious"),
        C("demo", "neutral", re="A demo of… what, exactly?", emo="anxious"),
    ],
    treat=[dict(id="pain", label="Strong painkillers every day", o="mistreatment", why="Taking painkillers too often can itself cause headaches.")],
    refer=[dict(id="urgent", label="Urgent hospital referral", o="acceptable", why="Safe, but there are no red flags to justify it.")],
    outcomes=[
        dict(stamp="reassure", need=["exam:exam", "chip:redflags|book:redflags", "rating:good"], o="correct", why="Red flags checked, exam normal, and a clear ‘come back at once if’."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Reassuring, but ", missing=[dict(need="exam:exam", text="she was never examined."), dict(need="chip:redflags|book:redflags", text="the red flags were never checked."), dict(need="rating:good", text="the explanation did not settle her fear.")]),
        dict(stamp="order", need=[], o="acceptable", why="A scan without red flags is not needed, and it feeds her fear."),
    ],
    bookItems=[dict(page="redflags", item="redflags")],
    check="A symptom checker lists possibilities, not your diagnosis. Check the red flags, then ask a professional.",
    hold=["temple", "anxious"],
)

CUTSCENES = [
    dict(id="sofia1", kind="phone", where="Sofia's phone · 1:40 a.m.", thought="2 million people can't be wrong.", music="none", posts=[
        dict(acc="@glowwithgiulia", meta="840K followers · 2.1M views", text="Tired ALL the time? Your adrenals are burned out.", tone="#f6c1a8"),
        dict(acc="#adrenalfatigue", meta="600K views", text="Day 14 of my adrenal reset.", tone="#c9d8f2"),
        dict(acc="SOLÉA Wellness", meta="Sponsored", text="SOLÉA Adrenal Balance. Use code GLOW15 for 15% off.", tone="#f3d7e6"),
    ]),
    dict(id="daniel1", kind="kitchen", where="Daniel's kitchen · late evening", note="Printed letters, and a privacy policy marked in red pen.", music="daniel", bits=["Regional Health Agency · Your annual check", "Privacy policy · section 7 · ‘shared with partners’", "‘Panacea’ would like to access: Contacts · Location · Microphone", "He taps: Don't allow."]),
    dict(id="alex1", kind="browser", where="Alex's desk · midnight", note="37 browser tabs. The UNFILTERED podcast plays.", music="alex", bits=["UNFILTERED · sponsored by Terra Vera Naturals", "‘They moved the line: how “normal” blood pressure became a sales target’", "Bookmarked: ‘My pressure dropped 20 points on herbs alone!’", "Closed: Hypertension guideline summary"]),
]

def town():
    E = []
    def add(id, phase, lines=None, **k):
        d = dict(id=id, phase=phase)
        if lines: d["lines"] = [L(*x) for x in lines]
        if "alt" in k: k["alt"] = [dict(need=n, lines=[L(*x) for x in ls]) for n, ls in k["alt"]]
        d.update(k); E.append(d)
    # flat, morning
    add("photo", "morning", [("Elena", "Eighteen years. I still look for her in every crowd.")])
    add("board", "morning", [("Elena", "Empty. For now.")], alt=[("clue:board0", [("Elena", "Livia's photo, alone on the cork. For now.")])])
    add("laptop", "morning", [("Elena", "Later. First shift first.")])
    add("fibo", "morning", [("Elena", "Fibo opens one eye. Breakfast was at six.")], sfx="purr")
    add("books", "morning", [("Elena", "Medical journals. Tonight, maybe.")])
    add("kitchen", "morning", [("Elena", "No time for breakfast. Coffee at the clinic.")])
    add("bed", "morning", [("Elena", "I'm up. The shift starts at 8:30.")])
    # square, morning
    add("bruna", "morning", [("Signora Bruna", "Good luck, Dottoressa. The old doctor never smiled. You smile.")], alt=[("prev:bruna0:correct", [("Signora Bruna", "Dottoressa! No pills from Anna, and no wardrobes. I read till I fell asleep."), ("Signora Bruna", "Good luck today. You smile, unlike the old doctor.")])], once=True)
    add("kiosk", "any", action="newspaper")
    add("window", "any", [("Window", "SOLÉA Wellness: ‘Detox. Glow. Calm. Clinically inspired.’"), ("Elena", "Inspired is not the same as tested.")], spot="window", spotMsg="a medical-sounding claim that promises nothing", once=True)
    add("billboard", "any", [("Billboard", "PANACEA is coming. Your health, scored. Free for residents*"), ("Small print", "*With a Panacea account and data sharing switched on."), ("Elena", "Free, if you pay with your data.")], spot="billboard", spotMsg="‘free’ that costs your data", once=True)
    add("fountain", "any", [("Elena", "Rain on rain. Valdrana in November.")], once=True)
    add("door:care", "morning", [("Sign", "Care home · Visiting hours from 16:00.")])
    # clinic
    add("poster", "any", [("Poster", "PANACEA is coming. Your health, scored."), ("Small print", "A regional e-health pilot.")], clue="poster", once=True)
    add("drawer", "any", [("Elena", "A Veridane pen. Even the drawer has a sponsor.")], clue="pen", once=True)
    add("chair", "morning", action="chair")
    add("chair", "evening", [("Elena", "The shift is over. Home, or Nonna?")])
    # pharmacy
    add("pharm", "morning", [("Pharmacist", "Buongiorno, Dottoressa! The SOLÉA teas fly off the shelf. Everyone saw them online.")], once=True)
    add("pharm", "evening", [("Pharmacist", "Long first day? Get some sleep, Dottoressa.")])
    add("solea", "any", [("Display", "SOLÉA Wellness. ‘Glow from within.’ ‘Clinically inspired.’"), ("Elena", "No study, no dose, nothing I could check. Just a feeling.")], spot="solea", spotMsg="a promise with no evidence behind it", once=True)
    add("leaflets", "any", [("Leaflet", "Ask your pharmacist before combining remedies."), ("Elena", "Good advice, and short.")], once=True)
    # evening
    add("nonna", "evening", [("Nonna", "Elena! You smell of rain and hand gel."), ("Elena", "First day done, Nonna."), ("Nonna", "Livia would turn 29 on Sunday."), ("Elena", "I know, Nonna. I counted too.")], evening="nonna", effect="mood")
    add("nightstand", "any", [("Elena", "Her glasses and a crossword. Nothing else, for now.")])
    add("laptop", "evening", action="laptop", evening="laptop")
    add("board", "evening", action="board")
    add("fibo", "evening", [("Elena", "Come here, Fibo."), ("Fibo", "(Purrs on Elena's lap.)")], evening="fibo", effect="rested", sfx="purr")
    add("kitchen", "evening", [("Elena", "Nonna's recipe card, still on the fridge. Risotto it is.")], evening="kitchen", effect="rested")
    add("books", "evening", [("Elena", "Tomorrow's directive, in the journals already: antibiotics only for a confirmed bacterial infection.")], evening="books", effect="journals")
    add("photo", "evening", [("Elena", "Livia. On Sunday she would be 29.")])
    add("bed", "evening", action="bed")
    # Bar Centrale
    add("nadia", "morning", [("Nadia", "Rain like this, everyone comes in for a coffee and a diagnosis. And they all say the same thing: ‘that Panacea app is coming’.")])
    add("nadia", "evening", [("Nadia", "First day done? Signor Aldo says you smiled at him. He's telling everyone.")])
    add("bartv", "any", [("TV", "TG Lombardia: ‘Region to pilot a new e-health app in Valdrana.’")])
    add("barpaper", "any", action="newspaper")
    add("bacheca", "any", [("Notice", "Choir practice moved to Thursday. And a blue flyer: ‘PANACEA · Wednesday · your health, scored’.")])
    add("regular", "any", [("Signor Aldo", "Vitamin C, Dottoressa. Ten grams a day, my cousin swears by it. I haven't had a cold since 1998."), ("Elena", "Ten grams is a stomach ache, not a shield. For most people it barely changes their colds.")], spot="vitc", spotMsg="a mega-dose vitamin that promises more than it does")
    return E

def day1():
    return dict(
        day=1, name="Day 1", weekday="Monday", title="First Shift", open=510, close=690, startSavings=80, eveningActions=2,
        intro="Monday, 8:20. Rain. Your first shift as Valdrana's doctor starts at 8:30.",
        introLine="Five patients wait. Find what doesn't add up, and explain it in a way each of them can take in.",
        startScene="flat", rule="Red flags: signs that a headache needs urgent care.", newPage="redflags",
        queue=["bruno1", "sofia1", "daniel1", "alex1", "paola1"], waiting=["bruno", "sofia", "daniel", "alex", "paola"],
        cases=[BRUNO, SOFIA, DANIEL, ALEX, PAOLA],
        paper=dict(mast="La Voce di Valdrana", date="Monday · late November", head="New doctor arrives in Valdrana", body="Dr. Elena Marini, 31, takes over from Dr. Benassi on a trial contract. The health agency calls her a rising talent.", side="Also inside: Region to pilot new e-health app · Weather: rain turning to snow by the weekend"),
        town=town(),
        board=[
            dict(need=["fair"], lines=[L("Elena", "The pen, the poster… and the fair."), L("Board", "First red string: Veridane. In my drawer, and at the fair where Livia vanished.")], result="Clue connected on the board.", clue="veridane1"),
            dict(need=["pen", "poster"], lines=[L("Elena", "Two new names in one morning: Veridane and Panacea. Nothing to connect yet.")]),
            dict(need=[], lines=[L("Elena", "Not much on it yet. Maybe the laptop has something.")]),
        ],
        laptop=dict(title="Old news", date="November 2008", head="Girl, 11, missing after Milan youth science fair", body="Police are searching for an 11-year-old girl from the Valdrana area who vanished after the regional youth science fair in Milan. The fair's sponsor, Veridane Group, said it was cooperating fully.", forumCase="alex1", forumWon="New doc showed me the actual guidelines. Measuring at home this week.", forumWalked="New doc pushes pills like the rest of them.", forumNeutral="Saw the new doc. Jury's out.", clue="fair", clueMsg="New clue: the fair was Veridane's."),
        nonna=[],
        bills=[dict(label="Rent", amount=16), dict(label="Groceries", amount=8), dict(label="Heating and electricity", amount=5), dict(label="Student loan", amount=10), dict(label="Nonna's care-home top-up", amount=10), dict(label="Phone and internet", amount=1), dict(label="Fibo's food", amount=1)],
        cutscenes=CUTSCENES,
        tipsOn=["G1", "G2", "G3", "G4", "G5", "G6", "G7", "G8", "G9", "G10", "G11", "G12", "G13", "G14", "G15", "G16", "G17", "G18", "G19", "G20", "G21"],
        tomorrow=dict(mast="La Voce di Valdrana · Tuesday", head="Detox-tea craze empties pharmacy shelves", body="Tomorrow: Sofia's blood results arrive, Alex starts a ‘natural’ tea, and a Veridane rep brings lunch."),
        teaser="Day 2 · Tuesday · Samples",
    )
