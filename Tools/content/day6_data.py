# Day 6, Saturday: "The offer" - smartwatches are not medicine, antibiotics are never shared, more is not faster;
# Marco's €5,000 at closing, an audit over the shift, and a livestream where the Veridane CEO taps the sisters' rhythm
from common_data import L

def C(approach, r, **k):
    d = dict(approach=approach, r=r); d.update(k); return d

CARLA = dict(
    # A new patient: the smartwatch that "said" her heart was perfect
    id="carla6", who="carla", name="Carla Fumagalli", age=66, job="Retired bank clerk", persona="", trust=55,
    skill="A smartwatch is not a medical test",
    enter="Carla Fumagalli, 66, sits down and turns her wrist so you see the watch face first.",
    complaint="My watch says {{c_watch|my heart is perfect: heart score 98, excellent}}. So {{c_stop|I stopped my pressure pills two weeks ago, I don't need them any more}}. I only came because my daughter nagged.", complaintEmo="calm",
    chips=[
        dict(id="what", q="What does the watch measure, exactly?", a="My pulse, my steps, my sleep. It gives me a heart score every morning. Panacea gave me the watch free when I signed up.", items=["watch"], emo="calm"),
        dict(id="when", q="When did you last take your pressure tablets?", a="Two weeks ago. Amlodipine, five milligrams. The box is in the kitchen drawer, as a souvenir.", emo="calm"),
        dict(id="symptoms", q="Any headaches, dizziness, or trouble with your eyes?", a="A heavy head in the mornings this week. I thought it was the weather.", emo="anxious", trust=3),
        dict(id="cuff", q="Have you checked your pressure with a cuff since you stopped?", a="Why would I? The watch checks my heart every morning.", emo="defensive"),
    ],
    items=[
        dict(id="watch", t="Smartwatch: Panacea Heart score", b="‘Heart score 98 · Excellent’ · resting pulse 64\nMeasures: pulse, steps, sleep\n[[smallprint|Small print]]: ‘Not a medical device. Does not measure blood pressure. Not for diagnosis.’"),
        dict(id="bp", t="Blood pressure, measured properly", b="Two cuff readings after 5 minutes' rest: 172/98 and 168/96\nPulse 66, regular\n[[bp|High]], off treatment"),
        dict(id="card", t="Visual card: what a watch can and can't tell you", b="Can: count steps, track your pulse, flag some irregular rhythms\nCan't: measure this blood pressure, decide your medicines\nSo: keep the tablets, check with a cuff, bring the numbers"),
    ],
    exams=[dict(id="bp", name="Blood pressure with a cuff (two readings)", min=4, item="bp", line="Elena wraps the cuff on Carla's bare arm, waits five minutes, and takes two readings.")],
    tests=[dict(id="ecg", name="ECG, just in case", min=2, ok=False, line="An ECG is booked.")],
    links=[
        dict(claim="c_watch", items=["watch"], req=True, el="Read its own small print: it doesn't measure blood pressure at all. A heart score from your pulse and your steps says nothing about your pressure.", re="‘Not a medical device’… And I believed the 98.", emo="anxious"),
        dict(claim="c_stop", items=["bp"], req=True, el="172 over 98, twice. That's two weeks without the tablets. The watch couldn't see it.", re="One hundred and seventy-two? And it said excellent.", emo="anxious"),
    ],
    deductions=[dict(think="A heart score of 98. But what does this watch actually measure?", why="Consumer smartwatches track pulse, steps and sleep. This one cannot measure blood pressure, and its score is not a diagnosis. Without the tablets, pressure climbs without symptoms.", hl=["c_watch", "watch"])],
    counsel=[
        C("evidence", "best", el="Here are your two cuff readings next to the watch's score. One measures your pressure, the other doesn't. The tablets were working.", re="Numbers I understand. Thirty-five years in a bank. The watch was selling me a feeling.", emo="relieved"),
        C("options", "good", el="Restart the tablet today and check your pressure with a cuff for a week, or wait and risk a stroke. Side by side, it isn't close.", re="Restart, then. And a cuff, not a watch.", emo="calm"),
        C("visual", "good", item="card", re="Can, can't, so. It goes on the fridge, under the charger.", emo="relieved"),
        C("teachback", "good", el="Tell me what you'll do when the watch says ‘excellent’ tomorrow.", re="Take my tablet anyway, and believe the cuff.", emo="calm"),
        C("summary", "neutral", el="The watch can't measure pressure. Restart the tablets.", re="If you say so.", emo="calm"),
        C("orders", "poor", el="Restart your tablets. Doctor's orders.", re="My daughter says that too. Then the watch says the opposite.", emo="defensive"),
        C("demo", "neutral", re="I know how to swallow a tablet, Dottoressa.", emo="calm"),
    ],
    treat=[
        dict(id="restart", label="Restart amlodipine today; a week of home cuff readings, then back with the numbers", o="", why=""),
        dict(id="watch", label="Let her follow the watch: it's her choice", o="mistreatment", why="Her pressure is 172/98 off treatment. A watch that can't measure pressure is no reason to stop."),
    ],
    refer=[dict(id="cardio", label="Cardiology, routine appointment", o="acceptable", why="Not wrong, but she needs her tablet restarted today, not a waiting list.")],
    outcomes=[
        dict(stamp="treat:restart", need=["exam:bp", "link:c_watch", "rating:good"], o="correct", why="Pressure measured properly, the watch's limits shown from its own small print, and the tablet restarted with a plan she understands."),
        dict(stamp="treat:restart", need=[], o="acceptable", prefix="Tablet restarted, but ", missing=[dict(need="exam:bp", text="you never measured her pressure."), dict(need="link:c_watch", text="she still trusts the watch more than the cuff."), dict(need="rating:good", text="she doesn't understand why.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="She goes home at 172/98 without her tablets, trusting a score that can't see blood pressure."),
    ],
    bookItems=[dict(page="devices", item="card")],
    check="A smartwatch can count steps and track your pulse. It can't measure blood pressure or decide your medicines.",
    hold=["", "calm"],
)

DANIEL6 = dict(
    id="daniel6", who="daniel", name="Daniel Conti", age=48, job="Maths teacher", persona="daniel", trust=65,
    skill="Navigation: where to report a problem", domain=dict(k="Operational and navigation", **{"from": 8}),
    cut="daniel6",
    trustIf=[dict(need="prev:daniel3:literacy", value=80), dict(need="prev:daniel3:walked", value=40)],
    enter="Daniel Conti sits down and lays a printed table on the desk, columns ruled in pencil.",
    complaint="Good morning. Two items. First, my results. Second: {{c_rule|Panacea adds twenty points to your risk unless you buy Veridane}}. I tested it three times. {{c_post|So tonight I post it on every forum I know. That is the only way anyone listens.}} Correct?", complaintEmo="curious",
    complaintIf=[dict(need="prev:daniel3:literacy", text="Good morning. You told me to compare the score with my own numbers. I went further. {{c_rule|Panacea adds twenty points to your risk unless you buy Veridane}}. Three tests. {{c_post|Tonight I post it on every forum I know. That is the only way anyone listens.}} Correct?")],
    chips=[
        dict(id="results", q="First things first: how are your numbers?", a="HbA1c 5.9, down from 6.1. Walking to school, no second bread roll. A table, of course.", items=["results"], emo="relieved", trust=3),
        dict(id="method", q="How did you test the rule?", a="Three accounts, identical answers. The only difference: purchases. No purchase, score 92. One purchase, 72. Three purchases, 61. Twenty points, minus the shopping.", items=["rule"], emo="curious", clue="rule20", clueMsg="Clue · Daniel's proof: Panacea's ‘+20 unless you buy’ rule"),
        dict(id="told", q="Who have you told so far?", a="My wife. My cat. And now you. I do not know where one reports an algorithm.", items=["route"], emo="calm"),
        dict(id="keep", q="Have you kept the evidence?", a="Screenshots, dated. And the three accounts, still open. Should I delete them?", emo="anxious"),
    ],
    items=[
        dict(id="results", t="Daniel's results", b="[[hba1c|HbA1c]] 5.9% (was 6.1% in November) · weight −2 kg\nStill [[prediabetes|prediabetes]], improving without medicine"),
        dict(id="rule", t="Daniel's table: the Panacea rule", b="Same answers, three accounts\nNo Veridane purchase: risk 92 · one purchase: 72 · three: 61\n‘The score falls by about 20 when you buy. Nothing medical changed.’"),
        dict(id="route", t="Where to report a health app", b="1 · The Regional Health Agency's pilot complaint form: you get a reference number\n2 · The data protection authority (Garante): complaints about how health data is used\n3 · Keep the dated screenshots and the accounts: they are the evidence\n4 · Post publicly afterwards, if you like, with the reference number"),
    ],
    links=[
        dict(claim="c_post", items=["route"], req=True, el="Post it if you like. But first send it where someone has to answer: the Agency's complaint form, and the privacy authority. Keep the screenshots. A forum post can be deleted; a reference number can't.", re="An official route, with a reference number. I like reference numbers.", emo="relieved"),
    ],
    deductions=[dict(think="He's right about the rule. Is a forum the best place to prove it?", why="A complaint to the regulator creates a record that must be answered, and protects the evidence. Public posts can be deleted, or answered with lawyers. Do both, in that order.", hl=["c_post"])],
    counsel=[
        C("options", "best", needs="route", needsMsg="Show him where he can report it first (ask about the evidence, or open the Handbook).", el="Option one: forums tonight. Option two: the Agency's form and the privacy authority on Monday, with your table, then the forums. Side by side.", re="Option two, then one. Ordered by what survives. Correct.", emo="relieved"),
        C("evidence", "good", el="Your table is good science: same inputs, one variable, three runs. That's exactly what a regulator needs.", re="Good science. I may frame that sentence.", emo="relieved"),
        C("demo", "good", el="Let's open the complaint form together. Here: attach the table, the screenshots, and the dates.", re="Attached. Reference number 2026/1187. That took four minutes.", emo="relieved"),
        C("teachback", "good", el="Tell me the order you'll do things in.", re="Agency form, privacy authority, keep the accounts, then post with the reference. Correct?", emo="calm"),
        C("summary", "neutral", el="Report it officially first, then post.", re="Officially where? You see my problem.", emo="calm"),
        C("visual", "neutral", re="A card is pleasant. A table would be better.", emo="calm"),
        C("orders", "bad", el="Don't post anything. Leave it to us.", re="‘Leave it to us.’ That is what the app says too.", emo="annoyed"),
    ],
    treat=[
        dict(id="plan", label="Keep the lifestyle plan, HbA1c again in six months, and report the rule the official way", o="", why=""),
        dict(id="metformin", label="Start metformin now, to be safe", o="acceptable", why="Not needed: his numbers are improving without it."),
    ],
    refer=[],
    outcomes=[
        dict(stamp="treat:plan", need=["chip:results", "link:c_post", "rating:good"], o="correct", why="His improving numbers confirmed, and his proof sent where it must be answered, before the forums."),
        dict(stamp="treat:plan", need=[], o="acceptable", prefix="A good plan, but ", missing=[dict(need="chip:results", text="you never looked at his own results."), dict(need="link:c_post", text="his proof may vanish in a forum thread."), dict(need="rating:good", text="he doesn't know the steps.")]),
        dict(stamp="reassure", need=["link:c_post", "rating:good"], o="correct", why="His proof goes to the Agency with a reference number; his own numbers are on track."),
        dict(stamp="reassure", need=[], o="acceptable", why="Kind words, but his evidence goes straight to a forum thread."),
    ],
    literacyNeed=["link:c_post"],
    bookItems=[dict(page="portals", item="route")],
    check="Found something wrong with a health app? Report it where someone must answer (the regional agency, the privacy authority), keep the evidence, then go public.",
    hold=["paper", "curious"],
)

GIORGIO6 = dict(
    id="giorgio6", who="giorgio", name="Giorgio Bassi", age=31, job="Mechanic", persona="", trust=50,
    skill="Never share antibiotics",
    trustIf=[dict(need="prev:giorgio2:correct", value=68)],
    enter="Giorgio Bassi sits down scratching his forearms. Red blotches climb from his wrists to his sleeves.",
    complaint="Cough since Monday, so I took the antibiotics my cousin had left over. {{c_same|Antibiotics are antibiotics, his are the same as anyone's}}. Now this rash. {{c_finish|But I should finish the box anyway, so the bacteria don't get stronger, right?}}", complaintEmo="annoyed",
    complaintIf=[dict(need="prev:giorgio2:correct", text="You said antibiotics don't fix viruses. I remembered! Mostly. The cough wouldn't stop, and my cousin had some left over. {{c_same|Antibiotics are antibiotics, right?}} Now this rash. {{c_finish|But I should finish the box anyway, so the bacteria don't get stronger?}}")],
    chips=[
        dict(id="box", q="Show me the box.", a="Here. Matteo's. He had a tooth thing in the summer.", items=["box"], emo="calm"),
        dict(id="when", q="When did the rash start?", a="Last night, after the fourth tablet. It itches like crazy.", emo="annoyed"),
        dict(id="swelling", q="Any swelling of your lips or tongue, or trouble breathing?", a="No. Just the itching. Should there be?", emo="anxious", trust=3),
        dict(id="cough", q="And the cough itself?", a="Better since Thursday. Runny nose, no fever. My kid had the same.", emo="calm"),
    ],
    items=[
        dict(id="box", t="The leftover box", b="Amoxicillin 1 g · prescribed to: Matteo Bassi · expired 08/2025\n9 of 14 tablets left\nTaken by Giorgio: 4 tablets since Thursday"),
        dict(id="exam", t="Skin and vitals", b="Raised, itchy wheals ([[hives|hives]]) on arms and trunk · lips and tongue normal\nChest clear · pulse 84 · BP 128/80 · oxygen 98%\nNo signs of a severe allergic reaction"),
        dict(id="card", t="Visual card: a rash on an antibiotic", b="1 · Stop it. Don't finish the box.\n2 · An antihistamine for the itch\n3 · Swollen lips or tongue, or trouble breathing: call 112\n4 · Tell every doctor: possible amoxicillin allergy"),
    ],
    exams=[dict(id="exam", name="Skin and vitals", min=4, item="exam", line="Elena checks the rash, his lips, tongue and chest, and clips the oxygen meter on his finger.")],
    tests=[dict(id="allergy", name="Allergy test today", min=2, ok=False, line="An allergy test is requested.")],
    links=[
        dict(claim="c_same", items=["box"], req=True, el="Look at the name and the date: Matteo's antibiotic, expired, chosen for his tooth, not your cough. Antibiotics aren't interchangeable, and they're never shared.", re="Expired too? He said they were fine.", emo="annoyed"),
        dict(claim="c_finish", items=["exam"], req=True, el="‘Finish the course’ is for an antibiotic you need. This rash is your body reacting to this one. You stop now.", re="Stop? OK. Stopping.", emo="relieved"),
    ],
    deductions=[dict(think="Finish the course, or stop at the first rash?", why="‘Finish the course’ applies to an antibiotic prescribed for a confirmed bacterial infection. A new rash during an antibiotic can be an allergy: stop it, treat the itch, check for signs of a severe reaction, and record it.", hl=["c_finish", "exam"])],
    counsel=[
        C("visual", "best", item="card", re="Stop, antihistamine, 112 if my lips swell, tell every doctor. Four lines. Like a service checklist.", emo="relieved"),
        C("summary", "good", el="Stop the tablets, take an antihistamine, and from now on every doctor hears ‘possible amoxicillin allergy’.", re="Got it. And Matteo gets a talking-to.", emo="calm"),
        C("teachback", "good", el="Tell me what you'd do if your lips started to swell tonight.", re="Call 112. Not my cousin.", emo="calm"),
        C("evidence", "neutral", re="I believe you. I've got two cars on the lift.", emo="annoyed"),
        C("options", "neutral", re="Just tell me what to do, Dottoressa.", emo="calm"),
        C("orders", "neutral", el="Stop the antibiotic. Now.", re="Fine. Stopped.", emo="calm"),
        C("demo", "poor", re="A demo? Of not swallowing a pill?", emo="annoyed"),
    ],
    treat=[
        dict(id="stop", label="Stop the antibiotic, antihistamine for the itch, record a possible amoxicillin allergy, leftovers to the pharmacy", o="", why=""),
        dict(id="finish", label="Finish the box, with an antihistamine for the rash", o="mistreatment", why="A rash on amoxicillin can be an allergy, and the next doses can make it worse. The cough is viral anyway."),
        dict(id="switch", label="Switch to a different antibiotic for the cough", o="mistreatment", why="A cough with a runny nose and no fever is viral: no antibiotic helps. And the rash still needs the amoxicillin stopped."),
    ],
    refer=[
        dict(id="er", label="Emergency department now", o="acceptable", why="Safe, but there's no swelling or breathing trouble: this can be handled here, with clear warning signs."),
        dict(id="allergyclinic", label="Allergy clinic for testing, later", o="acceptable", why="Testing later is right, but today he needs to stop the tablets and treat the itch."),
    ],
    outcomes=[
        dict(stamp="treat:stop", need=["exam:exam", "link:c_finish", "rating:good"], o="correct", why="Severe signs ruled out, the antibiotic stopped, the allergy recorded, and he knows when to call 112."),
        dict(stamp="treat:stop", need=[], o="acceptable", prefix="Stopped, but ", missing=[dict(need="exam:exam", text="you didn't check for swelling or breathing trouble."), dict(need="link:c_finish", text="he still thinks he should finish the box."), dict(need="rating:good", text="he doesn't know when to call 112.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="He goes home and takes tablet number five."),
    ],
    bookItems=[dict(page="devices", item="card")],
    check="Never share or reuse antibiotics. A new rash on an antibiotic: stop it, and tell every doctor you see.",
    hold=["", "annoyed"],
)

NADIA6 = dict(
    # An everyday visit: the barista's thumb
    id="nadia6", who="nadia", name="Nadia Rinaldi", age=29, job="Barista, Bar Centrale", persona="", trust=65,
    skill="Everyday visit: a sore wrist",
    enter="Nadia Rinaldi, 29, from Bar Centrale, sits down holding her right wrist like a cup that might spill.",
    complaint="Six weeks of this. Here, at the base of my thumb, every time I pull the lever. {{c_xray|I need an X-ray, right? Maybe it's broken.}} And {{c_push|I'll just push through until Christmas, it's the busy season}}.", complaintEmo="calm",
    chips=[
        dict(id="fall", q="Did you fall, or hit it?", a="No. Nothing. It just started after the summer rush.", emo="calm"),
        dict(id="work", q="Show me the movement that hurts.", a="Twisting the portafilter in. Lifting the milk jug. Two hundred coffees a day, Saturdays three hundred.", emo="calm"),
        dict(id="night", q="Does it wake you, or tingle in your fingers?", a="No tingling. It aches after closing.", emo="calm"),
        dict(id="news", q="Busy morning at the bar?", a="Your Veridane man was on the phone outside at seven: ‘She'll take it. They all take it.’ I thought you should know.", emo="anxious", trust=4),
    ],
    items=[
        dict(id="exam", t="Wrist exam", b="Tender over the thumb tendons at the wrist · mild swelling\n[[finkelstein|Finkelstein test]]: painful · no bony tenderness · full movement · normal feeling\nLikely De Quervain's: irritated thumb tendons from a repeated grip"),
        dict(id="card", t="Visual card: the barista's thumb", b="1 · A thumb splint for 4 to 6 weeks, at work too\n2 · Anti-inflammatory gel or tablets for a few days\n3 · Change the grip: two hands on the handle, a lighter jug\n4 · Not better in 6 weeks: physio, or an injection"),
    ],
    exams=[dict(id="exam", name="Wrist exam", min=4, item="exam", line="Elena presses along the wrist, then asks Nadia to tuck her thumb into her fist and tilt her hand.")],
    tests=[dict(id="xray", name="Wrist X-ray", min=2, ok=False, line="A wrist X-ray is requested.")],
    links=[
        dict(claim="c_xray", items=["exam"], req=False, el="No fall, no tenderness over the bone: an X-ray wouldn't show tendons. The test that answers it is the one I just did.", re="No X-ray. Good. They make you wait three hours.", emo="relieved"),
        dict(claim="c_push", items=["exam"], req=False, el="Pushing through keeps the tendons inflamed. A splint now, and it settles in weeks, not months.", re="Weeks. I can do weeks.", emo="calm"),
    ],
    deductions=[dict(think="Pain at the base of the thumb from a repeated grip, no fall. Bone, or tendons?", why="Pain over the thumb tendons with a positive Finkelstein test, from repetitive gripping, points to De Quervain's. Without trauma or bony tenderness an X-ray doesn't help; a splint, rest and anti-inflammatories usually do.", hl=["c_xray"])],
    counsel=[
        C("visual", "best", item="card", re="Four lines, like the price list. This goes behind the machine.", emo="relieved"),
        C("demo", "good", el="Grip the handle with both hands, like this. Thumb relaxed, wrist straight.", re="Oh. That doesn't hurt. Why did nobody show me this in ten years?", emo="relieved"),
        C("summary", "good", el="Irritated tendons. A splint for a few weeks, gel for the pain, and a different grip.", re="Splint, gel, grip. Easy.", emo="calm"),
        C("teachback", "good", el="Tell me what you'll change at the machine on Monday.", re="Splint on, two hands, the small jug. Signor Aldo can wait.", emo="calm"),
        C("evidence", "neutral", re="I trust you, Dottoressa. Just tell me how.", emo="calm"),
        C("options", "neutral", re="The busy season doesn't give me options.", emo="calm"),
        C("orders", "neutral", el="Rest it. That's an order.", re="Rest. In December. Funny.", emo="annoyed"),
    ],
    treat=[
        dict(id="splint", label="Thumb splint, anti-inflammatory gel, a two-handed grip; back in six weeks if not better", o="", why=""),
        dict(id="rest", label="Two weeks off work, nothing else", o="acceptable", why="Rest helps, but without a splint and a new grip it comes back the day she returns."),
    ],
    refer=[dict(id="physio", label="Physiotherapy", o="acceptable", why="Useful if it lasts. First a splint and a new grip for a few weeks.")],
    outcomes=[
        dict(stamp="treat:splint", need=["exam:exam", "rating:good"], o="correct", why="Tendons examined, no needless X-ray, and a splint and grip she can use behind the counter on Monday."),
        dict(stamp="treat:splint", need=[], o="acceptable", prefix="A splint, but ", missing=[dict(need="exam:exam", text="you never examined the wrist."), dict(need="rating:good", text="she doesn't know what to change at work.")]),
        dict(stamp="order", need=[], o="acceptable", why="An X-ray can't show a tendon. She waits for an answer she already has."),
        dict(stamp="reassure", need=[], o="acceptable", why="She goes back to the lever with nothing to protect the tendon."),
    ],
    check="Pain at the base of the thumb from a repeated grip: a splint and a lighter grip usually fix it. No fall, no X-ray.",
    hold=["", "calm"],
)

BENASSI6 = dict(
    id="benassi6", who="benassi", name="Aurelio Benassi", age=69, job="Retired doctor", persona="", trust=60,
    skill="More is not faster: overdose risks",
    enter="Dr. Benassi lowers himself into the patient's chair, on the wrong side of his old desk, and laughs at it.",
    complaint="Doctors make the worst patients, Dottoressa. My gout flared on Thursday, so {{c_double|I doubled my colchicine. More is faster.}} Now my stomach is a washing machine. {{c_flare|It's just the flare, it will pass.}}", complaintEmo="calm",
    chips=[
        dict(id="dose", q="Exactly how much have you taken, and since when?", a="Thursday, Friday, today. Two tablets three times a day instead of one. I wrote it for forty years, I know colchicine.", items=["box"], emo="defensive"),
        dict(id="symptoms", q="Diarrhoea, vomiting, any weakness?", a="Diarrhoea since last night, cramps. No vomiting. My legs feel heavy.", emo="anxious"),
        dict(id="kidneys", q="How are your kidneys? Any other medicines?", a="My creatinine was ‘a little high’ two years ago. I never rechecked. The cobbler's children go barefoot.", emo="calm"),
        dict(id="why", q="Why did you really retire, Doctor?", a="Because of that app. Here: I kept a copy of the partner manual from when they asked me to ‘optimise’. Read the page I folded.", items=["upsell"], emo="anxious", trust=5, clue="upsell", clueMsg="Clue · Benassi's copy of Panacea's ‘upsell module’"),
    ],
    items=[
        dict(id="box", t="His colchicine", b="[[colchicine|Colchicine]] 0.5 mg · self-prescribed\nHis dose since Thursday: 1 mg three times a day\nUsual flare dose: 0.5 mg two or three times a day, less with weak kidneys"),
        dict(id="exam", t="Exam and vitals", b="Right big toe red and swollen (gout) · abdomen soft, mildly tender · a little dry\nBP 118/70 · pulse 92 · alert, not vomiting\nEarly colchicine toxicity likely"),
        dict(id="upsell", t="Panacea partner manual, page 14", b="‘Upsell module: users without a partner purchase in 30 days receive a +20 risk adjustment.’\n‘Do not disclose to clinicians.’"),
        dict(id="card", t="Visual card: colchicine", b="1 · Stop it today\n2 · Drink plenty; paracetamol and ice for the toe\n3 · Bloods today: kidneys and blood count\n4 · Vomiting, can't drink, weakness or bleeding: emergency department"),
    ],
    exams=[dict(id="exam", name="Exam and vitals", min=4, item="exam", line="Elena checks the toe, his belly, his pulse and pressure.")],
    tests=[dict(id="bloods", name="Blood tests: kidney function and blood count, today", min=2, ok=True, line="Bloods go to the lab, marked urgent.")],
    links=[
        dict(claim="c_double", items=["box"], req=True, el="Two or three a day is the flare dose, less with your kidneys. You've taken six. The diarrhoea is the first sign of too much.", re="The first sign. I taught that to students. Damn.", emo="anxious"),
        dict(claim="c_flare", items=["exam"], req=False, el="The toe is the flare. The stomach is the colchicine. Two different things.", re="Doctor to doctor: you're right.", emo="calm"),
    ],
    deductions=[dict(think="A gout flare, or the treatment for it?", why="Diarrhoea and cramps are the earliest signs of colchicine toxicity. Doubling the dose, older age and weaker kidneys raise the risk. Stop it, rehydrate, check kidney function and blood count; severe symptoms need hospital.", hl=["c_double", "box"])],
    counsel=[
        C("evidence", "best", el="Doctor to doctor: here's your dose against the label, your kidneys two years ago, and your symptoms. It adds up to too much colchicine.", re="When you put it in a table, even I can't argue.", emo="relieved"),
        C("options", "good", el="Stop it and do bloods today, or carry on and risk your kidneys and your bone marrow.", re="Stop. Obviously. Don't tell anyone at the bar.", emo="calm"),
        C("teachback", "good", el="Tell me when you'd go to the emergency department.", re="Vomiting, can't drink, weakness, any bleeding. I'll even go.", emo="calm"),
        C("visual", "neutral", item="card", re="A card. For me. How the tables turn.", emo="calm"),
        C("summary", "neutral", el="Too much colchicine. Stop it, and bloods today.", re="Hm. Yes.", emo="calm"),
        C("orders", "bad", el="Stop it. Doctor's orders.", re="Orders? To me? I wrote the orders here for forty years.", emo="annoyed"),
        C("demo", "poor", re="You're going to demonstrate a glass of water?", emo="annoyed"),
    ],
    treat=[
        dict(id="stop", label="Stop colchicine, fluids, paracetamol and ice; bloods today; review tomorrow", o="", why=""),
        dict(id="lower", label="Keep going at a lower dose: he knows the drug", o="mistreatment", why="He already has signs of toxicity. Any more colchicine now can damage kidneys and bone marrow."),
        dict(id="ibuprofen", label="Stop colchicine and switch to high-dose ibuprofen", o="acceptable", why="Stopping is right, but ibuprofen on dry, possibly weak kidneys is risky: paracetamol and ice first."),
    ],
    refer=[dict(id="er", label="Emergency department now", o="acceptable", why="Safe, but he can drink and isn't vomiting: stopping, fluids and bloods today are enough, with clear reasons to go in.")],
    outcomes=[
        dict(stamp="treat:stop", need=["link:c_double", "test:bloods", "rating:good"], o="correct", why="The overdose named, the drug stopped, his kidneys checked, and a doctor who now knows when to go to hospital."),
        dict(stamp="treat:stop", need=[], o="acceptable", prefix="Stopped, but ", missing=[dict(need="link:c_double", text="he still thinks more is faster."), dict(need="test:bloods", text="you didn't check his kidneys."), dict(need="rating:good", text="he doesn't know when to go to hospital.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="He goes home and takes the next tablet."),
    ],
    bookItems=[dict(page="devices", item="card")],
    check="More is not faster. Doubling a dose can poison, even when the patient is a doctor: ask exactly how much, and since when.",
    hold=["", "calm"],
)

CUTSCENES = [
    dict(id="daniel6", kind="browser", where="Daniel's kitchen table · Friday, 11 p.m.", note="Two phones, one spreadsheet, a pot of camomile gone cold.", music="none", bits=[
        "Test 1: age 48, same steps, same sleep, no Veridane purchases → diabetes risk 92.",
        "Test 2: identical answers, one €19 Veridane purchase → 72.",
        "Test 3: three purchases → 61. Nothing medical changed. Only the shopping.",
        "Spreadsheet title: ‘Panacea: the rule.’ Saved twice, and printed.",
    ]),
    dict(id="livestream", kind="tv", where="Bar Centrale · the TV above the counter · 19:30", note="Nobody else in the bar notices. Elena's coffee goes cold.", music="none", bits=[
        "VERIDANE LIVE · ‘Valdrana: where it all begins’",
        "L. Arden, 29, a grey coat, no notes: ‘Tomorrow, a whole town gets a second opinion in its pocket.’",
        "A journalist asks about the Agency's audit. She smiles, and her fingers tap the table: tap-tap… tap. Tap-tap… tap.",
        "The knight's move: two squares, then one across. The rhythm Livia tapped on Nonna's kitchen table to say ‘I'm here’.",
        "‘See you tomorrow, Valdrana.’ The stream ends on a blue logo.",
    ]),
]

def town():
    E = []
    def add(id, phase, lines=None, **k):
        d = dict(id=id, phase=phase)
        if lines: d["lines"] = [L(*x) for x in lines]
        if "alt" in k: k["alt"] = [dict(need=n, lines=[L(*x) for x in ls]) for n, ls in k["alt"]]
        d.update(k); E.append(d)
    add("photo", "morning", [("Elena", "Tomorrow you'd be 29, Livia. And someone signs her messages ‘L’.")])
    add("board", "morning", [("Elena", "One company behind every brand. And a message in our code.")], alt=[("clue:one_company", [("Board", "Red string: one company sells both sides of the fight. Its chief executive: L. Arden.")])])
    add("laptop", "morning", [("Elena", "Later. Patients first.")])
    add("fibo", "morning", [("Elena", "Fibo is sunbathing on the windowsill. Snow, then sun: his favourite weather.")], sfx="purr")
    add("books", "morning", [("Elena", "Today's journals: smartwatches, leftover antibiotics, colchicine doses.")])
    add("kitchen", "morning", [("Elena", "Coffee, and the radiator ticking.")], alt=[("flag:cold", [("Elena", "Coffee, and my breath in the kitchen. Four cold nights, Fibo.")])])
    add("bed", "morning", [("Elena", "Up. Saturday.")])
    add("bruna", "morning", [("Signora Bruna", "Blue flags on every lamp-post for tomorrow! They asked to hang a banner on our balcony. For money! I said I'd ask you first."), ("Elena", "Thank you, Signora. Let's not.")], once=True)
    add("kiosk", "any", action="newspaper")
    add("window", "any", [("Window", "SOLÉA Immuno+ · ‘Stronger than antibiotics. No prescription needed.’"), ("Elena", "Zinc and echinacea. Not one bacterium will notice.")], spot="immuno", spotMsg="a supplement that claims to beat antibiotics", once=True)
    add("billboard", "any", [("Billboard", "PANACEA HEALTH DAY · tomorrow in the square · free heart-age checks*"), ("Small print", "*Requires a Panacea account. Results shared with partners."), ("Elena", "A heart age from a watch, paid for with your data.")], spot="heartage", spotMsg="a ‘free’ heart check paid for with your data", once=True)
    add("fountain", "any", [("Elena", "Sun on the snow. Someone has built a snowman with a Panacea flyer for a scarf.")], once=True)
    add("door:care", "morning", [("Sign", "Care home · Visiting hours from 16:00.")])
    add("pharm", "morning", [("Pharmacist", "Twice this week people brought me a relative's leftover antibiotics and asked me to ‘top them up’. I said no. They looked at me as if I'd kicked a dog.")], once=True)
    add("pharm", "evening", [("Pharmacist", "Leftover medicines go in the green bin here, Dottoressa. Not into a cousin.")])
    add("solea", "any", [("Display", "SOLÉA Immuno+ · zinc, echinacea · ‘clinically inspired’"), ("Elena", "Nothing in here kills a single bacterium.")], once=True)
    add("leaflets", "any", [("Leaflet", "Leftover medicines? Bring them back to the pharmacy. Never share antibiotics."), ("Elena", "Giorgio should have read this one.")], once=True)
    add("poster", "any", [("Poster", "PANACEA HEALTH DAY · tomorrow in the square")])
    add("drawer", "any", [("Elena", "Benassi's note, the Veridane pen, Marco's card. And room for whatever comes next.")])
    add("chair", "morning", action="chair")
    add("chair", "evening", [("Elena", "The shift is over.")])
    add("nonna", "evening", [("Nonna", "A lady brought me lilies today, cara. White ones, my favourite."), ("Nonna", "She had your mother's eyes. She held my hand and didn't say her name."), ("Elena", "What did she look like, Nonna?"), ("Nonna", "Like someone who hadn't slept for eighteen years.")], evening="nonna", effect="mood")
    add("nightstand", "any", [("Elena", "‘Memory+ · Ginkgo & Turmeric’, half empty. A delivery note: ‘auto-refill every 14 days · Panacea Care plan’."), ("Elena", "Ginkgo with her warfarin. No. Not one more. I'm taking the jar, and leaving the nurse a note.")], alt=[("clue:ginkgo", [("Elena", "A new jar. ‘Memory+ · auto-refill · part of your Panacea Care plan’."), ("Elena", "I took the last one yesterday. The app simply sent another."), ("Elena", "The night nurse says the tablet marks it as prescribed. It isn't. I'm taking this one too, and calling the director on Monday.")])], clue="ginkgo", clueMsg="Clue · Nonna's ‘Memory+’: ginkgo with warfarin", once=True)
    add("laptop", "evening", action="laptop", evening="laptop")
    add("board", "evening", action="board")
    add("fibo", "evening", [("Elena", "Come here, Fibo."), ("Fibo", "(Purrs, and kneads the blanket into a nest.)")], evening="fibo", effect="rested", sfx="purr")
    add("kitchen", "evening", [("Elena", "Nonna's risotto, for the last time this week. Tomorrow I'll cook it for her.")], evening="kitchen", effect="rested")
    add("books", "evening", [("Elena", "Sunday's journals: bleeding on blood thinners, the INR, and the emergency reversal protocol.")], evening="books", effect="journals")
    add("photo", "evening", [("Elena", "Tomorrow you're 29, Livia. If that was you on the screen tonight…")])
    add("bed", "evening", action="bed")
    # Bar Centrale
    add("nadia", "morning", [("Nadia", "Buongiorno! Did you see the square? Blue flags on every lamp-post. Veridane booked my whole terrace for tomorrow, and paid double."), ("Nadia", "And the man from the Agency had his cappuccino at seven, reading a file with your name on it. Just so you know.")])
    add("nadia", "evening", [("Nadia", "Dottoressa! The Veridane boss is live, look, up there on the TV.")])
    add("bartv", "morning", [("TV", "TG Lombardia: ‘Panacea pilot: Valdrana celebrates tomorrow. The region calls it a model for Italy.’")])
    add("bartv", "evening", [("Elena", "Tap-tap… tap. Our rhythm. Livia's rhythm."), ("Elena", "L. Arden. L.")], action="cutscene", effect="livestream", clue="arden_tap", clueMsg="Clue · The Veridane CEO taps the sisters' secret rhythm")
    add("barpaper", "any", action="newspaper")
    add("bacheca", "any", [("Notice", "‘Pepe is home! Thank you, everyone. — Nadia’"), ("Notice", "Under it, a blue flyer: ‘PANACEA HEALTH DAY · tomorrow · bring your smartwatch’.")])
    add("regular", "morning", [("Signor Aldo", "My watch says I'm biologically forty-one, Dottoressa. I'm seventy-three. I feel forty-one."), ("Elena", "What does it measure, Signor Aldo?"), ("Signor Aldo", "Steps, I think. It beeps when I sit too long. It beeps a lot.")], spot="watchage", spotMsg="a watch's ‘biological age’, guessed from steps")
    add("regular", "evening", [("Signor Aldo", "That Arden woman. Twenty-nine and she owns half of Lugano. In my day you owned a bicycle.")])
    return E

def day6():
    return dict(
        day=6, name="Day 6", weekday="Saturday", title="The offer", open=510, close=720, startSavings=160, eveningActions=2, testCap=4,
        intro="Saturday, 8:20. Sun on the snow, and blue Veridane banners going up across the square for tomorrow.",
        introLine="An inspector from the Agency is reading your numbers today. Your patients don't know that. Treat them anyway.",
        startScene="flat", rule="Devices and leftovers are not prescriptions: a smartwatch score is not a diagnosis, and antibiotics are never shared.", newPage="devices",
        queue=["carla6", "daniel6", "giorgio6", "nadia6", "benassi6"], waiting=["carla", "daniel", "giorgio", "nadia", "benassi"],
        cases=[CARLA, DANIEL6, GIORGIO6, NADIA6, BENASSI6],
        paper=dict(mast="La Voce di Valdrana", date="Saturday · late November", head="Veridane CEO to visit for the pilot celebration", body="L. Arden, the reclusive 29-year-old chief executive of Veridane Group, will open tomorrow's Panacea Health Day in the square. ‘Valdrana is where it all begins,’ says a spokesperson.", side="Also inside: Regional Agency audits pilot clinics · Weather: sun on snow"),
        town=town(),
        board=[
            dict(need=["arden_tap", "knight"], lines=[L("Elena", "The message in our code. The tap on the livestream. ‘L.’ Arden."), L("Board", "Red string, the thickest yet: L. Arden, Veridane's chief executive, is Livia.")], result="Clue connected on the board.", clue="livia"),
            dict(need=["upsell", "rule20"], lines=[L("Elena", "Benassi's manual says ‘upsell module’. Daniel's table shows the rule: twenty points, minus the shopping."), L("Board", "Red string: Panacea's scores are written to sell, and the company's own manual says so.")], result="Clue connected on the board.", clue="upsell_proof"),
            dict(need=["arden_tap"], lines=[L("Elena", "That rhythm. I have to be sure it was ours.")]),
            dict(need=[], lines=[L("Elena", "Nothing new to connect tonight.")]),
        ],
        laptop=dict(title="Search: L. Arden", date="Business press · Lugano", head="The recluse of Lugano: Veridane's 29-year-old chief", body="Raised in Veridane's gifted programme abroad from the age of eleven. No interviews, no photos before 2015. Known for one habit in meetings: she taps the table when she has decided.", forumCase="daniel6", forumWon="Daniel C. posted: ‘Reported to the Agency, reference 2026/1187. The rule is 20 points minus the shopping. Method attached.’", forumWalked="Daniel C. posted: ‘Panacea is rigged. Trust nobody.’", forumNeutral="Daniel C. posted: ‘Check your score twice.’", clue="arden_bio", clueMsg="Clue · L. Arden joined Veridane's gifted programme at eleven"),
        nonna=[],
        bills=[dict(label="Rent", amount=16), dict(label="Groceries", amount=8), dict(label="Heating and electricity", amount=5), dict(label="Student loan", amount=10), dict(label="Nonna's care-home top-up", amount=14), dict(label="Phone and internet", amount=1), dict(label="Fibo's food", amount=1)],
        cutscenes=CUTSCENES,
        events=[
            dict(id="audit", after="carla6", title="A message from the Regional Health Agency", clue="audit", clueMsg="Clue · The Agency is auditing your numbers",
                 lines=[L("Agency", "Pilot audit, Valdrana clinic: your Panacea sign-up rate is the lowest in the region and your portal referrals the highest. An inspector is reviewing your files."), L("Elena", "The lowest. Because I read the scores.")],
                 choices=[dict(id="ok", label="Put the phone face down and call the next patient", effect="auditSeen", flash="The audit hangs over the shift.")]),
            dict(id="offer", after="benassi6", actor="marco", title="The offer",
                 lines=[L("Marco Sala", "No lunch, no samples. I'll be quick, Dottoressa, it's Saturday."), L("Marco Sala", "Head office wants Valdrana fixed before tomorrow's celebration. So: five thousand euro. A consulting fee, all legal, today."), L("Marco Sala", "You recommend Panacea to every patient, and you stop sending them to the portal. The audit becomes a formality."), L("Marco Sala", "Think of your grandmother's room. Think of your rent. Nobody was ever hurt by an app.")],
                 choices=[dict(id="accept", label="Accept the €5,000", effect="dividend", money=5000, flash="€5,000 received. Marco's smile doesn't reach his eyes.", lines=[L("Marco Sala", "Welcome to the family, Dottoressa.")]),
                          dict(id="refuse", label="Refuse: “My patients are not a market.”", effect="refused", flash="Refused. Marco puts the envelope back in his jacket.", lines=[L("Marco Sala", "Then I hope the inspector likes you as much as your patients do.")])]),
        ],
        nightCut="livestream",
        evening="Nadia waves from the door of Bar Centrale: “Dottoressa, come and see! The Veridane boss is live on TV.”",
        tipsOn=["G11", "G12", "G13", "G15", "G20", "G21", "D2c", "D6a"],
        tomorrow=dict(mast="La Voce di Valdrana · Sunday", head="Panacea Health Day in the square today", body="Coming next, Day 7: a Sunday clinic, the patients you taught, and the last patient of the week."),
    )
