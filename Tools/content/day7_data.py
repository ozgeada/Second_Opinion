# Day 7, Sunday: "Second Opinion" - Panacea Health Day in the square, Livia's 29th birthday.
# Returning patients show what they learned; Nonna is the last patient, a timed emergency; then the reveal.
from common_data import L

def C(approach, r, **k):
    d = dict(approach=approach, r=r); d.update(k); return d

SOFIA7 = dict(
    id="sofia7", who="sofia", name="Sofia Romano", age=27, job="Marketing specialist", persona="sofia", trust=70,
    skill="Evaluating reliability: who paid for this?", domain=dict(k="Evaluating reliability", **{"from": 10}),
    cut="sofia7",
    trustIf=[dict(need="prev:sofia5:literacy", value=85), dict(need="prev:sofia5:walked", value=45)],
    enter="Sofia Romano sits down and, for once, puts her phone face down on the desk.",
    complaint="Quick one, honestly. My iron's fine, I did the bloods. But look at this post about today: ‘free heart-age check, two minutes’. No #ad. {{c_who|Who paid for this post? Probably nobody, it's just a local page.}} {{c_free|And I should do the check anyway, since it's free.}}", complaintEmo="curious",
    chips=[
        dict(id="iron", q="How are the iron tablets going?", a="Ferritin's up, no more dizzy stairs. I literally take them with orange juice, like you said.", items=["iron"], emo="relieved", trust=3),
        dict(id="post", q="Show me the post, and the flyer.", a="Here. And this flyer was under every windscreen this morning.", items=["post", "flyer"], emo="curious"),
        dict(id="gummies", q="Still on the gummies?", a="Binned. I told my followers why. Two hundred people asked me which tests to trust now.", emo="relieved"),
        dict(id="report", q="What happened with the six creators?", a="I reported them. Two added #ad by Thursday. One blocked me. Worth it.", emo="calm"),
    ],
    items=[
        dict(id="iron", t="Sofia's bloods", b="[[ferritin|Ferritin]] 38 µg/L (was 9) · haemoglobin normal\nIron tablets: three more months, then recheck"),
        dict(id="post", t="The post", b="@valdrana.vibes · ‘Free heart-age check today in the square! 2 minutes ❤️’\nNo #ad · link: panacea.app/?ref=BLM-77\nWatermark, bottom corner: Bright Lane Media"),
        dict(id="flyer", t="The Health Day flyer", b="‘Free heart-age check · your heart's age in 2 minutes’\n[[smallprint|Small print]]: ‘Requires a Panacea account. Results shared with Veridane partners.’"),
        dict(id="card", t="Visual card: who paid for this post?", b="1 · The link: a ref= or discount code means someone pays per click\n2 · The watermark and the account: who made it?\n3 · Search the agency's name\nThirty seconds, before the likes"),
    ],
    links=[
        dict(claim="c_who", items=["post"], req=True, el="You tell me. Look at the link, and the corner.", re="ref=BLM. Bright Lane Media. That's Veridane's agency, from the six posts. So: Veridane paid. Literally the same trick.", emo="curious", el2="Ten seconds. You did that on your own."),
        dict(claim="c_free", items=["flyer"], req=False, el="Free, if you pay with an account and your results. And a heart age from a watch isn't a heart check.", re="So the price is my data. Pass.", emo="calm"),
    ],
    deductions=[dict(think="No #ad. Does that mean nobody paid?", why="Payment hides in referral links, codes and agency watermarks. Sofia has learned to look for them; let her find it herself.", hl=["c_who", "post"])],
    counsel=[
        C("visual", "best", item="card", re="Link, watermark, search. Thirty seconds. I'm posting this card. With credit.", emo="relieved"),
        C("teachback", "good", el="If a follower asks you how to tell, what do you say, in one sentence?", re="‘Check the link and the corner before the likes.’ Done. That's the caption.", emo="relieved"),
        C("summary", "good", el="Nobody pays for a post by accident. The link and the watermark say who did.", re="And the flyer says what it costs. Got it.", emo="calm"),
        C("evidence", "good", el="Here's the agency's owner in the company register: VG Holding.", re="Same as the gummies. I don't even need to finish reading.", emo="curious"),
        C("options", "neutral", re="Options? I already decided: no.", emo="calm"),
        C("orders", "poor", el="Don't do the check.", re="I wasn't going to. I wanted to know why.", emo="annoyed"),
        C("demo", "neutral", re="Show me? I just showed you.", emo="curious"),
    ],
    treat=[dict(id="iron", label="Keep the iron for three months, then recheck ferritin", o="", why="")],
    refer=[],
    outcomes=[
        dict(stamp="treat:iron", need=["link:c_who", "rating:good"], o="correct", why="A warm, quick visit: her iron on track, and she found the payer herself, in ten seconds."),
        dict(stamp="treat:iron", need=[], o="acceptable", prefix="Iron sorted, but ", missing=[dict(need="link:c_who", text="you never let her check who paid."), dict(need="rating:good", text="she leaves without a way to explain it to others.")]),
        dict(stamp="reassure", need=["link:c_who", "rating:good"], o="correct", why="A warm, quick visit: she found the payer herself, and she'll teach it to two hundred people."),
        dict(stamp="reassure", need=[], o="acceptable", why="A pleasant chat, but her question stays unanswered."),
    ],
    literacyNeed=["link:c_who"],
    check="Who paid for a post? Look at the link, the codes and the watermark before the likes.",
    hold=["phone", "curious"],
)

