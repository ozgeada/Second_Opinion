# Day 3, Wednesday: "Pilot" - the region launches Panacea; reports arrive at the desk and lab tests are capped at 4
from common_data import L

def C(approach, r, **k):
    d = dict(approach=approach, r=r); d.update(k); return d

GINO = dict(
    id="gino3", who="gino", name="Gino Ferri", age=81, job="Retired postman", persona="", trust=55,
    skill="Accessing care without an app",
    enter="Gino Ferri, 81, takes off his cap and lays a folded letter on the desk like a parcel.",
    complaint="Dottoressa, {{c_app|the letter says I need the app, or I can't see a doctor}}. I ran out of my pressure tablets on Sunday.", complaintEmo="anxious",
    tips=[dict(on="start", id="D3a")],
    startItems=["letter"],
    chips=[
        dict(id="phone", q="Do you have a smartphone?", a="My daughter gave me one. It sits in the drawer. {{c_old|I'm too old for all this}}.", emo="anxious"),
        dict(id="tablets", q="Which tablets did you run out of?", a="The little white ones for the pressure. Here's the empty box.", items=["box"], emo="calm"),
        dict(id="family", q="Is there someone who helps you?", a="Lucia, my daughter. She lives in Bergamo, but she does everything on the phone.", items=["proxy"], emo="calm"),
        dict(id="how", q="How did you get here today?", a="I walked. The receptionist said there are no paper bookings any more.", emo="annoyed"),
    ],
    items=[
        dict(id="letter", t="Letter from the Regional Health Agency", b="‘From Wednesday, book all visits through the Panacea app.’\n[[smallprint|Small print]]: ‘Phone and paper bookings remain available at your local clinic.’"),
        dict(id="box", t="Empty tablet box", b="Amlodipine 5 mg · one tablet every morning\nLast tablet: Sunday"),
        dict(id="bp", t="Vitals", b="[[bp|Blood pressure]] 156/90 · pulse 72\nThree days without his tablets"),
        dict(id="proxy", t="[[proxy|Proxy access]] form", b="A family member can book visits and see results for you, with your written consent.\nNo app needed for the patient."),
        dict(id="card", t="Three ways to book", b="1 · Phone the clinic: 0341 555 210\n2 · Come to the desk with this card\n3 · Lucia books for you, with proxy access"),
    ],
    exams=[dict(id="vitals", name="Vitals", min=3, item="bp", line="Elena checks his blood pressure: up, after three days without tablets.")],
    links=[
        dict(claim="c_app", items=["letter"], req=True, el="Look at the bottom of your own letter: phone and paper bookings stay open here.", re="It says that? In letters this small? Why didn't they say it at the desk?", emo="annoyed"),
        dict(claim="c_old", items=["proxy"], req=False, el="You don't need to learn the app. Lucia can book for you, with your permission.", re="Lucia would like that. She worries.", emo="relieved"),
    ],
    deductions=[dict(think="An app is one door. Is it the only one?", why="The letter's small print keeps phone and paper bookings. Proxy access lets his daughter help. He needs his tablets today, not a tutorial.", hl=["c_app", "letter"])],
    counsel=[
        C("demo", "best", el="Let's fill in the form together, step by step, and book your next visit on paper.", re="(He signs slowly, tongue between his teeth.) There. Like posting a letter. That I can do.", emo="relieved"),
        C("visual", "good", item="card", re="A card with a phone number. That goes on the fridge.", emo="relieved"),
        C("summary", "good", el="Here are your tablets. You can always phone us or come in, and Lucia can book for you.", re="Phone, desk, or Lucia. Good.", emo="calm"),
        C("teachback", "good", el="Tell me how you'll book next time.", re="I phone the number on the card. Or I tell Lucia.", emo="calm"),
        C("orders", "neutral", el="Just ask your daughter to install the app.", re="She's in Bergamo, Dottoressa…", emo="anxious"),
        C("options", "neutral", re="Three choices? I only came for my tablets.", emo="anxious"),
        C("evidence", "poor", re="(He squints at the page.) My glasses are at home.", emo="annoyed"),
    ],
    treat=[
        dict(id="renew", label="Renew his tablets, book on paper, set up proxy access", o="", why=""),
        dict(id="appfirst", label="Send him home to install the app first", o="mistreatment", why="He has been without his blood-pressure tablets for three days. Making care depend on an app he can't use leaves him untreated."),
    ],
    refer=[dict(id="cardio", label="Refer him to a cardiologist", o="acceptable", why="Not needed: he simply ran out of a tablet that works for him.")],
    outcomes=[
        dict(stamp="treat:renew", need=["exam:vitals", "link:c_app", "rating:good"], o="correct", why="Tablets renewed, the paper route shown in his own letter, and a way to book that fits him."),
        dict(stamp="treat:renew", need=[], o="acceptable", prefix="Tablets renewed, but ", missing=[dict(need="exam:vitals", text="his blood pressure was never checked."), dict(need="link:c_app", text="he still believes he can't come without the app."), dict(need="rating:good", text="he doesn't know how to book next time.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="He leaves without the tablets he ran out of on Sunday."),
    ],
    check="No smartphone is not no care. Ask for the phone or paper route, or let someone you trust book for you.",
    hold=["paper", "anxious"],
)

SOFIA3 = dict(
    id="sofia3", who="sofia", name="Sofia Romano", age=27, job="Marketing specialist", persona="sofia", trust=55,
    skill="Evaluating reliability: a score from an app", domain=dict(k="Evaluating reliability", **{"from": 7}),
    cut="sofia3",
    trustIf=[dict(need="prev:sofia2:literacy", value=68), dict(need="prev:sofia2:walked", value=35)],
    enter="Sofia Romano sits down and turns her phone towards you before she says hello.",
    complaint="{{c_score|Panacea says my stress score is 87. That's HIGH risk}}. And {{c_tests|it says I need a full hormone panel, six tests}}.", complaintEmo="anxious",
    tips=[dict(on="start", id="D3b")],
    startItems=["report"],
    chips=[
        dict(id="how", q="How does it work out the score?", a="It reads my phone. Steps, screen time, sleep… I said yes to everything, it was faster.", items=["perms"], emo="curious"),
        dict(id="sleep", q="How are you sleeping?", a="Phone till one, up at seven. Like everyone.", items=["sleep"], emo="calm"),
        dict(id="feel", q="How do you actually feel?", a="Honestly? Better than last week. The dizziness is gone. It's the score that stresses me.", emo="calm"),
        dict(id="rec", q="What does it recommend?", a="SOLÉA Calm gummies, from a ‘partner’. {{c_partner|It's the app, it's neutral}}.", emo="curious"),
    ],
    items=[
        dict(id="report", t="Panacea report", b="Stress score: 87/100 · HIGH\nBased on: screen time, steps, late-night phone use\nRecommended: SOLÉA Calm gummies (partner) · ‘Full hormone panel’\n[[smallprint|Small print]]: ‘Scores are estimates and not medical advice. Partners may sponsor recommendations.’"),
        dict(id="perms", t="Panacea permissions", b="Contacts ✓ · Location ✓ · Microphone ✓\n‘Share health data with partners’ ✓ ([[ticked|pre-ticked]])"),
        dict(id="sleep", t="Her week", b="Bedtime 1:00 a.m. · up at 7:00 · about 6 hours\nNo dizziness since she stopped the tea"),
        dict(id="card", t="Visual card: what a score is", b="1 · A score is a guess from your phone habits, not a test of your body\n2 · ‘Partner’ means someone paid to be recommended\n3 · Your plan: phone away at midnight, untick the sharing box, come back if you feel unwell"),
    ],
    tests=[dict(id="hormones", name="Full hormone panel (6 tests)", min=2, ok=False, line="Six hormone tests are ordered. The lab counter ticks down.")],
    specials=[dict(id="perms", name="Review the app's permissions together", min=3, el="Let's open the settings together. You decide what it can see.", pt="Microphone, off. Contacts, off. Partners… off. That felt good.", line="Sofia unticks the sharing boxes one by one.")],
    links=[
        dict(claim="c_score", items=["report"], req=True, el="The score is built from your screen time and steps, and the same page sells partner gummies. It never measured your body.", re="So it's… my phone habits, with an ad on top.", emo="annoyed"),
        dict(claim="c_partner", items=["report"], req=False, el="Read the small print: partners may sponsor what it recommends. That isn't neutral.", re="Sponsored. Like Chiara's code. Again.", emo="annoyed"),
        dict(claim="c_tests", items=["sleep"], req=False, el="You feel better, the dizziness is gone. Six hormone tests would look for a problem you don't have.", re="Six tests for a phone score. OK, when you put it like that.", emo="curious"),
    ],
    deductions=[dict(think="What did the score actually measure?", why="It counts screen time and steps. It can't see stress hormones, and it recommends what its partners sell.", hl=["c_score", "report"])],
    counsel=[
        C("visual", "best", item="card", re="Screenshot. Phone away at midnight. And I'm keeping my microphone to myself.", emo="relieved"),
        C("teachback", "good", el="Tell me in your words what the score is.", re="A guess from my phone, with an ad. Not a test. Did I pass again?", emo="relieved"),
        C("summary", "good", el="The score reads your phone, not your body. You feel well. Untick the sharing, sleep more, and come back if anything changes.", re="Phone, not body. Got it.", emo="calm"),
        C("options", "neutral", re="Mm-hm. (She skims it.)", emo="calm"),
        C("orders", "neutral", el="Ignore the app.", re="OK… but it's literally on my phone.", emo="defensive", sticky=True),
        C("evidence", "poor", re="Sorry, one sec, Panacea just sent another alert…", emo="annoyed"),
        C("demo", "neutral", re="A demo? I know how to use my phone.", emo="defensive"),
    ],
    treat=[dict(id="gummies", label="Recommend the SOLÉA Calm gummies", o="mistreatment", why="An unproven sponsored supplement for a score that measured her phone, not her body.")],
    refer=[dict(id="psych", label="Refer her for counselling", o="acceptable", why="Kind, but she isn't distressed: the score is.")],
    outcomes=[
        dict(stamp="reassure", need=["link:c_score", "special:perms", "rating:good"], o="correct", why="The score shown for what it is, the sharing unticked by her own hand, and a simple plan."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Reassuring, but ", missing=[dict(need="link:c_score", text="she still thinks the score measured her body."), dict(need="special:perms", text="the app still shares her data with partners."), dict(need="rating:good", text="the advice didn't land.")]),
        dict(stamp="order", need=[], o="acceptable", why="Six tests for a phone score: a lab slot wasted under the cap."),
    ],
    literacyNeed=["link:c_score", "special:perms"],
    check="A score is a guess, not a test. Ask what it measured, and who is recommended next to it.",
    hold=["phone", "anxious"],
)

LUCA = dict(
    id="luca3", who="luca", name="Luca Ferraro", age=52, job="Bus driver", persona="", trust=50,
    skill="Knowing when an app is the wrong tool",
    enter="Luca Ferraro, 52, sits down carefully. He is grey and sweating, on a cold morning.",
    complaint="Pressure in my chest since the depot stairs. {{c_reflux|Panacea says it's reflux, low risk}}. {{c_antacid|I just need something for the heartburn}}, I've got the 11:40 run.", complaintEmo="calm",
    chips=[
        dict(id="describe", q="Describe the pressure.", a="Like a belt round my chest. It goes into my left arm. I was sweating at the top of the stairs.", emo="anxious"),
        dict(id="when", q="When did it start?", a="About 7:30. Forty minutes. It's easing a bit now.", emo="calm"),
        dict(id="risk", q="Do you smoke? Any heart trouble in the family?", a="Twenty a day. My father died of his heart at 58.", emo="anxious"),
        dict(id="app", q="What did the app ask you?", a="Four questions. Did I eat late, is it burning… {{c_asked|it never asked about my arm}}.", items=["appcheck"], emo="curious"),
    ],
    items=[
        dict(id="appcheck", t="Panacea symptom check", b="4 questions · ‘Likely: reflux · Risk: LOW’\nSuggested: SOLÉA Gut Soothe chewables\n[[smallprint|Small print]]: ‘Not for emergencies. For chest pain, call 112.’"),
        dict(id="vitals", t="Vitals", b="[[bp|Blood pressure]] 158/96 · pulse 104 · cold sweat · pale"),
        dict(id="ecg", t="[[ecg|ECG]]", b="ST-segment changes in leads II, III, aVF\nSuspicious for a heart attack in progress"),
        dict(id="flags", t="Chest pain: warning signs", b="Pressure or tightness · spreading to the arm, jaw or back · sweating, nausea, breathlessness · on exertion · smoker, family history\nAny of these: call 112"),
    ],
    exams=[
        dict(id="vitals", name="Vitals", min=3, item="vitals", line="Elena checks his pulse and pressure. His skin is cold and wet."),
        dict(id="ecg", name="ECG, now", min=4, item="ecg", line="Ten stickers, one strip of paper. Elena reads it twice."),
    ],
    tests=[dict(id="troponin", name="Blood test for heart damage (results tomorrow)", min=2, ok=False, line="A troponin test is sent to the lab. The result will come tomorrow.")],
    links=[
        dict(claim="c_reflux", items=["ecg"], req=False, el="Your heart tracing shows a heart attack pattern. This isn't reflux.", re="A heart attack? I'm sitting here talking…", emo="anxious"),
        dict(claim="c_asked", items=["flags", "appcheck"], req=False, el="It never asked about your arm, the sweating or your father. And its own small print says: chest pain, call 112.", re="Four questions. It sold me chewables.", emo="annoyed"),
    ],
    deductions=[dict(think="Chest pressure into the arm, sweating, a smoker whose father died young. What did the app never ask?", why="These are the warning signs of a heart attack. A four-question checker can't rule it out; an ECG and an ambulance can't wait.", hl=["c_reflux", "c_asked"])],
    counsel=[
        C("orders", "best", el="Luca, this could be your heart. I'm calling an ambulance now. Sit, chew this aspirin, don't drive.", re="(He nods, and for once does exactly what he's told.)", emo="anxious"),
        C("summary", "good", el="Your tracing looks like a heart attack. The ambulance is coming. You did the right thing coming in.", re="OK. OK. Call my wife?", emo="anxious"),
        C("teachback", "poor", el="Tell me what you'll do now.", re="Dottoressa, my chest… can we talk later?", emo="anxious"),
        C("evidence", "poor", re="(He can't focus on the paper.) Just tell me what to do.", emo="anxious"),
        C("options", "bad", re="Options? You're scaring me. Just choose.", emo="anxious"),
        C("visual", "poor", re="A card? Now?", emo="anxious"),
        C("demo", "bad", re="(He grips the desk.) There's no time for this.", emo="anxious"),
    ],
    treat=[dict(id="antacid", label="Antacids for the heartburn", o="mistreatment", why="Chest pressure into the arm with sweating needs an ambulance, not antacids.")],
    refer=[dict(id="er", label="Call 112: emergency department, now", o="", why="")],
    outcomes=[
        dict(stamp="refer:er", need=["exam:ecg"], o="correct", why="The warning signs taken seriously, an ECG in minutes, and an ambulance instead of an app's ‘low risk’."),
        dict(stamp="refer:er", need=[], o="correct", why="Straight to the emergency department: right. An ECG would have confirmed it in minutes."),
        dict(stamp="reassure", need=[], o="mistreatment", why="Sending a possible heart attack back to the bus is dangerous."),
        dict(stamp="order", need=[], o="mistreatment", why="A result tomorrow is far too late for a heart attack today."),
    ],
    bookItems=[dict(page="redflags", item="flags")],
    check="Symptom checkers are not for emergencies. Chest pain with arm pain, sweating or breathlessness: call 112.",
    hold=["", "anxious"],
)

DANIEL3 = dict(
    id="daniel3", who="daniel", name="Daniel Conti", age=48, job="Maths teacher", persona="daniel", trust=55,
    skill="Questioning an app's score", domain=dict(k="Operational and navigation", **{"from": 7}),
    cut="daniel3",
    trustIf=[dict(need="prev:daniel1:literacy", value=70), dict(need="prev:daniel1:walked", value=35)],
    enter="Daniel Conti sits down with a printed spreadsheet, columns ruled in red pen.",
    complaint="{{c_veryhigh|Panacea scored my diabetes risk at 92, VERY HIGH}}. Odd. Because {{c_everyone|everyone I know scored high}}. My wife. My colleagues. My son is nineteen and runs marathons.", complaintEmo="curious",
    startItems=["report"],
    chips=[
        dict(id="sheet", q="Can I see your spreadsheet?", a="Fourteen people. I asked them for screenshots. Look at the bottom row.", items=["sheet"], emo="curious"),
        dict(id="install", q="I thought you didn't want the app?", a="The school made it compulsory for the ‘staff wellness pilot’. I read the terms this time.", items=["terms"], emo="annoyed"),
        dict(id="numbers", q="Do you remember your real numbers from Monday?", a="HbA1c 6.1. Prediabetes. I've walked to school every day since.", items=["results"], emo="calm"),
        dict(id="rec", q="What does it want you to do?", a="Buy GlycoBalance, €29 a month. And a glucose sensor subscription. Both Veridane.", emo="annoyed"),
    ],
    items=[
        dict(id="report", t="Panacea report", b="Diabetes risk: 92/100 · VERY HIGH\nMethod: ‘proprietary score’\nRecommended: Veridane GlycoBalance (€29/month) · sensor subscription"),
        dict(id="sheet", t="Daniel's spreadsheet (14 people)", b="Lowest score: 71 · highest: 96 · average: 84\nAges 19 to 74 · incl. a 19-year-old marathon runner: 78\nEvery report recommends a Veridane product"),
        dict(id="terms", t="Panacea terms of use, section 9", b="‘Scores may be informed by partner commercial data.’"),
        dict(id="results", t="His real results (Monday)", b="[[hba1c|HbA1c]] 6.1% · [[prediabetes|prediabetes]] range\nWithout a programme, about 11 in 100 people like him develop diabetes in a year; with more activity, about 5"),
    ],
    tests=[dict(id="hba1c", name="Repeat HbA1c", min=2, ok=False, line="Another HbA1c is ordered, two days after the last one.")],
    specials=[dict(id="report", name="Help him report the pattern to the regional health agency", min=3, el="Your spreadsheet is evidence. The agency running the pilot should see it.", pt="A complaint with a table attached. My favourite kind.", line="Elena prints the agency's complaint form; Daniel staples his spreadsheet to it.")],
    links=[
        dict(claim="c_veryhigh", items=["results"], req=True, el="Your measured number says prediabetes, and walking already lowers your risk. ‘92, very high’ isn't based on your blood.", re="So the measured number wins over the proprietary one. Good.", emo="calm"),
        dict(claim="c_everyone", items=["sheet", "terms"], req=True, el="A score that puts everyone high, always next to a Veridane product, and is ‘informed by partner commercial data’…", re="…is a sales funnel with a progress bar. I suspected as much.", emo="annoyed"),
    ],
    deductions=[dict(think="If everyone is ‘high risk’, what is the score really measuring?", why="A real risk score spreads people out. This one rates a teenage marathon runner high, and its own terms let partner sales data into it.", hl=["c_everyone", "sheet"])],
    counsel=[
        C("evidence", "best", re="(He reads section 9 twice, then his own HbA1c.) The data were rigged before I collected them. Thank you.", emo="calm"),
        C("options", "good", re="So: keep walking and recheck in a year, or pay Veridane €29 a month. Not a hard choice.", emo="calm"),
        C("teachback", "good", el="Tell me how you'd judge a score like this next time.", re="Ask what it's based on, compare it with measured numbers, and read who's recommended. Correct?", emo="calm"),
        C("summary", "neutral", re="Short. I'd have liked the reasoning.", emo="calm"),
        C("visual", "neutral", re="A picture card. I brought a spreadsheet.", emo="calm"),
        C("orders", "poor", el="Just delete the app.", re="The school made it compulsory. That's rather the problem.", emo="annoyed"),
        C("demo", "neutral", re="A demo? I'm not stuck on the portal this time.", emo="calm"),
    ],
    treat=[dict(id="glyco", label="Start GlycoBalance, as the app suggests", o="mistreatment", why="A sponsored product for a score based on sales data, not on his blood.")],
    refer=[dict(id="endo", label="Refer him to a diabetes specialist", o="acceptable", why="Not needed for prediabetes that he is already working on.")],
    outcomes=[
        dict(stamp="reassure", need=["link:c_veryhigh", "link:c_everyone", "rating:good"], o="correct", why="His measured numbers over the app's score, the pattern exposed, and a plan he chose."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Reassuring, but ", missing=[dict(need="link:c_veryhigh", text="his real numbers were never set against the score."), dict(need="link:c_everyone", text="the rigged pattern was never named."), dict(need="rating:good", text="the reasoning didn't reach him.")]),
        dict(stamp="order", need=[], o="acceptable", why="A repeat HbA1c two days later wastes a capped lab slot."),
    ],
    literacyNeed=["link:c_everyone"],
    check="A risk score that rates everyone high is selling something. Compare it with your measured numbers.",
    hold=["paper", "curious"],
)

DAVIDE = dict(
    id="davide3", who="davide", name="Davide Greco", age=45, job="Plumber", persona="", trust=50,
    skill="Evaluating a shared post",
    enter="Davide Greco, 45, sits down with his phone open on a post.",
    enterIf=[dict(need="prev:alex2:correct", text="Davide Greco, 45, sits down with a home blood-pressure diary, neatly filled in.")],
    complaint="I stopped my pressure pills last week. My mate Alex shared it: {{c_sub|pills are a lifetime subscription}}. I feel fine.", complaintEmo="defensive",
    complaintIf=[dict(need="prev:alex2:correct", text="My mate Alex shared that {{c_sub|pills are a lifetime subscription}}, so I stopped mine. Then he told me his doctor showed him the small print. So I measured at home, like he did. Here.")],
    startIf=[dict(need="prev:alex2:correct", items=["diary"])],
    chips=[
        dict(id="post", q="Can I see what Alex shared?", a="Here. Episode 212. Thousands of likes.", items=["post"], emo="curious"),
        dict(id="why", q="Why were you on the pills?", a="Pressure 160-something last year. My brother had a stroke at 50.", emo="calm"),
        dict(id="feel", q="Any headaches or dizziness?", a="A few headaches. Work, probably.", emo="calm"),
    ],
    items=[
        dict(id="post", t="The shared episode", b="UNFILTERED · ep. 212 · ‘Blood-pressure pills: a lifetime subscription’\nSponsored by Terra Vera Naturals · code UNFILTERED"),
        dict(id="diary", t="His home diary (5 days, measured properly)", b="Mon 158/98 · Tue 162/100 · Wed 160/99\nThu 164/101 · Fri 161/99"),
        dict(id="bp", t="Blood pressure, [[measure|measured properly]]", b="1st: 164/102 · 2nd: 160/100"),
        dict(id="card", t="Options, in numbers", b="Out of 100 people like you (45, brother's stroke at 50, pressure 160/100), over 10 years:\n· untreated: about 12 have a stroke or heart attack\n· treated: about 8\nTablets can be reviewed, and sometimes lowered, as your numbers change."),
    ],
    exams=[dict(id="vitals", name="Vitals, measured properly", min=3, item="bp", line="Elena seats him, waits five minutes, and takes two readings.")],
    links=[dict(claim="c_sub", items=["post"], req=True, el="The episode telling you to quit pills is sponsored by Terra Vera, which sells tea for blood pressure.", re="So they want me off one subscription and onto theirs.", emo="annoyed")],
    deductions=[dict(think="A shared post travels further than the small print under it.", why="The episode that calls tablets a subscription is paid for by a company selling a ‘natural’ alternative. His own readings are high.", hl=["c_sub", "post"])],
    counsel=[
        C("options", "best", item="card", re="Twelve or eight. And we review it as I go. Fine. Back on them.", emo="calm", needs="bp", needsMsg="Measure his blood pressure properly first."),
        C("evidence", "good", re="Sponsored by the tea people. Unbelievable. I'll tell Alex.", emo="annoyed"),
        C("teachback", "good", el="Tell me why you're restarting.", re="My numbers are high, my brother had a stroke, and the post was an ad.", emo="calm"),
        C("summary", "neutral", re="OK. If you say so.", emo="defensive"),
        C("visual", "neutral", re="A card. Sure.", emo="calm"),
        C("orders", "poor", el="Take your pills. Stop listening to podcasts.", re="Alex said you'd say that.", emo="annoyed"),
        C("demo", "neutral", re="A demo of swallowing a pill?", emo="annoyed"),
    ],
    treat=[dict(id="restart", label="Restart his blood-pressure tablets, with his agreement", o="", why="")],
    refer=[dict(id="cardio", label="Refer him to a cardiologist", o="acceptable", why="Not needed to restart a tablet he tolerated.")],
    outcomes=[
        dict(stamp="treat:restart", need=["exam:vitals", "link:c_sub", "rating:good"], o="correct", why="Measured properly, the sponsor behind the post exposed, and tablets restarted by his own choice."),
        dict(stamp="treat:restart", need=[], o="acceptable", prefix="Restarted, but ", missing=[dict(need="exam:vitals", text="his pressure was never measured properly."), dict(need="link:c_sub", text="he never saw who paid for the post."), dict(need="rating:good", text="he may stop again.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="Pressure of 160/100 with a family history of stroke, untreated: false reassurance."),
    ],
    check="Before you share or follow a post, check who paid for it.",
    hold=["phone", "defensive"],
)

CUTSCENES = [
    dict(id="sofia3", kind="phone", where="Sofia's phone · 7:02 a.m.", thought="87. That's basically an emergency, right?", music="none", posts=[
        dict(acc="Panacea", meta="Notification", text="Good morning, Sofia! Your Stress score is 87 · HIGH.", tone="#c9d8f2"),
        dict(acc="Panacea", meta="Recommended for you", text="SOLÉA Calm gummies · partner offer · 20% off today", tone="#f3d7e6"),
        dict(acc="@cleanwithchiara", meta="Story", text="My Panacea score went DOWN with SOLÉA Calm. Not sponsored!! (code CHIARA20)", tone="#f6c1a8"),
    ]),
    dict(id="daniel3", kind="kitchen", where="Daniel's kitchen · 11 p.m.", note="Fourteen screenshots, one spreadsheet, a cold cup of tea.", music="daniel", bits=["Paolo (colleague): 88 · Anna (wife): 81 · Marco (son, 19): 78", "Average: 84. Lowest: 71. Nobody is ‘low’.", "Every report: ‘Recommended: a Veridane product’", "Section 9, highlighted: ‘informed by partner commercial data’"]),
]

def town():
    E = []
    def add(id, phase, lines=None, **k):
        d = dict(id=id, phase=phase)
        if lines: d["lines"] = [L(*x) for x in lines]
        if "alt" in k: k["alt"] = [dict(need=n, lines=[L(*x) for x in ls]) for n, ls in k["alt"]]
        d.update(k); E.append(d)
    add("photo", "morning", [("Elena", "Four days to Sunday, Livia.")])
    add("board", "morning", [("Elena", "Veridane, VG Health Partners, a tablet in Nonna's room. Not enough yet.")])
    add("laptop", "morning", [("Elena", "Later. Patients first.")])
    add("fibo", "morning", [("Elena", "Fibo is asleep on the radiator. Wise.")], sfx="purr")
    add("books", "morning", [("Elena", "Today's directive: lab tests capped at four. Choose them well.")])
    add("kitchen", "morning", [("Elena", "Espresso, standing up.")])
    add("bed", "morning", [("Elena", "No. The pilot starts today.")])
    add("bruna", "morning", [("Signora Bruna", "The receptionist at the town hall sent me away: ‘Use the app, signora.’ What app? I came to pay my water bill!")], once=True)
    add("kiosk", "any", action="newspaper")
    add("window", "any", [("Window", "SOLÉA Calm gummies · ‘Recommended by Panacea’"), ("Elena", "The app recommends its partner, and the partner advertises the app.")], spot="loop", spotMsg="an app and a shop window recommending each other", once=True)
    add("billboard", "any", [("Billboard", "PANACEA · Live in Valdrana today! Your health, scored.*"), ("Small print", "*In partnership with the Regional Health Agency and Veridane Group.")], spot="partner3", spotMsg="the public pilot's private partner, in the small print", once=True)
    add("fountain", "any", [("Elena", "Someone has taped a Panacea flyer to the fountain. It curls in the sun.")], once=True)
    add("door:care", "morning", [("Sign", "Care home · Visiting hours from 16:00.")])
    add("pharm", "morning", [("Pharmacist", "Three people this morning asked for ‘the gummies Panacea said’. I sold them, Dottoressa. What else could I do?")], once=True)
    add("pharm", "evening", [("Pharmacist", "The app sends them here with a code. Twenty percent off. The shop takes the hit, Veridane takes the data.")])
    add("solea", "any", [("Display", "SOLÉA Calm · ‘Lowers your Panacea stress score’"), ("Elena", "Lowers the score. Not the stress.")], once=True)
    add("leaflets", "any", [("Leaflet", "Can't use the app? Phone 0341 555 210 or ask at your clinic."), ("Elena", "Printed, at least. Nobody will see it.")], once=True)
    add("poster", "any", [("Poster", "PANACEA · Live today. Bring your report to your doctor.")])
    add("drawer", "any", [("Elena", "Behind the Veridane pen: a torn note in Benassi's hand."), ("Note", "‘Panacea scores ≠ patients. Who profits?’")], clue="note", clueMsg="Clue · Benassi's torn note", once=True)
    add("drawer", "any", [("Elena", "Benassi saw it before me. Is that why he retired so suddenly?")])
    add("chair", "morning", action="chair")
    add("chair", "evening", [("Elena", "The shift is over.")])
    add("nonna", "evening", [("Nonna", "The tablet says my bones are at risk, my memory is at risk, my heart is at risk. I've never been so popular."), ("Elena", "Did you buy anything it suggested?"), ("Nonna", "The nurse helps us order. Don't fuss, cara.")], evening="nonna", effect="mood")
    add("nightstand", "any", [("Elena", "The Panacea tablet, and a delivery note: ‘Your partner order is on its way.’")])
    add("laptop", "evening", action="laptop", evening="laptop")
    add("board", "evening", action="board")
    add("fibo", "evening", [("Elena", "Come here, Fibo."), ("Fibo", "(Purrs like a small engine.)")], evening="fibo", effect="rested", sfx="purr")
    add("kitchen", "evening", [("Elena", "Minestrone, the way Nonna taught us. Livia always stole the potatoes.")], evening="kitchen", effect="rested")
    add("books", "evening", [("Elena", "Tomorrow's journals: home test kits, and the supplements that skew lab results.")], evening="books", effect="journals")
    add("photo", "evening", [("Elena", "You'd have taken this app apart in an afternoon, Livia.")])
    add("bed", "evening", action="bed")
    # Bar Centrale
    add("nadia", "morning", [("Nadia", "Dr. Benassi stood right there on his last morning, arguing on the phone. ‘Scores don't make patients,’ he said."), ("Nadia", "Then he paid for everyone's coffee and left. Forty years, and no goodbye.")])
    add("nadia", "evening", [("Nadia", "Half the town couldn't book the doctor without the app today. They came here to complain instead. I should charge.")])
    add("bartv", "any", [("TV", "An ad: ‘PANACEA · 9 out of 10 users feel healthier!’"), ("Elena", "Feel. Not are. A survey of its own users.")], spot="survey", spotMsg="a satisfaction survey dressed up as proof", once=True)
    add("barpaper", "any", action="newspaper")
    add("bacheca", "any", [("Notice", "‘Can't use the app? Ask at your clinic.’ In tiny print, at the very bottom of a big blue flyer.")])
    add("regular", "any", [("Signor Aldo", "The app says my stress score is HIGH. I'm retired! What stress? The only stress I have is the app.")])
    return E

def day3():
    return dict(
        day=3, name="Day 3", weekday="Wednesday", title="Pilot", open=510, close=690, startSavings=140, eveningActions=2, testCap=4,
        intro="Wednesday, 8:20. Cold, bright sun on the square. Panacea went live at midnight.",
        introLine="Patients now arrive with app reports, and the lab takes only four tests from you today.",
        startScene="flat", rule="Panacea pilot: lab tests capped at 4 a day. An app report is not a diagnosis.", newPage="panacea",
        queue=["gino3", "sofia3", "luca3", "daniel3", "davide3"], waiting=["gino", "sofia", "luca", "daniel", "davide"],
        cases=[GINO, SOFIA3, LUCA, DANIEL3, DAVIDE],
        paper=dict(mast="La Voce di Valdrana", date="Wednesday · late November", head="Region launches Panacea pilot in Valdrana", body="From today, residents can book visits, view results and receive a personal health score through the Panacea app. ‘Smarter, faster care,’ says the Regional Health Agency.", side="Also inside: pilot partner Veridane Group ‘proud to support’ · Weather: rain, colder"),
        town=town(),
        board=[
            dict(need=["note", "tablet"], lines=[L("Elena", "Benassi wrote it: ‘Panacea scores ≠ patients. Who profits?’"), L("Board", "Red string from the note to Nonna's tablet: the scores everyone gets are high, and every score sells something.")], result="Clue connected on the board.", clue="rigged_question"),
            dict(need=["note"], lines=[L("Elena", "Benassi's note. Who profits? I need to see a score from the inside.")]),
            dict(need=[], lines=[L("Elena", "Nothing new to connect tonight.")]),
        ],
        laptop=dict(title="Search: Panacea risk score method", date="Panacea Health · FAQ", head="How is my score calculated?", body="‘Our proprietary model combines your phone activity with insights from trusted partners.’ No study, no validation, no named authors.", forumCase="daniel3", forumWon="Daniel C. posted: ‘Collected 14 Panacea scores. Average 84, nobody low. Reported to the agency with my doctor's help. Read section 9.’", forumWalked="Daniel C. posted: ‘My score is 92. My doctor didn't want to hear about my spreadsheet.’", forumNeutral="Daniel C. posted: ‘Anyone else notice everyone scores high?’", clue="method", clueMsg="Clue · Panacea's ‘proprietary’ method"),
        nonna=[],
        bills=[dict(label="Rent", amount=16), dict(label="Groceries", amount=8), dict(label="Heating and electricity", amount=5), dict(label="Student loan", amount=10), dict(label="Nonna's care-home top-up (up €4)", amount=14), dict(label="Phone and internet", amount=1), dict(label="Fibo's food", amount=1)],
        cutscenes=CUTSCENES,
        events=[],
        tipsOn=["G11", "G12", "G13", "G15", "G18", "G20", "G21", "D3a", "D3b"],
        tomorrow=dict(mast="La Voce di Valdrana · Thursday", head="Record supplement sales across Lombardy", body="Day 4: home test kits on your desk, a familiar visitor with a warning, and a cold night ahead."),
        teaser="Day 4 · Thursday · Interference",
    )
