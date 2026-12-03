# Shared content: terms, handbook pages, tips, approaches, intake, blind spots, upgrades
def L(who, text):
    return {"who": who, "text": text}

TERMS = [
    dict(id="adrenal", t="Adrenal fatigue", m="A popular label, not a recognised diagnosis. No test can detect it.", w="Tiredness has real causes worth finding.", s="Endocrine Society"),
    dict(id="ferritin", t="Ferritin", m="A blood test that shows how much iron your body has stored. Low ferritin means low iron stores.", w="Heavy periods are one cause of low iron.", s="MedlinePlus"),
    dict(id="bloodcount", t="Blood count", m="Counts the cells in your blood. Low haemoglobin (anaemia) can come from blood loss, such as heavy periods over a long time.", w="With ferritin, it shows whether low iron explains the tiredness.", s="MedlinePlus"),
    dict(id="hba1c", t="HbA1c", m="Your typical blood sugar over the last 2 to 3 months.", r="Under 5.7% normal · 5.7 to 6.4% prediabetes · 6.5% or more diabetes", w="Daniel's 6.1% sits in the prediabetes range.", s="CDC"),
    dict(id="prediabetes", t="Prediabetes", m="Blood sugar above normal but below diabetes.", w="In a large trial, a lifestyle programme cut new cases by 58%.", s="Diabetes Prevention Program, NEJM 2002"),
    dict(id="bp", t="Blood pressure", m="Two numbers in mmHg: the pressure when the heart beats (top) and between beats (bottom).", r="In Europe, 140/90 or more in the clinic counts as high.", w="Too low can make people dizzy when they stand.", s="ESC guidelines 2024"),
    dict(id="measure", t="Measuring blood pressure properly", m="Back supported, feet flat, bare arm resting at chest height. Rest 5 minutes, no talking, then take two readings 1 to 2 minutes apart.", w="A rushed reading can be far off.", s="CDC"),
    dict(id="redflags", t="Red flags", m="Signs that a common symptom may have a serious cause, such as a sudden worst-ever headache or new weakness.", w="They need urgent checks. Without them, a common cause is more likely.", s="SNOOP4, Australian Prescriber"),
    dict(id="tension", t="Tension-type headache", m="Pressure or tightness on both sides of the head.", w="Common with stress, poor sleep and caffeine.", s="NHS"),
    dict(id="teachback", t="Teach-back", m="Asking the patient to explain the plan in their own words.", w="It checks that you explained it clearly, not that they are clever.", s="AHRQ"),
    dict(id="ticked", t="Pre-ticked boxes", m="Boxes that come already ticked. You can untick them before you continue.", w="Sharing your health data should be your choice.", s="Second Opinion Handbook"),
    dict(id="sedative", t="Sleeping tablets (zolpidem)", m="Prescription medicines for short-term sleep problems.", w="In older adults they raise the risk of falls and confusion at night.", s="AGS Beers Criteria"),
    dict(id="strength", t="Strength (mg)", m="How much medicine is in one tablet. The same brand can come in different strengths.", w="10 mg is four times 2.5 mg.", s="Second Opinion Handbook"),
    dict(id="pulse", t="Pulse", m="How many times the heart beats in a minute.", r="At rest, about 60 to 100 for most adults.", w="Some heart tablets slow it down; too much of them slows it too far.", s="NHS"),
    dict(id="smallprint", t="Small print (disclaimer)", m="The fine text at the bottom of an ad, a label or a post.", w="It often takes back what the big print promises.", s="Second Opinion Handbook"),
    dict(id="laxative", t="Stimulant laxative", m="A substance that makes the bowel push harder. Senna is one.", w="Used for days, it drains water and salts: cramps and diarrhoea are side effects, not toxins leaving.", s="NHS"),
    dict(id="detox", t="‘Detox’ products", m="Products that claim to flush toxins out of the body.", w="Your liver and kidneys already remove waste. No tea speeds that up.", s="British Dietetic Association"),
    dict(id="orthostatic", t="Standing blood-pressure drop", m="Blood pressure that falls when you stand up, often from losing fluids.", w="It makes people dizzy on stairs.", s="NHS"),
    dict(id="virus", t="Viruses and antibiotics", m="Antibiotics kill bacteria. They do nothing against viruses, which cause most colds, flu and sore throats.", w="Unneeded antibiotics bring side effects and help bacteria become resistant.", s="WHO"),
    dict(id="strep", t="Rapid strep test", m="A throat swab that shows within minutes whether strep bacteria are causing a sore throat.", w="Negative: a virus is the likely cause.", s="NICE NG84"),
    dict(id="licorice", t="Licorice root", m="A herb whose glycyrrhizin makes the body keep salt and water and lose potassium.", w="Regular amounts can raise blood pressure.", s="NIH NCCIH"),
    dict(id="ldl", t="LDL cholesterol", m="The cholesterol that builds up in artery walls. High LDL raises the chance of a heart attack or stroke.", r="Around 4.9 mmol/L (190 mg/dL) or more counts as very high.", w="Statins lower LDL and the risk of heart attack.", s="ESC/EAS guidelines"),
    dict(id="statin", t="Statin", m="A tablet that lowers LDL cholesterol. Large trials show fewer heart attacks and strokes in people at raised risk.", w="Muscle aches are the most common side effect; many people have none.", s="CTT Collaboration, Lancet 2010"),
    dict(id="absrisk", t="Absolute risk", m="How many people out of 100, or 1,000, something actually happens to.", w="Ask for this number before you decide.", s="NHS"),
    dict(id="relrisk", t="Relative risk", m="How much a risk changes, in percent. 2 in 1,000 becoming 1 in 1,000 is a ‘50% cut’.", w="It can sound huge when the real numbers are tiny.", s="Gigerenzer, Risk Savvy"),
    dict(id="proxy", t="Proxy access", m="Permission for someone you trust, such as a son or daughter, to book visits and see results for you.", w="You keep control: it needs your written consent and can be withdrawn.", s="NHS"),
    dict(id="ecg", t="ECG", m="A tracing of the heart's electrical activity, taken in minutes with stickers on the chest.", w="Certain patterns show a heart attack in progress.", s="British Heart Foundation"),
    dict(id="biotin", t="Biotin (vitamin B7)", m="A vitamin sold in high doses for hair and nails. Most people get enough from food.", w="High doses can make many lab tests, including thyroid tests, falsely abnormal.", s="US FDA safety communication"),
    dict(id="igg", t="IgG food tests", m="Blood tests that measure IgG antibodies to foods.", w="IgG shows that you have eaten a food, not that it harms you. Allergy societies advise against using them to diagnose intolerance.", s="EAACI, AAAAI"),
    dict(id="tetanus", t="Tetanus", m="A serious infection from bacteria in soil, which enter through wounds. It causes painful muscle spasms.", w="A booster is advised after a deep or dirty wound if the last one was more than 10 years ago.", s="ECDC, WHO"),
    dict(id="stjohns", t="St John's wort", m="A herbal remedy sold for low mood.", w="It speeds up how the body clears many medicines, so they work less well: some heart and blood-pressure tablets, blood thinners, the pill.", s="NIH NCCIH"),
    dict(id="hives", t="Hives (urticaria)", m="Raised, itchy, pale-red wheals on the skin that come and go.", w="A new rash like this during a medicine can be an allergy. Swelling of the lips or tongue, or trouble breathing, is an emergency.", s="NHS"),
    dict(id="finkelstein", t="Finkelstein test", m="The thumb is tucked into the fist and the wrist tilted towards the little finger.", w="Sharp pain at the base of the thumb suggests De Quervain's: irritated thumb tendons.", s="NHS"),
    dict(id="colchicine", t="Colchicine", m="A tablet for gout flares.", w="The gap between a helpful and a harmful dose is small. Diarrhoea, nausea and cramps are the first signs of too much, and weak kidneys raise the risk.", s="EMA; NHS"),
    dict(id="warfarin", t="Warfarin", m="A blood thinner that prevents clots, for example with an irregular heartbeat.", w="Many foods, medicines and supplements change its effect. Ginkgo and turmeric can add to its bleeding risk.", s="NHS; NIH NCCIH"),
    dict(id="inr", t="INR", m="A blood test of how long blood takes to clot, used to adjust warfarin.", r="Most people on warfarin aim for 2 to 3.", w="A very high INR with bleeding needs urgent reversal in hospital.", s="NICE CKS"),
    dict(id="tia", t="Mini-stroke (TIA)", m="A short loss of blood flow in the brain: weakness, a drooping face or speech trouble that goes away within minutes or hours.", w="It is a warning: the risk of a full stroke is highest in the next days. It needs same-day checks.", s="NHS, Stroke Association"),
]