ALEX7 = dict(
    id="alex7", who="alex", name="Alex Moretti", age=38, job="Freelance graphic designer", persona="alex", trust=55,
    skill="Relevance: my own numbers, case by case", domain=dict(k="Determining relevance", **{"from": 9}),
    cut="alex7",
    trustIf=[dict(need="prev:alex5:literacy", value=72), dict(need="prev:alex5:walked", value=30)],
    enter="Alex Moretti drops into the chair, unzips his jacket, and hands you a folded sheet of numbers before you ask.",
    complaint="Don't get excited. {{c_trust|I still don't trust any of you.}} But now I check. Two weeks of readings, done properly. And Terra Vera emailed me a ‘loyalty discount’ on Pressure Balance. {{c_back|One cup a day can't hurt, right?}}", complaintEmo="defensive",
    chips=[
        dict(id="log", q="Walk me through your readings.", a="Fourteen days, morning and evening. Average at the bottom. I made a chart, obviously.", items=["log"], emo="calm"),
        dict(id="how", q="How did you measure them?", a="Back against the chair, feet flat, arm on the table, five minutes, two readings. Your handbook page. I printed it.", emo="calm", trust=4),
        dict(id="tablet", q="Any trouble with the tablet?", a="Ankles a bit puffy in the evening. I looked it up. Both sides, before you ask.", emo="calm"),
        dict(id="tea", q="Show me the email.", a="Thirty percent off. From the same address as SOLÉA. I noticed. I'm asking anyway.", items=["tea"], emo="defensive"),
    ],
    items=[
        dict(id="log", t="Alex's home readings", b="14 days, measured properly: average 132/82 (was 158/96 two weeks ago)\nNearly at target on amlodipine"),
        dict(id="bpnow", t="Clinic reading today", b="134/84, after 5 minutes' rest · pulse 70\nAnkles: mild swelling in the evenings, a known side effect of amlodipine"),
        dict(id="tea", t="Terra Vera ‘Pressure Balance’", b="[[licorice|Licorice root]] 1.2 g per cup\nVia dell'Industria 14, Lugano (VG Holding)\n‘30% loyalty discount’"),
        dict(id="card", t="Visual card: Alex's plan", b="1 · Keep the tablet; check your pressure once a week\n2 · No licorice teas, not even one cup\n3 · Puffy ankles: tell me, there are alternatives"),
    ],
    exams=[dict(id="bp", name="Blood pressure, measured properly", min=4, item="bpnow", line="Elena lets him rest five minutes, then takes two readings and checks his ankles.")],
    links=[
        dict(claim="c_back", items=["tea"], req=True, el="One cup is still licorice, and licorice is what pushed you to 158. From the factory you found yourself.", re="One cup of the thing that raised it. When you put it like that. No.", emo="calm"),
        dict(claim="c_trust", items=["log", "bpnow"], req=False, el="You don't have to trust me. Trust your own numbers: they say the plan works.", re="My numbers I trust. Fine.", emo="calm"),
    ],
    deductions=[dict(think="He trusts his numbers now. Does ‘just one cup’ fit them?", why="Licorice raises blood pressure even in small regular amounts. Alex responds to labels and his own data: show him both.", hl=["c_back", "tea"])],
    counsel=[
        C("evidence", "best", el="Your chart, the label, and the licorice dose side by side. You did half of this yourself.", re="Half? Two thirds. But fine: the label wins.", emo="relieved"),
        C("options", "good", el="Keep the tablet and skip the tea, or swap the tablet if the ankles bother you. Your call, with the numbers.", re="Keep it. The ankles I can live with. The tea, no.", emo="calm"),
        C("teachback", "good", el="Tell me the plan, the way you'd tell Davide.", re="Tablet, weekly readings, no licorice. And check the address before you buy anything.", emo="calm"),
        C("visual", "neutral", item="card", re="Three lines. Fine. I'd have used a better font.", emo="calm"),
        C("summary", "neutral", el="Keep going. No tea.", re="That's it? OK.", emo="calm"),
        C("orders", "bad", el="No tea. Doctor's orders.", re="And we were doing so well.", emo="annoyed"),
        C("demo", "neutral", re="I already know how to use a cuff. Better than the pharmacist.", emo="calm"),
    ],
    treat=[
        dict(id="continue", label="Keep amlodipine, weekly home readings, no Pressure Balance; review the ankles in a month", o="", why=""),
        dict(id="stop", label="Stop the tablet: he's nearly at target", o="mistreatment", why="He is nearly at target because of the tablet. Stopping it sends him back to 158."),
    ],
    refer=[],
    outcomes=[
        dict(stamp="treat:continue", need=["exam:bp", "link:c_back", "rating:good"], o="correct", why="His own numbers confirmed, the licorice ruled out from the label, and a plan he chose himself."),
        dict(stamp="treat:continue", need=[], o="acceptable", prefix="The right plan, but ", missing=[dict(need="exam:bp", text="you didn't check his reading today."), dict(need="link:c_back", text="he may still try ‘just one cup’."), dict(need="rating:good", text="he doesn't feel it's his plan.")]),
        dict(stamp="reassure", need=[], o="acceptable", why="He leaves without a clear answer about the tea."),
    ],
    literacyNeed=["link:c_back"],
    check="Not ‘trust everything’ and not ‘trust nothing’: read the label, and your own measured numbers.",
    hold=["paper", "defensive"],
)

