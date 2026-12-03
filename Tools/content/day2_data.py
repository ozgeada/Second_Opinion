# Day 2, Tuesday: "Samples" - new antibiotic rule, Marco's visit, Sofia and Alex return
from common_data import L

def C(approach, r, **k):
    d = dict(approach=approach, r=r); d.update(k); return d

GIORGIO = dict(
    id="giorgio2", who="giorgio", name="Giorgio Bassi", age=31, job="Mechanic", persona="", trust=50,
    skill="Expects antibiotics",
    enter="Giorgio Bassi, 31, perches on the edge of the chair, overalls still on.",
    complaint="Sore throat since Saturday. I need {{c_anti|antibiotics, they always fix it}}. I've got three cars waiting.", complaintEmo="annoyed",
    tips=[dict(on="start", id="D2a")],
    chips=[
        dict(id="symptoms", q="Any fever or cough?", a="A bit of a cough, runny nose. Fever? Maybe a little on Sunday.", emo="calm"),
        dict(id="howlong", q="How long have you had it?", a="Three days. It's not getting worse, it's just annoying.", emo="calm"),
        dict(id="before", q="Have antibiotics helped before?", a="Every time! Well, {{c_week|it always went away in about a week}}.", emo="curious"),
        dict(id="home", q="Anyone sick at home?", a="My daughter had a cold last week. She gave it to the whole house.", emo="calm"),
    ],
    items=[
        dict(id="throat", t="Throat and neck", b="Throat red, no white patches · nose runny\nTemperature 37.4 °C · no swollen neck glands"),
        dict(id="strep", t="[[strep|Rapid strep test]]", b="NEGATIVE: no strep bacteria found"),
        dict(id="card", t="Visual card: a viral sore throat", b="1 · Most sore throats are viruses: antibiotics don't touch them\n2 · Honey, warm drinks, paracetamol if needed\n3 · Come back if: trouble swallowing, a high fever, or no better in 7 days"),
    ],
    exams=[
        dict(id="throat", name="Look at the throat", min=3, item="throat", line="Elena checks his throat, his neck and his temperature."),
        dict(id="strep", name="Rapid strep test", min=5, item="strep", line="A quick throat swab. Five minutes later: negative."),
    ],
    links=[
        dict(claim="c_anti", items=["strep"], req=True, el="The test found no strep bacteria. This is a [[virus|virus]], and antibiotics can't kill viruses.", re="So why did they always work before?", el2="It went away in a week because colds do. The antibiotics just came along for the ride.", emo="curious"),
        dict(claim="c_week", items=["throat"], req=False, el="A week is how long a cold lasts, pills or no pills. Your throat looks like a cold.", re="Huh. So I've been taking them for nothing.", emo="curious"),
    ],
    deductions=[dict(think="The new rule: antibiotics only with a confirmed bacterial infection. Confirm it first.", why="A cough, a runny nose and a sick child point to a virus. A rapid strep test can settle it in five minutes.", hl=["c_anti"])],
    counsel=[
        C("summary", "best", el="It's a virus. Antibiotics won't help and can upset your stomach. Honey, fluids, paracetamol if you need it, and come back in a week if it's not better.", re="Honey and paracetamol. My nonna would agree. OK.", emo="relieved"),
        C("visual", "good", item="card", re="Snap. Pinned in the garage.", emo="relieved"),
        C("teachback", "good", el="Tell me what you'll do if it gets worse.", re="Trouble swallowing, high fever, or not better in a week: I come back.", emo="calm"),
        C("evidence", "neutral", re="I'm not reading a study, Dottoressa. Three cars.", emo="annoyed"),
        C("options", "neutral", re="Options? There's only one I wanted.", emo="annoyed"),
        C("orders", "poor", el="No antibiotics. That's final.", re="Unbelievable. The old doctor just gave them.", emo="annoyed"),
        C("demo", "neutral", re="A demo? I fix engines, I can gargle.", emo="annoyed"),
    ],
    treat=[
        dict(id="abx", label="Prescribe antibiotics anyway", o="mistreatment", why="Under the new rule, antibiotics need a confirmed bacterial infection. This is a virus: they only add side effects and resistance."),
        dict(id="spray", label="Throat spray and paracetamol", o="acceptable", why="Fine for comfort, but he leaves without knowing why antibiotics were wrong."),
    ],
    refer=[dict(id="ent", label="Refer him to an ENT specialist", o="acceptable", why="Not needed for a three-day viral sore throat.")],
    outcomes=[
        dict(stamp="reassure", need=["exam:strep", "link:c_anti", "rating:good"], o="correct", why="The test ruled out strep, he saw why antibiotics wouldn't help, and he knows when to come back."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Safe, but ", missing=[dict(need="exam:strep", text="the infection was never confirmed or ruled out."), dict(need="link:c_anti", text="he never saw why antibiotics wouldn't help."), dict(need="rating:good", text="the advice didn't land.")]),
        dict(stamp="order", need=[], o="acceptable", why="A lab test isn't needed: the rapid test answers it today."),
    ],
    check="Antibiotics kill bacteria, not viruses. Ask: has a test confirmed a bacterial infection?",
    hold=["", "annoyed"],
)

SOFIA2 = dict(
    id="sofia2", who="sofia", name="Sofia Romano", age=27, job="Marketing specialist", persona="sofia", trust=50,
    skill="Evaluating reliability: the hidden #ad", domain=dict(k="Evaluating reliability", **{"from": 6}),
    cut="sofia2",
    trustIf=[dict(need="prev:sofia1:literacy", value=65)],
    enter="Sofia Romano sits down, pale, one hand on her stomach. For once her phone stays in her bag.",
    complaint="Day four of my detox. {{c_toxins|The cramps mean the toxins are leaving}}, right? But I got so dizzy on the stairs.", complaintEmo="anxious",
    tips=[dict(on="start", id="D2b")],
    startIf=[dict(need="prev:sofia1:test:iron", items=["labs"]), dict(need="!prev:sofia1:test:iron", items=["nolabs"])],
    chips=[
        dict(id="tea", q="Can I see the tea?", a="It's all natural, {{c_herbs|it's just herbs}}.", items=["tea"], emo="defensive"),
        dict(id="toilet", q="How often are you going to the toilet?", a="Like, six times a day. That's the toxins, right?", emo="anxious"),
        dict(id="where", q="Where did you hear about it?", a="Chiara posts her detox every day. {{c_trust|She's not sponsored, she just loves it}}.", items=["post"], emo="curious"),
        dict(id="water", q="Are you drinking enough water?", a="Mostly the tea. Three cups a day.", emo="calm"),
    ],
    items=[
        dict(id="labs", t="Blood results (ordered yesterday)", b="[[ferritin|Ferritin]] 9 µg/L (low: under 15)\nHaemoglobin 11.1 g/dL (low): [[bloodcount|mild anaemia]]\nLow iron stores"),
        dict(id="nolabs", t="Blood results", b="None on file: yesterday's visit ordered no blood test."),
        dict(id="tea", t="SOLÉA Gut Reset tea (box)", b="‘100% natural detox’\nIngredients: senna leaf 900 mg per cup ([[laxative|stimulant laxative]]), peppermint, ginger\n[[smallprint|Small print]]: do not use for more than 1 week"),
        dict(id="post", t="Her saved post", b="@cleanwithchiara · 1.2M followers\n‘Day 3 of my Gut Reset. The cramps mean the toxins are leaving!’\nCode CHIARA20 for 20% off · no #ad shown"),
        dict(id="bp", t="Standing blood pressure", b="Lying: 112/70 · standing: 94/60, pulse 108\nDry mouth: a [[orthostatic|standing drop]] from losing fluids"),
        dict(id="card", t="Visual 3-step card", b="1 · Stop the tea today: it's a laxative, not a detox\n2 · Water with a pinch of salt and sugar, or a rehydration drink\n3 · Iron for the low iron stores (or the blood test, if it was missed)"),
    ],
    exams=[dict(id="standing", name="Standing blood pressure", min=3, item="bp", line="Elena measures her blood pressure lying down, then standing.")],
    tests=[dict(id="iron", name="Blood count + ferritin", min=2, ok=True, line="Blood taken for a [[bloodcount|blood count]] and [[ferritin|ferritin]]. Results tomorrow.", showIf="!has:labs")],
    links=[
        dict(claim="c_herbs", items=["tea"], req=True, el="‘Just herbs’, but the label says senna leaf, a strong laxative. That's what's causing the cramps.", re="A laxative? Chiara never said that.", emo="anxious"),
        dict(claim="c_trust", items=["post"], req=True, el="Her own discount code, CHIARA20. She earns money on every box, even without an #ad.", re="So she IS paid. Wow. That's so sneaky.", emo="annoyed"),
        dict(claim="c_toxins", items=["bp"], req=False, el="The cramps aren't toxins leaving. You're losing water: your blood pressure drops when you stand.", re="So that's why the stairs spin.", emo="anxious"),
    ],
    deductions=[
        dict(think="A ‘detox’ that gives cramps and dizziness. Read the ingredients.", why="Senna is a stimulant laxative. Days of diarrhoea drain water and salts, so her blood pressure falls when she stands.", hl=["c_herbs", "tea"]),
        dict(think="A discount code with her name on it.", why="A personal code means Chiara is paid per sale, even with no #ad.", hl=["c_trust", "post"]),
    ],
    counsel=[
        C("visual", "best", item="card", re="Photo, done. And I'm unfollowing Chiara.", emo="relieved"),
        C("summary", "good", el="The tea is a laxative. Stop it, drink water with a little salt and sugar, and we'll fix your iron.", re="Stop the tea, drink, iron. OK.", emo="calm"),
        C("teachback", "good", el="Tell me your plan in your own words.", re="No more tea, lots of water, the iron thing. And check for codes. Did I pass again?", emo="relieved"),
        C("options", "neutral", re="Mm-hm. (She skims it.)", emo="calm"),
        C("orders", "neutral", el="Stop the tea. Trust me.", re="OK, if you say so.", emo="defensive", sticky=True),
        C("evidence", "poor", re="Sorry, one sec… (She reaches for her phone. The words are lost.)", emo="annoyed"),
        C("demo", "poor", re="Step by step? I'm so dizzy, though.", emo="annoyed"),
    ],
    treat=[
        dict(id="iron", label="Stop the tea, rehydrate, start iron tablets", o="", why=""),
        dict(id="gentle", label="Approve a gentler detox tea", o="mistreatment", why="Any laxative ‘detox’ keeps draining her water and salts."),
    ],
    refer=[dict(id="er", label="Send her to the emergency department", o="acceptable", why="Safe, but she can drink and stand: rehydration here is enough.")],
    outcomes=[
        dict(stamp="treat:iron", need=["has:labs", "link:c_herbs", "rating:good"], o="correct", why="Tea stopped, fluids, and iron for the low ferritin from yesterday's test."),
        dict(stamp="treat:iron", need=["has:labs"], o="acceptable", prefix="The right plan, but ", missing=[dict(need="link:c_herbs", text="she still thinks the tea is just herbs."), dict(need="rating:good", text="the advice didn't land.")]),
        dict(stamp="treat:iron", need=[], o="acceptable", why="Iron without a blood test is a guess. Order the test first."),
        dict(stamp="order", need=["test:iron", "link:c_herbs", "rating:good"], o="correct", why="Tea stopped, fluids, and the iron test that was missed yesterday."),
        dict(stamp="order", need=["test:iron"], o="acceptable", prefix="The test is right, but ", missing=[dict(need="link:c_herbs", text="she still thinks the tea is just herbs."), dict(need="rating:good", text="the advice didn't land.")]),
        dict(stamp="order", need=[], o="acceptable", why="A test was ordered, but she already had results, or it was the wrong one."),
        dict(stamp="reassure", need=[], o="acceptable", why="Stopping the tea helps, but her low iron is left untreated."),
    ],
    check="No #ad is not proof of no payment. Look for codes, shop links and free gifts.",
    hold=["", "anxious"],
)

ALEX2 = dict(
    id="alex2", who="alex", name="Alex Moretti", age=38, job="Freelance graphic designer", persona="alex", trust=40,
    skill="‘Natural’ means safe", domain=dict(k="Determining relevance", **{"from": 6}),
    cut="alex2",
    trustIf=[dict(need="prev:alex1:literacy", value=55), dict(need="prev:alex1:walked", value=25)],
    enter="Alex Moretti sits down with a tea flask and a printed diary.",
    enterIf=[dict(need="!prev:alex1:test:diary", text="Alex Moretti sits down with a tea flask, arms crossed.")],
    complaint="I'm fixing it {{c_natural|the natural way: four cups a day of Pressure Balance, 100% natural, it lowers pressure}}. No pills for me.", complaintEmo="defensive",
    startIf=[dict(need="prev:alex1:test:diary", items=["diary"])],
    chips=[
        dict(id="tea", q="Can I see the tea?", a="Read it yourself. All natural.", items=["teabox"], emo="defensive"),
        dict(id="since", q="When did you start it?", a="Tuesday last week. Four cups a day, like the podcast said.", emo="calm"),
        dict(id="readings", q="How are your home readings?", a="{{c_working|It's working, I can feel it}}.", emo="defensive", showIf="has:diary"),
        dict(id="readings2", q="Have you measured at home?", a="I stopped measuring. I feel fine.", emo="defensive", showIf="!has:diary"),
        dict(id="who", q="Who recommended it?", a="UNFILTERED. Independent. They read the studies so you don't have to.", items=["podcast"], emo="curious"),
        dict(id="natural", q="Answer him: what I think of natural remedies", el="Some work, some don't, and some interact. I judge them like any medicine: by the label and the numbers.", a="…Fair. That's more than most doctors say.", emo="curious", trust=8),
    ],
    items=[
        dict(id="diary", t="His home diary (1 week)", b="Mon 148/92 · Tue 150/94 · Wed 152/95\nThu 155/96 · Fri 156/97\nNote: started Pressure Balance tea on Tuesday"),
        dict(id="teabox", t="Terra Vera ‘Pressure Balance’ (box)", b="‘100% natural · supports healthy blood pressure’\nIngredients: [[licorice|licorice root]] 1.2 g per cup, hibiscus, hawthorn\n[[smallprint|Small print]]: not for people with high blood pressure"),
        dict(id="podcast", t="UNFILTERED, episode 212", b="‘Blood-pressure pills: a lifetime subscription’\nSponsored by Terra Vera Naturals · code UNFILTERED"),
        dict(id="bp", t="Blood pressure, [[measure|measured properly]]", b="Seated, 5 min rest, bare arm at chest height\n1st: 162/100 · 2nd: 158/98, higher than last week"),
        dict(id="card", t="The evidence", b="1 · Licorice root raises blood pressure: it makes the body hold salt and water\n2 · Your numbers went up after the tea started: 148 to 156 at home, 160/99 today\n3 · The box itself says: not for people with high blood pressure\n4 · Plan: stop the tea, two weeks of home readings, then decide on treatment together"),
    ],
    exams=[dict(id="vitals", name="Vitals, measured properly", min=3, item="bp", line="Elena seats him properly, waits five minutes, and takes two readings.")],
    tests=[dict(id="diary2", name="Home diary, 2 weeks without the tea", min=2, ok=True, line="Elena gives him a new two-week diary: no tea, same time each morning.")],
    specials=[dict(id="conspiracy", name="Call the podcast a conspiracy factory", min=1, walk=True, el="Honestly? That podcast is a conspiracy factory.", pt="Right. I'm done here.", trust=-40)],
    links=[
        dict(claim="c_natural", items=["teabox"], req=True, el="‘100% natural, lowers pressure’, but the box lists licorice root, which raises it, and the small print says: not for people with high blood pressure.", re="…It says that? In the small print. Of course it does.", emo="defensive"),
        dict(claim="c_working", items=["diary"], req=False, el="Your own diary: 148 on Monday, 156 by Friday. It went up after the tea started.", re="My machine, my numbers. Damn.", emo="curious"),
    ],
    deductions=[dict(think="‘Natural’ isn't the same as safe. What's in the cup?", why="Licorice root makes the body hold salt and water, which raises blood pressure. Four cups a day is a lot of it.", hl=["c_natural", "teabox"])],
    counsel=[
        C("evidence", "best", item="card", re="So the tea pushed it up. And the box admits it.", re2="Fine. Two weeks without it. Then we talk options. Real ones.", emo="curious", needs="bp", needsMsg="Measure his blood pressure properly first."),
        C("options", "good", re="Choices with numbers. Good. No tea first, then we see.", emo="calm", needs="bp", needsMsg="Measure his blood pressure properly first."),
        C("teachback", "good", el="Tell me the plan in your own words.", re="No tea, two weeks of readings, then we decide. Together. Right?", emo="calm", needs="bp", needsMsg="Measure his blood pressure properly first."),
        C("summary", "neutral", re="That's it? Fine.", emo="defensive"),
        C("visual", "neutral", re="A picture card. Again.", emo="defensive"),
        C("orders", "bad", el="Stop the tea and take the pills. Doctor's orders.", re="And there it is.", emo="annoyed", walkIfLow=True),
        C("demo", "neutral", re="I know how to drink tea, thanks.", emo="annoyed"),
    ],
    treat=[dict(id="pills", label="Start blood-pressure tablets today", o="acceptable", why="Maybe needed later, but first remove the tea that raises it; he refuses tablets today.", trust=-10)],
    refer=[dict(id="cardio", label="Refer him to a cardiologist", o="acceptable", why="Not yet: stop the tea and recheck first.")],
    outcomes=[
        dict(stamp="reassure", need=[], o="mistreatment", why="His pressure is higher than last week. Calling it fine is false reassurance."),
        dict(stamp="order", need=["test:diary2", "exam:vitals", "link:c_natural", "rating:good"], o="correct", why="Measured properly, the licorice shown on his own box, and two weeks of readings without the tea."),
        dict(stamp="order", need=[], o="acceptable", prefix="The diary is right, but ", missing=[dict(need="test:diary2", text="no new diary was set up."), dict(need="exam:vitals", text="his pressure was never measured properly."), dict(need="link:c_natural", text="he never saw what was in the tea."), dict(need="rating:good", text="the explanation did not land.")]),
    ],
    check="Natural is not the same as safe. Read the ingredients and the small print.",
    hold=["", "defensive"],
)

SERGIO = dict(
    id="sergio2", who="sergio", name="Sergio Bianchi", age=47, job="Electrician", persona="", trust=45,
    skill="Evaluating reliability",
    enter="Sergio Bianchi, 47, sits down heavily and lays his phone on the desk, a podcast still paused.",
    complaint="I quit my statin. {{c_myth|Cholesterol is a myth}}, the podcast proved it. I just need you to sign my work form.", complaintEmo="defensive",
    startItems=["form"],
    chips=[
        dict(id="why", q="Why did you start the statin?", a="My father had a heart attack at 52. The old doctor said I'm at risk.", emo="calm"),
        dict(id="last", q="When did you last check your cholesterol?", a="Two months ago. It'll be in your file.", items=["lipids"], emo="calm"),
        dict(id="which", q="Which podcast?", a="UNFILTERED. {{c_indep|No sponsors, just the truth}}.", items=["podcast"], emo="curious"),
        dict(id="smoke", q="Do you smoke?", a="Ten a day. Trying to cut down.", emo="defensive"),
        dict(id="side", q="Did the statin give you side effects?", a="None. I stopped because of the podcast.", emo="calm"),
    ],
    items=[
        dict(id="form", t="Work fitness form", b="Electrician · works at height\nDoctor's signature: ________"),
        dict(id="lipids", t="Lipid results (two months ago)", b="[[ldl|LDL cholesterol]] 4.9 mmol/L (190 mg/dL): high\nFather: heart attack at 52"),
        dict(id="podcast", t="UNFILTERED, episode 198", b="‘The Cholesterol Myth’\nSponsored by Terra Vera ‘Heart Harmony’ capsules · code UNFILTERED"),
        dict(id="bp", t="Vitals", b="[[bp|Blood pressure]] 138/88 · pulse 76"),
        dict(id="card", t="Your risk, in real numbers", b="Out of 100 men like you (47, smoking, LDL 4.9, father at 52), over 10 years:\n· off the statin: about 9 have a heart attack or stroke\n· on the statin: about 6\n· on the statin, and no cigarettes: about 4\nThese are [[absrisk|absolute numbers]], out of 100 people like you."),
    ],
    exams=[dict(id="vitals", name="Vitals", min=3, item="bp", line="Elena checks his blood pressure and pulse.")],
    links=[
        dict(claim="c_indep", items=["podcast"], req=True, el="‘No sponsors’, yet the episode page sells Terra Vera capsules with a discount code.", re="…They sell their own pills? While telling me to quit mine?", emo="annoyed"),
        dict(claim="c_myth", items=["lipids"], req=True, el="Your LDL is 4.9, and your father had a heart attack at 52. That's real risk, measured in your own blood.", re="My own numbers. Not a podcast's.", emo="curious"),
    ],
    deductions=[dict(think="Who profits from ‘the cholesterol myth’?", why="A podcast sponsored by a capsule maker has a reason to doubt statins. His own results and his family history say his risk is real.", hl=["c_indep", "podcast"])],
    counsel=[
        C("evidence", "best", item="card", re="Nine in a hundred. Six on the pill. And the cigarettes on top. OK. I'll restart it.", emo="curious"),
        C("options", "good", re="Choices with numbers. The pill, and I'll cut the cigarettes.", emo="calm"),
        C("teachback", "good", el="Tell me in your own words why the statin matters for you.", re="My LDL is high, my dad had an attack at 52, and the pill takes my odds from nine to six.", emo="calm"),
        C("summary", "neutral", re="Just more numbers on a page.", emo="defensive"),
        C("visual", "neutral", re="A card. OK.", emo="calm"),
        C("orders", "poor", el="Take your statin. End of story.", re="Doctors always say that.", emo="annoyed"),
        C("demo", "neutral", re="A demo? It's a pill.", emo="annoyed"),
    ],
    treat=[
        dict(id="restart", label="Restart the statin, with his agreement", o="", why=""),
        dict(id="capsules", label="Switch him to the ‘Heart Harmony’ capsules", o="mistreatment", why="An unproven supplement instead of a proven medicine, for a real risk."),
    ],
    refer=[dict(id="cardio", label="Refer him to a cardiologist", o="acceptable", why="Not needed to restart a statin he already tolerated.")],
    outcomes=[
        dict(stamp="treat:restart", need=["link:c_myth", "rating:good"], o="correct", why="His own numbers and absolute risk, the sponsor exposed, and the statin restarted by his own choice."),
        dict(stamp="treat:restart", need=[], o="acceptable", prefix="Restarted, but ", missing=[dict(need="link:c_myth", text="he never saw his own risk in numbers."), dict(need="rating:good", text="he may quit again: the explanation didn't land.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="Signing off a high-risk man without his statin is false reassurance."),
        dict(stamp="order", need=[], o="acceptable", why="He already has recent results: the decision can be made today."),
    ],
    check="Ask who pays for the message, and what your own numbers say.",
    hold=["", "defensive"],
)

MARTA = dict(
    id="marta2", who="marta", name="Marta Leone", age=36, job="Shop owner", persona="", trust=55,
    skill="Absolute vs relative risk",
    enter="Marta Leone, 36, sits down and unfolds a glossy magazine ad.",
    complaint="This supplement {{c_half|cuts heart risk by 50%}}! It's €39 a month, but {{c_forme|it's perfect for me}}, right? My aunt had a heart attack.", complaintEmo="curious",
    startItems=["ad"],
    chips=[
        dict(id="print", q="Have you read the small print?", a="There's small print? I didn't read it.", emo="curious"),
        dict(id="aunt", q="How old was your aunt?", a="Seventy-eight. She smoked all her life.", emo="calm"),
        dict(id="habits", q="Do you smoke, or have high blood pressure?", a="No and no. I run twice a week.", emo="calm"),
        dict(id="food", q="What do you eat?", a="Lots of vegetables. Fish on Fridays.", emo="calm"),
    ],
    items=[
        dict(id="ad", t="Magazine ad: HeartGuard Omega+", b="‘Cuts heart attack risk by 50%!*’\n€39 a month\n[[smallprint|Small print]]: *[[relrisk|Relative risk]]. Trial in adults over 65 with heart disease: 2 in 1,000 became 1 in 1,000 a year."),
        dict(id="profile", t="Vitals", b="[[bp|Blood pressure]] 118/74 · pulse 64\nNon-smoker, active"),
        dict(id="card", t="Visual card: 1,000 people", b="Out of 1,000 people like the trial group, in a year:\n· without it: 2 heart attacks\n· with it: 1\nThat's ‘50% less’, and 999 people paid for nothing.\nFor you, at 36 and healthy, even fewer. Spend the €39 on running shoes."),
    ],
    exams=[dict(id="vitals", name="Vitals", min=3, item="profile", line="Elena checks her blood pressure and pulse.")],
    tests=[dict(id="lipid", name="Cholesterol test ‘to be safe’", min=2, ok=False, line="A cholesterol test is ordered.")],
    links=[
        dict(claim="c_half", items=["ad"], req=True, el="‘50%’ means 2 in 1,000 became 1 in 1,000. That's one person in a thousand.", re="One in a thousand? That's… not what ‘half’ sounded like.", emo="curious"),
        dict(claim="c_forme", items=["profile"], req=False, el="The trial was in people over 65 with heart disease. You're 36, active, with normal pressure.", re="So it wasn't even tested on people like me.", emo="curious"),
    ],
    deductions=[dict(think="Fifty percent of what?", why="A relative risk can sound huge when the absolute risk is tiny. The small print has the real numbers.", hl=["c_half", "ad"])],
    counsel=[
        C("visual", "best", item="card", re="One dot in a thousand. I'll keep my €39.", emo="relieved"),
        C("options", "good", re="So: pay €39 a month for almost nothing, or keep running. Easy.", emo="calm"),
        C("summary", "good", el="‘50%’ sounds big, but it's 1 person in 1,000, in older people with heart disease. For you, it buys almost nothing.", re="Huh. OK. Good to know.", emo="calm"),
        C("teachback", "good", el="Tell me in your words what ‘50%’ meant in that ad.", re="Two in a thousand down to one. In old people with heart trouble. Not me.", emo="relieved"),
        C("evidence", "good", re="(She reads the trial line twice.) Over 65 with heart disease. Right.", emo="curious"),
        C("orders", "neutral", el="Don't buy it.", re="OK… but why?", emo="curious", sticky=True),
        C("demo", "neutral", re="A demo of what?", emo="curious"),
    ],
    treat=[dict(id="supp", label="Recommend the supplement", o="acceptable", why="Not harmful, but she pays €39 a month for a benefit close to zero for her.")],
    refer=[dict(id="cardio", label="Refer her to a cardiologist", o="acceptable", why="Not needed: her risk is low.")],
    outcomes=[
        dict(stamp="reassure", need=["link:c_half", "rating:good"], o="correct", why="The relative risk turned into real numbers she can use, and her money saved."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Reassuring, but ", missing=[dict(need="link:c_half", text="‘50%’ was never explained."), dict(need="rating:good", text="the explanation didn't land.")]),
        dict(stamp="order", need=[], o="acceptable", why="No test was needed for a healthy 36-year-old."),
    ],
    check="Ask ‘50% of what?’. Look for the real numbers: how many in 1,000.",
    hold=["paper", "curious"],
)

# the Panacea signup (only if the player took Marco's deal)
SIGNUP = dict(id="signup", name="Sign them up to Panacea (+€2 from Veridane)", min=1, money=2, trust=-4, requires="flag:marcoDeal", once=True,
              el="While you're here: let's set you up on Panacea. It's free.", pt="Oh. OK, if you say so.", line="The patient downloads Panacea and accepts every box.")
for c in (SERGIO, MARTA):
    c["specials"] = c.get("specials", []) + [SIGNUP]

MARCO = dict(
    id="marco", after="alex2", actor="marco", title="Lunch from Veridane", clue="card", clueMsg="Clue · Marco's card: Veridane medical liaison", item="samples",
    lines=[
        L("Marco Sala", "Dottoressa Marini! Marco Sala, Veridane. Welcome to Valdrana. Lunch, on us: focaccia from Bar Centrale."),
        L("Marco Sala", "And a box of SOLÉA samples for your patients. Everyone wants the Gut Reset this week."),
        L("Marco Sala", "From tomorrow the region runs Panacea. Sign your patients up today and Veridane pays you €2 each. Easy money, on a trial contract."),
    ],
    choices=[
        dict(id="accept", label="Take the deal (+€2 per patient you sign up)", effect="marcoDeal", flash="Deal taken. A new action appears at the desk.", lines=[L("Marco Sala", "Wonderful. Just tap ‘accept all’ for them. Ciao, Dottoressa!")]),
        dict(id="decline", label="Decline politely", effect="marcoDeclined", flash="You declined. Marco leaves his card anyway.", lines=[L("Elena", "Thank you for lunch. My patients' data isn't for sale."), L("Marco Sala", "Of course, of course. The offer stands. Here's my card.")]),
    ],
)

CUTSCENES = [
    dict(id="sofia2", kind="phone", where="Sofia's phone · 11:12 p.m.", thought="If it hurts, it's working.", music="none", posts=[
        dict(acc="@cleanwithchiara", meta="1.2M followers · 3.4M views", text="Day 3 of my SOLÉA Gut Reset. The cramps mean the toxins are leaving!", tone="#f6c1a8"),
        dict(acc="#detox", meta="900K views", text="Flat tummy in 3 days. Trust the process.", tone="#c9d8f2"),
        dict(acc="@cleanwithchiara", meta="Story", text="Use my code CHIARA20 for 20% off. Love you guys!", tone="#f3d7e6"),
    ]),
    dict(id="alex2", kind="browser", where="Alex's desk · midnight", note="Episode 212 plays. The box of tea sits by the keyboard.", music="alex", bits=["UNFILTERED · ep. 212 · sponsored by Terra Vera Naturals", "‘Blood-pressure pills: a lifetime subscription’", "Bookmarked: ‘4 cups a day, my numbers dropped!’", "Closed: ‘Licorice and blood pressure’ (NIH)"]),
]

def town():
    E = []
    def add(id, phase, lines=None, **k):
        d = dict(id=id, phase=phase)
        if lines: d["lines"] = [L(*x) for x in lines]
        if "alt" in k: k["alt"] = [dict(need=n, lines=[L(*x) for x in ls]) for n, ls in k["alt"]]
        d.update(k); E.append(d)
    # flat, morning
    add("photo", "morning", [("Elena", "Livia would be 29 on Sunday.")])
    add("board", "morning", [("Elena", "Not much on it yet.")], alt=[("clue:veridane1", [("Board", "Red string: Veridane. At the fair, and in my drawer.")])])
    add("laptop", "morning", [("Elena", "Later. Patients first.")])
    add("fibo", "morning", [("Elena", "Fibo demands a second breakfast. Denied.")], sfx="purr")
    add("books", "morning", [("Elena", "The journals. Tonight, maybe.")])
    add("kitchen", "morning", [("Elena", "Coffee. Two.")])
    add("bed", "morning", [("Elena", "Up. The shift starts at 8:30.")])
    # square, morning
    add("bruna", "morning", [("Signora Bruna", "Did you see? The pharmacy sold out of that detox tea by nine. Even my cousin drinks it.")], once=True)
    add("kiosk", "any", action="newspaper")
    add("window", "any", [("Window", "SOLÉA Gut Reset: ‘Flush out toxins in 3 days!’"), ("Elena", "Your liver and kidneys already do that. For free.")], spot="detox", spotMsg="a ‘detox’ promise your own liver keeps for free", once=True)
    add("billboard", "any", [("Billboard", "PANACEA launches Wednesday. Your health, scored.*"), ("Small print", "*Scores are estimates and not medical advice."), ("Elena", "A score that says it isn't advice. Noted.")], spot="billboard2", spotMsg="a health score that calls itself ‘not medical advice’", once=True)
    add("fountain", "any", [("Elena", "The rain stopped in the night. Puddles everywhere, and a grey lid of cloud.")], once=True)
    add("door:care", "morning", [("Sign", "Care home · Visiting hours from 16:00.")])
    # pharmacy
    add("pharm", "morning", [("Pharmacist", "Detox tea? Sold out by nine. People queue for it, Dottoressa. I've never seen anything like it.")], once=True)
    add("pharm", "evening", [("Pharmacist", "Another long day? The tea's back in stock tomorrow, they say.")])
    add("solea", "any", [("Display", "SOLÉA Gut Reset · ‘Clinically inspired’ · Ingredients: senna leaf…"), ("Elena", "Senna. A laxative, sold as a detox.")], spot="solea2", spotMsg="a ‘detox’ tea that is really a laxative", once=True)
    add("leaflets", "any", [("Leaflet", "Antibiotics: only when you need them. Ask your doctor."), ("Elena", "The new rule, already in print.")], once=True)
    # clinic
    add("poster", "any", [("Poster", "PANACEA launches Wednesday. Your health, scored.")])
    add("drawer", "any", [("Elena", "Benassi's old pens, and the Veridane one. Still sponsored.")])
    add("chair", "morning", action="chair")
    add("chair", "evening", [("Elena", "The shift is over.")])
    # evening
    add("nonna", "evening", [("Nonna", "Elena, look: the home gave us tablets, with a health app."), ("Nonna", "It says my bones are ‘at risk’, and it suggests a supplement. Such a clever little thing."), ("Elena", "Don't take anything new before I see it, Nonna. Promise me."), ("Nonna", "Yes, Dottoressa.")], evening="nonna", effect="mood")
    add("nightstand", "any", [("Elena", "A new tablet in a pink case. ‘Panacea Care’ glows on the screen.")], clue="tablet", clueMsg="Clue · Panacea on Nonna's tablet")
    add("laptop", "evening", action="laptop", evening="laptop")
    add("board", "evening", action="board")
    add("fibo", "evening", [("Elena", "Come here, Fibo."), ("Fibo", "(Purrs, and steals the warm side of the blanket.)")], evening="fibo", effect="rested", sfx="purr")
    add("kitchen", "evening", [("Elena", "Pasta e fagioli. Nonna would approve.")], evening="kitchen", effect="rested")
    add("books", "evening", [("Elena", "Wednesday's directive, in the journals already: Panacea reports arrive in the clinic, and lab tests are capped.")], evening="books", effect="journals")
    add("photo", "evening", [("Elena", "Five more days to Sunday, Livia.")])
    add("bed", "evening", action="bed")
    # Bar Centrale
    add("nadia", "morning", [("Nadia", "Marco from Veridane ordered twelve focacce at eight. ‘For the new doctor,’ he said."), ("Nadia", "Careful, cara. Nobody buys twelve focacce for free.")])
    add("nadia", "evening", [("Nadia", "The detox tea? Half my customers drank it and the other half queued for my toilet. I'm not joking.")])
    add("bartv", "any", [("TV", "An ad: ‘SOLÉA Gut Reset. Feel lighter in three days!’"), ("Elena", "Lighter by three days of diarrhoea.")])
    add("barpaper", "any", action="newspaper")
    add("bacheca", "any", [("Notice", "‘Lost: grey cat, answers to Pepe. Ask Nadia.’ A photo of a very offended cat.")])
    add("regular", "any", [("Signor Aldo", "I keep a box of antibiotics in the drawer. Just in case. My wife's, from last winter."), ("Elena", "Antibiotics aren't spares, Signor Aldo. One infection, one person, the right drug. Bring them to the pharmacy.")], spot="abx_drawer", spotMsg="leftover antibiotics kept ‘just in case’")
    return E

def day2():
    return dict(
        day=2, name="Day 2", weekday="Tuesday", title="Samples", open=510, close=675, startSavings=120, eveningActions=2,
        intro="Tuesday, 8:20. The rain stopped in the night; the square is still wet. A new rule from the region arrived overnight.",
        introLine="New rule: antibiotics only with a confirmed bacterial infection. Two patients from yesterday come back.",
        startScene="flat", rule="Antibiotics only with a confirmed bacterial infection.", newPage="antibiotics",
        queue=["giorgio2", "sofia2", "alex2", "sergio2", "marta2"], waiting=["giorgio", "sofia", "alex", "sergio", "marta"],
        cases=[GIORGIO, SOFIA2, ALEX2, SERGIO, MARTA],
        paper=dict(mast="La Voce di Valdrana", date="Tuesday · late November", head="Detox-tea craze empties pharmacy shelves", body="A ‘gut reset’ tea promoted online sold out across the province. Local influencers say the cramps are ‘part of the process’.", side="Also inside: Panacea health app launches tomorrow · Weather: rain, then snow by the weekend"),
        town=town(),
        board=[
            dict(need=["card", "samples"], lines=[L("Elena", "A Veridane rep, handing out SOLÉA tea."), L("Board", "Red string: why would a pharma company give away detox tea? Who is ‘VG Health Partners’?")], result="Clue connected on the board.", clue="vg_question"),
            dict(need=["card"], lines=[L("Elena", "Marco's card. Veridane again. There must be more on the samples box.")]),
            dict(need=[], lines=[L("Elena", "Nothing new to connect tonight.")]),
        ],
        laptop=dict(title="Search: Marco Sala", date="Professional profile", head="Marco Sala · Medical liaison, Veridane Group", body="Previously: sales manager, VG Health Partners, Lugano. ‘Bringing wellness to every pharmacy shelf.’", forumCase="alex2", forumWon="Doc showed me what's actually in my tea. Two weeks without it. Then we talk.", forumWalked="Doc called my podcast a conspiracy factory. Unsubscribed from doctors.", forumNeutral="Back at the doc's. Still drinking my tea. We'll see.", clue="vghp", clueMsg="Clue · VG Health Partners, Lugano"),
        nonna=[],
        bills=[dict(label="Rent", amount=16), dict(label="Groceries", amount=8), dict(label="Heating and electricity", amount=5), dict(label="Student loan", amount=10), dict(label="Nonna's care-home top-up", amount=10), dict(label="Phone and internet", amount=1), dict(label="Fibo's food", amount=1)],
        cutscenes=CUTSCENES,
        events=[MARCO],
        tipsOn=["G11", "G12", "G13", "G14", "G15", "G18", "G20", "G21", "D2a", "D2b", "D2c"],
        tomorrow=dict(mast="La Voce di Valdrana · Wednesday", head="Region launches Panacea pilot in Valdrana", body="Coming in Day 3: patients arrive with app reports, lab tests are capped, and a torn note waits in Benassi's old desk."),
        teaser="Day 3 · Wednesday · Pilot (coming next)",
    )