def ul(*items):
    return "\n".join("• " + i for i in items)

PAGES = [
    dict(id="redflags", t="Red flags", tag="Day 1", body="Signs that a headache may need urgent checks (the SNOOP4 list):\n" + ul("<b>Systemic:</b> fever, weight loss, cancer or a weak immune system", "<b>Neurological:</b> weakness, numbness, confusion", "<b>Onset:</b> sudden, the worst ever (‘thunderclap’)", "<b>Older:</b> a new or worsening headache after 50", "<b>Pattern:</b> changes with posture, brought on by coughing or straining, vision changes") + "\n\nNo red flags: a common cause, such as a tension-type headache, is more likely.", src="Australian Prescriber, SNOOP4 table"),
    dict(id="sources", t="Checking a source", body="Three questions before you believe a post:\n" + ul("<b>Who says it?</b> A person, a company, an expert?", "<b>How do they know?</b> A study, a test, or just many views?", "<b>What are they selling?</b> Look for #ad, discount codes and shop links.") + "\n\nViews and followers measure popularity, not proof.", src="Second Opinion Handbook"),
    dict(id="relevance", t="Does it apply to me?", body="A claim can be true somewhere and still not fit you.\n" + ul("Which country, which guideline, which group of people?", "What do <b>your own</b> numbers say, measured properly?", "Is the risk given as a share of people (absolute) or as a percent change (relative)?"), src="Second Opinion Handbook"),
    dict(id="portals", t="Portals and permissions", body=ul("Use the official portal for your own results.", "Untick pre-ticked sharing boxes before you continue.", "An app should only ask for what it needs to work.", "You can always ask the clinic for a paper copy."), src="Second Opinion Handbook"),
    dict(id="labels", t="Reading a medicine label", tag="Day 0", body="Before anyone takes a tablet, read four things:\n" + ul("<b>Whose name</b> is on it? Never take someone else's medicine.", "<b>Strength:</b> how many mg in one tablet. The same brand comes in different strengths.", "<b>How often:</b> ‘every 8 hours’ means spread out, not all at once.", "<b>Warnings:</b> drowsiness, driving, alcohol, falls.") + "\n\nBoxes that look alike are the classic trap.", src="Second Opinion Handbook; AIFA patient leaflets"),
    dict(id="pay", t="How you are paid", tag="Day 0", body=ul("Visit fee: €10 for every patient you stamp", "Correct handling: +€10 · acceptable: +€4", "Satisfied patient (trust 70 or more): +€2", "Mistreatment: −€30 (the first each day is a written warning)", "Unnecessary test: −€8 · formal complaint (trust under 30): −€6") + "\n\nBills come out every evening, about €51 a day. Savings below €0 on two evenings in a row means eviction.", src="Second Opinion economy"),
    dict(id="measure", t="Measuring blood pressure", body=ul("No food, coffee, smoking or exercise for 30 minutes before.", "Sit with your back supported, feet flat, legs uncrossed.", "Bare arm resting on a table, cuff at chest height.", "Rest 5 minutes. Don't talk.", "Take at least two readings, 1 to 2 minutes apart.") + "\n\nOne visit is not a diagnosis: guidelines prefer readings taken outside the clinic to confirm high blood pressure.", src="CDC; ESC 2024 guidelines"),
    dict(id="explain", t="Explaining things", body="Patients take in different approaches. Match the approach to the person.\n" + ul("<b>Doctor's orders</b> (1 min): fast, but beliefs often stay.", "<b>Plain summary</b> (4 min) and <b>visual card</b> (4 min): short and clear.", "<b>Show the evidence</b> (8 min): labels, numbers, studies.", "<b>Teach-back</b> (6 min): ask ‘tell me how you'll do it’, never ‘do you understand?’", "<b>Options and risks</b> (6 min): choices side by side, with numbers.", "<b>Step-by-step demo</b> (10 min): do it together."), src="AHRQ teach-back tool"),
    dict(id="adrenal", t="Adrenal fatigue", body="‘No scientific proof exists to support adrenal fatigue as a true medical condition,’ says the Endocrine Society. No test can detect it.\n\nTiredness is real, though. Look for causes such as poor sleep, low iron, depression or sleep apnoea.", src="Endocrine Society"),
    dict(id="sugar", t="HbA1c and prediabetes", body=ul("Under 5.7%: normal", "5.7 to 6.4%: prediabetes", "6.5% or more: diabetes") + "\n\nIn the Diabetes Prevention Program (3,234 adults, about 3 years), new diabetes per 100 people a year: 11.0 with no programme, 7.8 with metformin, 4.8 with a lifestyle programme.", src="CDC; DPP, NEJM 2002"),
    dict(id="antibiotics", t="Antibiotics", tag="Day 2", body="<b>New regional rule: antibiotics only with a confirmed bacterial infection.</b>\n" + ul("Most sore throats, colds and flu are viruses. Antibiotics don't touch them.", "A rapid strep test confirms or rules out strep in 5 minutes.", "Symptom care: fluids, honey, rest, paracetamol if needed.", "Come back if: trouble swallowing or breathing, a high fever, or no better after a week."), src="NICE NG84; WHO"),
    dict(id="risk", t="Absolute and relative risk", tag="Day 2", body="‘Cuts risk by 50%’ is a relative number. Ask: 50% of what?\n" + ul("2 in 1,000 becoming 1 in 1,000 is a 50% cut, but only 1 person in 1,000.", "Ask who was in the trial: age, illness, country.", "Absolute risk, out of 100 people like you, is the number to decide with."), src="Gigerenzer, Risk Savvy; NHS"),
    dict(id="natural", t="‘Natural’ and ‘detox’ claims", tag="Day 2", body=ul("‘Natural’ does not mean safe: licorice raises blood pressure, senna is a laxative.", "Read the ingredients and the warnings, even on tea.", "‘Detox’: your liver and kidneys already do it.", "A personal discount code means someone is paid per sale, even with no #ad."), src="Second Opinion Handbook"),
    dict(id="panacea", t="App scores and reports", tag="Day 3", body="<b>Panacea pilot: lab tests are capped at 4 a day.</b> Patients bring app reports. Before you trust a score:\n" + ul("What did it measure? Phone habits are not blood tests.", "Who is ‘recommended’ next to it? ‘Partner’ means paid.", "Compare it with measured numbers and the red flags.", "Symptom checkers are not for emergencies: chest pain, sudden weakness or speech trouble mean 112.", "No smartphone? Phone and paper bookings stay open; family can help with proxy access.")),
    dict(id="interference", t="When a test result misleads", tag="Day 4", body="A number is only as good as the way it was taken.\n" + ul("<b>Biotin</b> (hair gummies) can make thyroid and other tests falsely abnormal: pause it before testing.", "<b>IgG food panels</b> show what you ate, not what harms you.", "<b>Wrist cuffs</b> held below the heart read high; use a validated upper-arm cuff.", "Never change a medicine because of one home reading: phone the clinic.", "Ask: ‘What else are you taking?’ before trusting any result.")),
    dict(id="devices", t="Devices, leftovers and doses", tag="Day 6", body=ul("<b>Smartwatches</b> count steps and track your pulse. Most can't measure blood pressure, and a ‘heart score’ is not a diagnosis. Check with a cuff.", "<b>Antibiotics are never shared</b> or kept ‘for next time’. Return leftovers to the pharmacy.", "<b>A new rash on an antibiotic:</b> stop it, check for swelling or breathing trouble, and record the allergy.", "<b>More is not faster.</b> Ask exactly how much, and since when. Colchicine, paracetamol and blood thinners all have a ceiling."), src="NHS; EMA; NICE"),
    dict(id="emergency", t="Bleeding on a blood thinner", tag="Day 7", body=ul("Warfarin's effect is measured by the <b>INR</b>. Most people aim for 2 to 3.", "Bruising and a nosebleed that won't stop: <b>check the INR now</b>.", "Look for anything new: ginkgo and turmeric add to the bleeding risk; St John's wort changes warfarin's level.", "A very high INR with bleeding: <b>ambulance</b>, for reversal in hospital (vitamin K and clotting factors).", "Send the medicine list, the supplement and any app log with the patient."), src="NICE CKS; BNF"),
    dict(id="ingredients", t="Reading a supplement label", tag="Day 5", body="Read five things on every box:\n" + ul("<b>Who makes it</b>, and where. Different brands can share one factory.", "<b>What's in it</b>, and how much per dose.", "<b>‘Other medicines’</b>: the interaction line in the small print.", "<b>Warnings</b>: who should not take it.", "<b>Who recommends it</b>, and whether they are paid.") + "\n\nHerbal can interact: St John's wort weakens some heart and blood-pressure tablets; ginkgo and turmeric add to the bleeding risk of blood thinners."),
]