DANIEL7 = dict(
    id="daniel7", who="daniel", name="Daniel Conti", age=48, job="Maths teacher", persona="daniel", trust=75,
    skill="Navigation: helping others the safe way", domain=dict(k="Operational and navigation", **{"from": 9}),
    trustIf=[dict(need="prev:daniel6:literacy", value=85)],
    enter="Daniel Conti sits down with a printed table. Through the glass, Gino waves from the waiting room in his cap.",
    complaint="No problem of mine today. A proposal. {{c_help|I will help the older patients with the portal: I log in for them and keep their passwords in my notebook, to save time.}} Gino has agreed. Correct?", complaintEmo="calm",
    chips=[
        dict(id="who", q="Who would you help?", a="Gino. Signora Bruna. Three people in my building. The letter says ‘use the app’ and they freeze.", emo="calm"),
        dict(id="how", q="How exactly would you do it?", a="I log in for them, keep the passwords in this notebook, check their results each week. Efficient.", items=["plan"], emo="curious"),
        dict(id="complaint", q="Did the Agency answer your complaint?", a="Reference 2026/1187: ‘under review’. And overnight, everyone's score dropped by twenty points. Interesting coincidence.", emo="relieved", trust=4),
        dict(id="consent", q="Have they agreed in writing?", a="Verbally. Is that not enough?", items=["proxy"], emo="curious"),
    ],
    items=[
        dict(id="plan", t="Daniel's plan", b="Log in for neighbours · keep their passwords in a notebook · check their results weekly"),
        dict(id="proxy", t="[[proxy|Proxy access]]: the official way to help", b="• The patient signs a consent form at the clinic\n• The helper gets their own login; the patient keeps theirs\n• They choose what the helper may see, and can withdraw it at any time"),
    ],
    links=[
        dict(claim="c_help", items=["proxy"], req=True, el="Helping, yes. Keeping their passwords, no. There's an official way: proxy access, with their written consent. You get your own login, they keep theirs.", re="A formal procedure, with a form. Better than my notebook, I concede.", emo="relieved"),
    ],
    deductions=[dict(think="A kind plan. But whose login is it?", why="A shared password hands over someone's whole health record without a trace. Proxy access gives the helper their own login, with the patient's written consent and limits.", hl=["c_help"])],
    counsel=[
        C("options", "best", el="Option one: your notebook. Option two: proxy access, a form today, your own login, their consent in writing. Side by side.", re="Option two. It even scales. Correct.", emo="relieved"),
        C("demo", "good", el="Let's fill in Gino's proxy form together. He signs here, you sign here.", re="Two signatures, one login each. Gino is laughing at my handwriting.", emo="relieved"),
        C("evidence", "good", el="Here's what the portal logs when two people share one password: nothing. That's the problem.", re="No audit trail. As a teacher, that offends me.", emo="curious"),
        C("teachback", "good", el="Tell me how you'll set it up for Signora Bruna.", re="She signs a consent form, I get my own login, she keeps her code. No notebook.", emo="calm"),
        C("summary", "neutral", el="Use proxy access, not their passwords.", re="Proxy access. I'll look it up. Somewhere.", emo="calm"),
        C("visual", "neutral", re="A card. I'd prefer the form itself.", emo="calm"),
        C("orders", "bad", el="Don't do it. Leave it to the clinic.", re="The clinic has one doctor, Dottoressa.", emo="annoyed"),
    ],
    treat=[dict(id="proxy", label="Set up proxy access with Gino's written consent, today", o="", why="")],
    refer=[],
    outcomes=[
        dict(stamp="treat:proxy", need=["link:c_help", "rating:good"], o="correct", why="Valdrana gets its digital buddy, the safe way: consent in writing, one login each."),
        dict(stamp="treat:proxy", need=[], o="acceptable", prefix="Proxy set up, but ", missing=[dict(need="link:c_help", text="he still plans to keep the passwords."), dict(need="rating:good", text="he isn't sure how to do it for the others.")]),
        dict(stamp="reassure", need=[], o="acceptable", why="He leaves to keep everyone's passwords in a notebook."),
    ],
    literacyNeed=["link:c_help"],
    check="Helping someone online? Use proxy access with their written consent. Never keep someone else's password.",
    hold=["paper", "calm"],
)

PAOLA7 = dict(
    id="paola7", who="paola", name="Paola Ricci", age=44, job="Accountant", persona="", trust=70,
    skill="Everyday visit: knowing when no test is the answer",
    enter="Paola Ricci sits down, rolls up her sleeve out of habit, then rolls it back down, laughing.",
    complaint="I deleted Panacea. No more scores at midnight, and the headaches are gone. {{c_scan|But I should get a brain scan, just to be sure, now that they're free at the stand.}}", complaintEmo="calm",
    chips=[
        dict(id="headache", q="Any headaches this week?", a="One, after the inventory on Wednesday. Paracetamol, water, sleep. Gone.", items=["flags"], emo="calm"),
        dict(id="arm", q="How was the arm after the jab?", a="Sore for a day, like your card said. Then nothing.", emo="relieved"),
        dict(id="stand", q="A scan at the stand?", a="‘Free brain-health scans’ at the Panacea stand. With an account, of course.", emo="curious"),
        dict(id="sleep", q="And sleep?", a="Seven hours. The phone sleeps in the kitchen now.", emo="relieved"),
    ],
    items=[
        dict(id="exam", t="Quick check", b="Neurological exam normal · BP 122/78\nNo [[redflags|red flags]]"),
        dict(id="flags", t="Headache red flags", b="Sudden worst-ever · new weakness or numbness · fever with a stiff neck · after a head injury · steadily worse\nPaola: none"),
        dict(id="card", t="Visual card: when to call", b="1 · Paracetamol, water, sleep for an ordinary headache\n2 · Any red flag: call us the same day\n3 · No red flags: no scan needed"),
    ],
    exams=[dict(id="exam", name="Quick neurological check", min=3, item="exam", line="Elena checks her eyes, her strength and her reflexes.")],
    tests=[dict(id="scan", name="Brain scan", min=2, ok=False, line="A brain scan is requested.")],
    links=[
        dict(claim="c_scan", items=["flags", "exam"], req=True, el="No red flags, a normal exam, headaches gone. A scan wouldn't find anything useful, and the ‘free’ one costs an account.", re="So the answer is: no scan, and no app. I like this answer.", emo="relieved"),
    ],
    deductions=[dict(think="Headaches gone, no red flags. What would a scan add?", why="Without red flags, brain imaging for headaches finds nothing useful and can find harmless things that cause worry. Free scans that need an account are a data offer, not care.", hl=["c_scan"])],
    counsel=[
        C("summary", "best", el="Your headaches went when the midnight scores went. No red flags, normal exam: no scan.", re="When you say it like that, I feel silly. In a good way.", emo="relieved"),
        C("visual", "good", item="card", re="For the fridge. Next to the other two.", emo="relieved"),
        C("teachback", "good", el="Tell me when you'd call me about a headache.", re="Worst ever, weakness, fever with a stiff neck, after a knock. Otherwise: water and sleep.", emo="calm"),
        C("evidence", "neutral", re="I believe you. I'm an accountant, not a radiologist.", emo="calm"),
        C("options", "neutral", re="I think I already chose. No scan.", emo="calm"),
        C("orders", "neutral", el="No scan.", re="OK. That was fast.", emo="calm"),
        C("demo", "neutral", re="A demo of not having a scan?", emo="curious"),
    ],
    treat=[],
    refer=[],
    outcomes=[
        dict(stamp="reassure", need=["exam:exam", "link:c_scan", "rating:good"], o="correct", why="Checked, no red flags, no needless scan, and she knows exactly when to call."),
        dict(stamp="reassure", need=[], o="acceptable", prefix="Reassured, but ", missing=[dict(need="exam:exam", text="you didn't check her first."), dict(need="link:c_scan", text="she's still thinking about the free scan."), dict(need="rating:good", text="she doesn't know when to call.")]),
        dict(stamp="order", need=[], o="acceptable", why="A scan without red flags: she waits a week for an answer she already had."),
    ],
    bookItems=[dict(page="redflags", item="flags")],
    check="No red flags, headaches gone: no scan needed. A free scan that needs an account is not free.",
    hold=["", "calm"],
)