TIPS = [
    ("G1", "Click where you want to go, or use WASD. Click a glowing object to look at it."),
    ("G2", "These are today's five patients, in the order they will come in. Anyone still waiting at closing goes home unseen and pays nothing."),
    ("G3", "Sit down to start the shift. From now on the clock moves only when you act. Reading is always free."),
    ("G4", "The Handbook is your rulebook. Looking something up during a visit costs 1 minute."),
    ("G5", "Call the patient in (2 min). Then click a question: each costs 3 minutes, and new facts appear on the desk."),
    ("G6", "Examine an item to read it (1 min)."),
    ("G7", "Press Space, or the Inspect button, for inspect mode. Click a claim in the notes, then the item that contradicts it. A link costs 2 minutes."),
    ("G8", "Vitals take 3 minutes and give an instant result."),
    ("G9", "Choose how to explain. Patients take in different approaches."),
    ("G10", "Stamp your decision: Treat, Order test, Refer, or Reassure and educate. The note is written as you stamp (2 min)."),
    ("G11", "Before some visits you see what the patient saw last night. It shapes what they believe."),
    ("G12", "Underlined words explain themselves: click the small term buttons under a line. Reading is free."),
    ("G13", "Stuck? Spend 1 Focus on a Deduction. It costs no time."),
    ("G14", "Lab tests cost 2 minutes. Results arrive tomorrow morning, and the patient comes back with them."),
    ("G15", "Watch the reaction. Each patient takes in some approaches better than others, and trust follows."),
    ("G16", "Some problems need hands-on help. In the walkthrough Daniel clicks, and you guide him one step at a time."),
    ("G17", "Options and risks puts the choices side by side, with numbers. Daniel likes to decide for himself."),
    ("G18", "Watch the trust meter. Alex walks out if you lean on authority, or call his ideas a conspiracy theory."),
    ("G19", "Guidance is off for this patient. You know everything you need, and the Red flags page is in the Handbook."),
    ("G20", "This is your day's report. Tonight's bills come out of what you earned."),
    ("G21", "Choose your evening actions. Each one shapes tomorrow. Walking is free."),
    ("D2a", "New rule today: antibiotics only with a confirmed bacterial infection. The page is in your Handbook."),
    ("D2b", "Yesterday's lab results come back with the patient. Check what is on the desk."),
    ("D2c", "Some visitors are not patients. Choices outside the visits change your money, and your story."),
    ("D3a", "The Panacea pilot caps lab tests at four for the whole day. Spend them where a result changes your decision."),
    ("D3b", "Patients now bring app reports. A score is not a diagnosis: ask what it measured and who is recommended."),
    ("D4a", "Home kits and supplements can distort results. Ask what the patient takes before you trust a number."),
    ("D4b", "Calls between patients can cost money or comfort. Your savings carry over to tomorrow."),
    ("D5a", "Compare labels across patients: the maker's address tells you who is really behind a brand."),
    ("D6a", "A smartwatch number is a hint, not a diagnosis. Check it with a proper measurement before anyone changes a medicine."),
    ("D7a", "An emergency: the clock becomes a countdown. Ask, examine, decide. Every minute counts."),
]