NONNA7 = dict(
    # The final case: a timed emergency. Milder if Elena took the Memory+ jar on Friday or Saturday (clue "ginkgo").
    id="nonna7", who="nonna", name="Rosa Marini", age=84, job="Retired cook · Elena's grandmother", persona="", trust=95,
    skill="Emergency: bleeding on a blood thinner", limit=15, late=True, noGuide=True,
    enter="The door bangs open. The care-home nurse brings Nonna in: pale, a bloodied handkerchief at her nose, bruises up both arms.",
    enterIf=[dict(need="clue:ginkgo", text="The door opens. The care-home nurse brings Nonna in on her arm: pale, a handkerchief at her nose, bruises on her arms. ‘You left us a note, Dottoressa. We came straight here.’")],
    complaint="Cara… don't make that face. {{c_tablet|The tablet says it's just a nosebleed, the dry air.}} It's been bleeding since breakfast. {{c_memory|And I took my Memory+, like the care plan says. It's for my memory.}}", complaintEmo="anxious",
    complaintIf=[dict(need="clue:ginkgo", text="Cara… don't make that face. {{c_tablet|The tablet says it's just a nosebleed, the dry air.}} Since breakfast. {{c_memory|The tablet sent new Memory+ to the nurses' room, and the care plan says to take it. It's for my memory.}}")],
    chips=[
        dict(id="since", q="When did the bleeding start? How much?", a="Since breakfast, cara. Three handkerchiefs. The room spins when I stand.", emo="anxious"),
        dict(id="meds", q="Show me her medicine list.", a="The nurse has it. My warfarin, my pressure tablet, and the Memory+ the tablet added.", items=["medlist", "bottle"], emo="anxious"),
        dict(id="app", q="What does the care-home tablet say?", a="That it's the dry air. And to keep taking my care plan.", items=["applog"], emo="calm"),
        dict(id="bruises", q="When did the bruises start?", a="A week, two? I told you. Like a peach.", emo="calm"),
    ],
    items=[
        dict(id="medlist", t="Medicine list (care home)", b="[[warfarin|Warfarin]] 4 mg daily, target [[inr|INR]] 2 to 3 · amlodipine 5 mg\nAdded by ‘Panacea Care plan’: Memory+ 1 capsule daily"),
        dict(id="bottle", t="SOLÉA ‘Memory+’", b="Ginkgo biloba 120 mg · turmeric 500 mg per capsule\nVia dell'Industria 14, Lugano\n[[smallprint|Small print]], in grey: ‘Not suitable with anticoagulants.’"),
        dict(id="applog", t="Panacea Care log", b="‘Nosebleed: dry air, low risk. Continue care plan.’\n‘Care plan: Memory+ (partner product) · auto-refill every 14 days’"),
        dict(id="vitals", t="Vitals", b="BP 102/60 · pulse 112 · pale, dizzy standing\nNose still bleeding · bruises on both forearms"),
        dict(id="inrhigh", t="Point-of-care INR", b="[[inr|INR]] 7.2\nTarget 2 to 3: far too high, with active bleeding"),
        dict(id="inrmild", t="Point-of-care INR", b="[[inr|INR]] 4.8\nTarget 2 to 3: too high, with active bleeding (fewer doses since the jar was taken)"),
        dict(id="card", t="Card for the nurse and the ambulance", b="1 · Ambulance now: urgent reversal in hospital\n2 · Stop Memory+ and every Panacea partner product\n3 · Send the medicine list, the bottle and the app log with her"),
    ],
    exams=[
        dict(id="vitals", name="Vitals", min=2, item="vitals", line="Elena checks Nonna's pulse and pressure, her nose, her arms."),
        dict(id="inr", name="Point-of-care INR (finger prick)", min=3, item="inrhigh", showIf="!clue:ginkgo", line="A drop of blood from her finger into the meter. The number makes Elena's stomach drop."),
        dict(id="inr2", name="Point-of-care INR (finger prick)", min=3, item="inrmild", showIf="clue:ginkgo", line="A drop of blood from her finger into the meter. High, but not as high as it could have been."),
    ],
    tests=[dict(id="lab", name="Bloods to the lab (results tomorrow)", min=2, ok=False, line="Bloods go to the lab. Results tomorrow.")],
    links=[
        dict(claim="c_tablet", items=["inrhigh", "inrmild", "vitals"], req=True, el="It isn't dry air, Nonna. Your blood is too thin: the INR is far above where it should be.", re="Too thin… is that why the bruises?", emo="anxious"),
        dict(claim="c_memory", items=["bottle"], req=True, el="Ginkgo and turmeric, with warfarin. Its own label says not with blood thinners. The app put it in your care plan anyway.", re="The tablet said it was for my memory…", emo="anxious", el2="I know, Nonna. It's not your fault. It never was."),
    ],
    deductions=[dict(think="A nosebleed that won't stop, on warfarin. What changed?", why="Bleeding and bruising on warfarin mean checking the INR now. Ginkgo and turmeric add to the bleeding risk. With an INR this high and active bleeding, she needs urgent reversal in hospital: call the ambulance, stop the supplement, send the evidence with her.", hl=["c_memory", "bottle"])],
    counsel=[
        C("summary", "best", el="Nonna, your blood is too thin, because of the Memory+ with your warfarin. You're going to hospital now, and I'm sending everything with you.", re="Now? All right, cara. Hold my hand until they come.", emo="anxious"),
        C("orders", "good", el="Ambulance, now. Nurse: the list, the bottle and the tablet go with her.", re="Yes, Dottoressa. Already packing them.", emo="anxious"),
        C("visual", "good", item="card", re="(The nurse takes the card and reads it twice.) Understood.", emo="calm"),
        C("teachback", "neutral", el="Nonna, tell me what's happening.", re="Cara, I'm bleeding into your handkerchief. Is this the moment?", emo="anxious"),
        C("evidence", "neutral", re="Show me later, cara. Later.", emo="anxious"),
        C("options", "poor", re="Options? Elena, you're frightening me.", emo="anxious"),
        C("demo", "poor", re="Not now, cara.", emo="anxious"),
    ],
    treat=[
        dict(id="vitk", label="Vitamin K tablets here, and back to the care home", o="mistreatment", why="With active bleeding and an INR this high she needs reversal and monitoring in hospital, not a trip back to her room."),
        dict(id="pinch", label="Pinch the nose, ice, and wait an hour", o="mistreatment", why="Pressure helps a simple nosebleed. This one comes from blood that is far too thin."),
    ],
    refer=[
        dict(id="ambulance", label="Call 112: ambulance for urgent reversal; stop Memory+; send the list, the bottle and the log", o="", why=""),
        dict(id="tomorrow", label="Anticoagulation clinic, tomorrow morning", o="mistreatment", why="She is bleeding now. Tomorrow is too late."),
    ],
    outcomes=[
        dict(stamp="refer:ambulance", need=["exam:inr|exam:inr2", "link:c_memory", "link:c_tablet"], o="correct", why="INR measured, the interaction found on the label, the ambulance called, and the evidence sent with her. Nonna is safe."),
        dict(stamp="refer:ambulance", need=[], o="acceptable", prefix="Ambulance called: she's safe. But ", missing=[dict(need="exam:inr|exam:inr2", text="nobody measured her INR first."), dict(need="link:c_memory", text="nobody found the supplement behind it, so the hospital may send her home to the same jar."), dict(need="link:c_tablet", text="the app's ‘dry air’ goes unchallenged.")]),
        dict(stamp="reassure", need=[], o="mistreatment", why="She goes back to the care home, still bleeding."),
        dict(stamp="order", need=[], o="mistreatment", why="Results tomorrow, for bleeding today."),
    ],
    bookItems=[dict(page="emergency", item="card")],
    check="Bleeding on a blood thinner: check the INR, look for new supplements, and call the ambulance. An app is not a doctor.",
    hold=["", "anxious"],
)