APPROACHES = [
    dict(id="orders", name="Doctor's orders", min=1, hint="‘Trust me, do this.’"),
    dict(id="summary", name="Plain summary", min=4, hint="Short, everyday words"),
    dict(id="visual", name="Visual card", min=4, hint="Three pictured steps"),
    dict(id="evidence", name="Show the evidence", min=8, hint="Labels, numbers, studies"),
    dict(id="teachback", name="Teach-back", min=6, hint="They explain it back"),
    dict(id="options", name="Options and risks", min=6, hint="Choices side by side"),
    dict(id="demo", name="Step-by-step demo", min=10, hint="Do it together"),
]

INTAKE = [
    dict(q="A health question comes up. What do you do first?", a=["Look it up on social media or video", "Search several sites and forums myself", "Ask my doctor or pharmacist"]),
    dict(q="A post with 2 million views says a supplement fixes tiredness.", a=["Probably true if so many agree", "Depends on whether it fits what I already know", "I check who made it and what evidence they give"]),
    dict(q="A new health app asks for your contacts and location.", a=["Accept, so it works", "Accept some, refuse some", "Refuse and close it"]),
    dict(q="Your doctor's advice surprises you.", a=["I follow it if it is short and clear", "I check it against what I have read first", "I ask about the risks and the alternatives"]),
    dict(q="Your results are on a portal with a new login.", a=["Easy, done in a minute", "Fine, I will figure it out", "Frustrating; I would rather have paper"]),
    dict(q="Do you share health tips online?", a=["Often, things I like", "Often, things I have researched", "Rarely or never"]),
]