CUTSCENES = [
    dict(id="sofia7", kind="phone", where="Sofia's phone · Sunday, 7:40 a.m.", thought="Thirty seconds. Link, code, watermark. I can teach that.", music="none", posts=[
        dict(acc="@valdrana.vibes", meta="Sun 07:02", text="Free heart-age check today in the square! ❤️ link in bio", tone="#c9d8f2"),
        dict(acc="@sofia.romano", meta="Sun 07:31", text="Before you queue for a ‘free’ check: who paid for the post? Thread 🧵", tone="#f3d7e6"),
        dict(acc="@giulia_glow", meta="Sun 07:38", text="ok but HOW do you tell?? 🙏", tone="#f6c1a8"),
    ]),
    dict(id="alex7", kind="browser", where="Alex's desk · Saturday night", note="His readings, printed, folded twice, in his jacket pocket.", music="alex", bits=[
        "Inbox: ‘Terra Vera loyalty discount: 30% off Pressure Balance!’",
        "Search: ‘licorice root blood pressure’ … he adds ‘risks AND benefits’.",
        "Result 1: ‘Licorice can raise blood pressure.’ (NIH)",
        "Reply to Terra Vera: ‘Unsubscribe. Also: Via dell'Industria 14.’",
    ]),
    dict(id="reunion", kind="tv", where="Lecco hospital · Sunday evening", note="Happy birthday, Livia. Twenty-nine.", music="care", bits=[
        "Room 12. Vitamin K, clotting factors, a drip. Nonna's colour comes back slowly.",
        "Livia stands in the doorway, as if she might still leave.",
        "Nonna opens her eyes and knows her at once: ‘Livia. I kept your place at the table.’",
        "The letter they showed her at eleven, ‘your family doesn't want you back’, was forged. Nonna kept every birthday card she never got to send.",
        "Elena takes her sister's hand. Livia taps it: tap-tap… tap. I'm here.",
    ]),
    dict(id="reunion_close", kind="tv", where="Lecco hospital · Sunday evening", note="Happy birthday, Livia. Twenty-nine.", music="care", bits=[
        "Livia called the ambulance herself, from the waiting room, the moment she saw Nonna's face.",
        "Room 12. It was close. Vitamin K, clotting factors, a drip. Nonna's colour comes back slowly.",
        "Nonna opens her eyes and knows her at once: ‘Livia. I kept your place at the table.’",
        "The letter they showed her at eleven was forged. Nonna kept every birthday card.",
        "Elena takes her sister's hand. Livia taps it: tap-tap… tap.",
    ]),
    dict(id="epilogue_chiaro", kind="kitchen", where="Six months later", note="Pronto, Dottoressa? Always.", music="flat", bits=[
        "Livia testifies to the Regional Health Agency: the upsell module, the twenty points, the forged letter. Veridane's board resigns.",
        "Panacea is switched off. In its place: Chiaro, ‘clear’, free and open.",
        "For people like Sofia: who paid for a post, and how to check a claim in thirty seconds. For people like Alex: the evidence behind a claim, sources first.",
        "For people like Daniel: it works offline, asks for nothing it doesn't need, and has a large-text, step-by-step mode. For people like Nonna: a medicine check in plain words.",
        "Sunday lunch at Nonna's. Three places set. Fibo under the table.",
    ]),
    dict(id="epilogue_silence", kind="kitchen", where="Six months later", note="Some second opinions take time.", music="flat", bits=[
        "Livia goes back to Lugano and says nothing for a long time.",
        "In March a parcel reaches the Agency: Benassi's manual, annotated in Livia's hand.",
        "In the spring, Chiaro launches: free, open, in plain words.",
        "Sunday lunch at Nonna's. Three places set. Fibo under the table.",
    ]),
    dict(id="epilogue_dividend", kind="tv", where="Six months later", note="The cheque stub is still in the drawer, next to the Veridane pen.", music="none", bits=[
        "The €5,000 paid for Nonna's room, and for Valdrana's numbers.",
        "Livia sends flowers to the hospital, with no name, and goes back to Lugano.",
        "Panacea goes national in the spring. The scores are high everywhere, and every score sells something.",
        "Sofia's followers queue for free heart-age checks. Alex stops checking. Daniel's complaint is closed: ‘no irregularities found’.",
    ]),
]

def town():
    E = []
    def add(id, phase, lines=None, **k):
        d = dict(id=id, phase=phase)
        if lines: d["lines"] = [L(*x) for x in lines]
        if "alt" in k: k["alt"] = [dict(need=n, lines=[L(*x) for x in ls]) for n, ls in k["alt"]]
        d.update(k); E.append(d)
    add("photo", "morning", [("Elena", "Happy birthday, Livia. Twenty-nine. Wherever you are. Whoever you are now.")])
    add("board", "morning", [("Elena", "So many strings. One of them ends in this town, today.")], alt=[("clue:livia", [("Board", "Red string: L. Arden is Livia. And today she's here.")])])
    add("laptop", "morning", [("Elena", "Not today.")])
    add("fibo", "morning", [("Elena", "Fibo sits by the door, as if he knows something.")], sfx="purr")
    add("books", "morning", [("Elena", "Today's journals: bleeding on blood thinners. INR, reversal, the ambulance. I read it twice.")])
    add("kitchen", "morning", [("Elena", "Coffee. Nonna's recipe card, and today's date circled in her hand: ‘Livia, 29’.")])
    add("bed", "morning", [("Elena", "Up. Sunday. Today.")])
    add("bruna", "morning", [("Signora Bruna", "Blue tents everywhere! They gave me a free tote bag and asked for my phone number. I gave them yours, Dottoressa. I'm joking!")], once=True)
    add("kiosk", "any", action="newspaper")
    add("window", "any", [("Window", "SOLÉA · ‘Health Day special: Memory+, two for one’"), ("Elena", "Two for one. Ginkgo and turmeric, for the people most likely to be on blood thinners.")], spot="memoryplus", spotMsg="a two-for-one on a supplement that clashes with blood thinners", once=True)
    add("billboard", "any", [("Billboard", "PANACEA HEALTH DAY · today · free heart-age checks*"), ("Small print", "*With a Panacea account. Results shared with partners.")], spot="heartage", spotMsg="a ‘free’ heart check paid for with your data", once=True)
    add("stand", "any", [("Stand", "‘Your heart's age in two minutes! Just log in with Panacea.’"), ("Volunteer", "It's free, signora! Well, you make an account. And the watch reads you."), ("Elena", "Free, if you pay with your data. Same as Monday.")], spot="standfree", spotMsg="a ‘free’ check that costs an account and your data", once=True)
    add("fountain", "any", [("Elena", "Snow on the fountain again. A blue balloon has caught on the statue.")], once=True)
    add("door:care", "morning", [("Sign", "Care home · Closed to visitors this morning: Panacea Health Day activities.")])
    add("pharm", "morning", [("Pharmacist", "Busiest Sunday of my life, and they're all at the tents. I've put the Memory+ under the counter. Let them ask.")], once=True)
    add("solea", "any", [("Display", "SOLÉA Memory+ · ginkgo 120 mg, turmeric 500 mg"), ("Label", "In grey, on the side: ‘Not suitable with anticoagulants.’"), ("Elena", "Nonna's tablet recommends this.")], once=True)
    add("leaflets", "any", [("Leaflet", "Taking a blood thinner? Ask before any supplement, even a ‘natural’ one."), ("Elena", "If only the tablets in the care home printed that.")], once=True)
    add("poster", "any", [("Poster", "PANACEA HEALTH DAY · today in the square")])
    add("drawer", "any", [("Elena", "The pen, the note, the card, the manual. Everything a doctor needs to say no.")])
    add("chair", "morning", action="chair")
    add("chair", "evening", [("Elena", "The clinic is closed.")])
    # Bar Centrale
    add("nadia", "morning", [("Nadia", "Sunday, and Veridane's people have taken every table. But listen: a woman in a grey coat came in at seven."), ("Nadia", "She ordered nothing. She looked at your clinic for half an hour, then left.")])
    add("bartv", "any", [("TV", "TG Lombardia, live from Valdrana: ‘Veridane's chief executive is expected in the square at noon.’")])
    add("barpaper", "any", action="newspaper")
    add("bacheca", "any", [("Notice", "‘PANACEA HEALTH DAY · today!’ And under it, in pen: ‘Coro parrocchiale sings at 18:00 for whoever is still standing.’")])
    add("regular", "any", [("Signor Aldo", "They gave me a free heart-age check. Fifty-two! I'm seventy-three. Either I'm a miracle or it's a lie, and I'm no miracle.")])
    return E