BLIND = [
    dict(id="sofia", who="Sofia", t="Popularity", b="Views and likes can feel like proof. Your check: who says it, how do they know, and what are they selling?", page="sources"),
    dict(id="alex", who="Alex", t="Relevance", b="A claim can be true somewhere and still not fit you. Your check: does it apply to my own numbers?", page="relevance"),
    dict(id="daniel", who="Daniel", t="Digital access", b="Portals and permissions can get in the way of good reasoning. Your check: official portal, untick sharing, ask for paper.", page="portals"),
]

UPGRADES = [
    # Elena's flat: bought in the evening shop. Three comforts at home and Elena wakes up rested (+1 Focus).
    dict(id="plant", room="flat", label="A plant for the desk", desc="Something green in November.", price=8),
    dict(id="lights", room="flat", label="String lights over the bed", desc="Warm light for long evenings.", price=12),
    dict(id="frame", room="flat", label="A frame for the photo", desc="Livia and Elena, at last behind glass.", price=6),
    dict(id="catbed", room="flat", label="A bed for Fibo", desc="He will still sleep on yours.", price=10),
    dict(id="rug", room="flat", label="A round rug by the armchair", desc="Warm feet, and a new favourite spot for Fibo.", price=9),
    dict(id="quilt", room="flat", label="A patchwork quilt", desc="Mustard and teal squares, from the market under the arcades.", price=14),
    dict(id="radio", room="flat", label="An old radio", desc="Evening jazz from Milan, a little crackly.", price=11),
    # Nonna's room at the care home. Two or more, and an evening with her rests Elena too (+1 Focus).
    dict(id="nonna_flowers", room="nonna", label="Fresh flowers for Nonna", desc="Chrysanthemums for her windowsill.", price=5),
    dict(id="nonna_radio", room="nonna", label="A radio for Nonna", desc="So she can sing along to Mina again.", price=10),
    dict(id="nonna_blanket", room="nonna", label="A crocheted blanket", desc="Bright squares for her armchair.", price=9),
    dict(id="nonna_lamp", room="nonna", label="A reading lamp", desc="For the crosswords, without squinting.", price=12),
    dict(id="nonna_album", room="nonna", label="A photo album", desc="Two girls with maths medals, and a picnic by the lake.", price=7),
    dict(id="nonna_pillbox", room="nonna", label="A big-print weekly pill box", desc="One box a day, letters she can read. The right pill at the right time.", price=6),
    # Thank-you gifts from patients after a good day (three or more visits handled correctly). Free.
    dict(id="gift_basil", room="flat", gift=True, day=1, need="prev:bruno1:correct", giver="Bruno Galli", label="A pot of basil", desc="Left at your door with a card: ‘One every eight hours. B.’", price=0),
    dict(id="gift_bread", room="flat", gift=True, day=2, giver="Signora Bruna", label="A warm loaf", desc="‘From the bakery. You look thin, Dottoressa.’", price=0),
    dict(id="gift_drawing", room="flat", gift=True, day=3, need="prev:luca3:correct", giver="Luca Ferraro's daughter", label="A crayon drawing", desc="A doctor with a red cape. ‘Thank you for my papà.’", price=0),
    dict(id="gift_honey", room="flat", gift=True, day=4, need="prev:irene4:correct", giver="Irene Lombardi", label="A jar of mountain honey", desc="‘Back on bread and cheese. Thank you.’", price=0),
    dict(id="gift_flowers", room="flat", gift=True, day=5, need="prev:silvia5:correct", giver="Silvia Galli", label="Autumn flowers", desc="‘From Papà and me.’", price=0),
]

def common():
    return dict(terms=TERMS, pages=PAGES, tips=[dict(id=i, text=t) for i, t in TIPS], approaches=APPROACHES, intake=INTAKE, blind=BLIND, upgrades=UPGRADES)