def day7():
    return dict(
        day=7, name="Day 7", weekday="Sunday", title="Second Opinion", open=540, close=720, startSavings=170, eveningActions=1, testCap=4,
        intro="Sunday, 8:40. Snow again, and the square is wall-to-wall blue: Panacea Health Day. The region has opened the clinic for a Sunday morning.",
        introLine="Livia would be 29 today. Your patients are coming back to show you what they learned.",
        startScene="flat", rule="A short Sunday session. In an emergency, the clock becomes a countdown: ask, examine, decide.", newPage="emergency",
        queue=["sofia7", "alex7", "daniel7", "paola7", "nonna7"], waiting=["sofia", "alex", "daniel", "paola", "nonna"],
        cases=[SOFIA7, ALEX7, DANIEL7, PAOLA7, NONNA7],
        paper=dict(mast="La Voce di Valdrana", date="Sunday · late November", head="Panacea Health Day in the square today", body="Free checks, music, and Veridane's chief executive in person: the Panacea pilot celebrates its first week in Valdrana. The clinic opens for a special Sunday session.", side="Also inside: Agency audit ‘inconclusive’ · Weather: snow"),
        town=town(),
        board=[dict(need=[], lines=[L("Elena", "No time for the board today.")])],
        nonna=[],
        bills=[dict(label="Rent", amount=16), dict(label="Groceries", amount=8), dict(label="Heating and electricity", amount=5), dict(label="Student loan", amount=10), dict(label="Nonna's care-home top-up", amount=14), dict(label="Phone and internet", amount=1), dict(label="Fibo's food", amount=1)],
        cutscenes=CUTSCENES,
        events=[
            dict(id="livia", after="nonna7", actor="livia", title="Her emergency contact",
                 lines=[L("Elena", "The ambulance doors close. The nurse dials the number on Nonna's file: ‘emergency contact: anonymous benefactor’."), L("Elena", "Footsteps in the waiting room. A grey coat. Snow in her hair."), L("Livia", "She asked for me? No. She'd ask for you. She always would."), L("Livia", "(Her fingers tap the door frame: tap-tap… tap.)"), L("Elena", "Livia."), L("Livia", "The recommendation came from my upsell module. My product nearly killed her. I read the log in the car.")],
                 choices=[dict(id="evidence", label="Show her everything: the bottle, the log, the board", effect="confront", flash="Elena lays it out, piece by piece.", lines=[L("Livia", "I built it so nobody would need doctors who don't listen. And it stopped listening. Where is she?")]),
                          dict(id="hospital", label="“She's on her way to Lecco. Come with me.”", effect="together", flash="They run for the car together.", lines=[L("Livia", "Eighteen years. Let's not lose another minute.")])]),
        ],
        tipsOn=["G11", "G12", "G13", "G15", "G20", "D7a"],
    )
