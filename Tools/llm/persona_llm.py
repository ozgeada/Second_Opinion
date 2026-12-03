"""Pronto, Dottoressa? (working title "Second Opinion") - the persona LLM: one small open model that speaks as Sofia, Daniel or Alex.

Course requirement (Project Requirements, 15 Dec):
  * the name of the Hugging Face model ............ MODEL_ID below
  * the system prompt ................................ build_system_prompt() below
  * the model characteristics (temperature, top_p, top_k, ...) ... GEN_CONFIG below
  * example prompts .................................. examples/ and out/prompt_log.jsonl

How the LLM is used in the game (offline, not at runtime):
  1. persona_spec.py   interviews each persona (Lab00: "ask the personas how they would interact with a
                       game geared towards them") and turns the answers into a machine-readable spec
                       (out/persona_specs.json). The spec is used to set which explanation approaches
                       work for each persona in the game rules.
  2. generate_lines.py writes what each persona says in a visit: the opening complaint, the answers to
                       the doctor's questions, and the reactions to each explanation. Lines go to a
                       review file; only lines a team member approves are merged into the game data.
The LLM never decides what is medically correct. Outcomes are set by the rules in the game data.
"""
import json
import os
import re

# ---------------------------------------------------------------------------
# 1. The model
# ---------------------------------------------------------------------------
# Qwen2.5-1.5B-Instruct (Alibaba Qwen team), Apache-2.0 licence:
#   https://huggingface.co/Qwen/Qwen2.5-1.5B-Instruct
# Why this model:
#   * small enough to run on a normal laptop or a free Colab GPU (about 3 GB in float16);
#   * follows instructions and returns valid JSON reliably for its size;
#   * open licence that allows use in a student project and redistribution of its outputs;
#   * the same model family the Case Zero team used, so results are comparable across the group.
MODEL_ID = "Qwen/Qwen2.5-1.5B-Instruct"

# ---------------------------------------------------------------------------
# 2. Generation settings (the "characteristics of the model")
# ---------------------------------------------------------------------------
# temperature 0.7 : some variety between personas and runs, but still on-topic.
# top_p 0.9       : nucleus sampling, cuts the long tail of odd words.
# top_k 50        : at most the 50 most likely tokens are considered at each step.
# repetition_penalty 1.1 : discourages the model from repeating the same phrase.
# max_new_tokens 160     : one or two spoken sentences plus the JSON wrapper.
GEN_CONFIG = dict(
    do_sample=True,
    temperature=0.7,
    top_p=0.9,
    top_k=50,
    repetition_penalty=1.1,
    max_new_tokens=160,
)
# The persona interview needs longer, more careful answers:
SPEC_CONFIG = dict(GEN_CONFIG, temperature=0.4, max_new_tokens=400)
SEED = 2627  # fixed seed so a run can be repeated

HERE = os.path.dirname(os.path.abspath(__file__))
PERSONA_DIR = os.path.join(HERE, "personas")


# ---------------------------------------------------------------------------
# 3. Persona cards (the data the system prompt is built from)
# ---------------------------------------------------------------------------
def load_persona(pid):
    """Reads personas/<pid>.md: the persona card from the course's Health Literacy set, as used by the team."""
    with open(os.path.join(PERSONA_DIR, pid + ".md"), encoding="utf-8") as f:
        return f.read().strip()


# ---------------------------------------------------------------------------
# 4. The system prompt
# ---------------------------------------------------------------------------
# Built in four blocks, each with a reason:
#   (a) WHO you are   - the persona card, so tone, beliefs and literacy gaps come from the persona data;
#   (b) WHERE you are - the scene, so the line fits the game (a patient in a small-town clinic);
#   (c) RULES         - safety and style: stay in character, never give medical advice, no new medical facts;
#   (d) FORMAT        - JSON only, with the markup the game understands, so Unity can read it without edits.
SYSTEM_TEMPLATE = """You are role-playing a patient in a serious game about health literacy called "Pronto, Dottoressa?".

# Who you are
{persona}

# Where you are
You are sitting at the desk of Dr. Elena Marini, the new doctor in Valdrana, a small town in the hills of Lombardy, northern Italy.
It is {day_label}. The doctor will ask you questions, show you evidence and explain things in different ways.

# Rules
- Speak only as this patient, in the first person, in plain spoken English. One or two short sentences.
- Show your beliefs and your health-literacy gaps honestly, as the persona card describes them.
- Never give medical advice, never name a dose, and never add medical facts that are not in the scene.
- Do not mention that you are an AI, a model or a game character.
- Keep names, brands and numbers exactly as the scene gives them.

# Output
Return JSON only, with no text before or after it:
{{"text": "<what you say>", "emo": "<one of: calm, anxious, defensive, annoyed, relieved, curious>"}}
If the scene marks a claim to include, wrap those words as {{{{claim_id|your words}}}} inside "text"."""


def build_system_prompt(pid, day_label):
    return SYSTEM_TEMPLATE.format(persona=load_persona(pid), day_label=day_label)


# ---------------------------------------------------------------------------
# 5. Loading and calling the model
# ---------------------------------------------------------------------------
_model = None
_tok = None


def load_model():
    """Downloads (first time) and loads the model. Uses a GPU when there is one."""
    global _model, _tok
    if _model is not None:
        return _model, _tok
    import torch
    from transformers import AutoModelForCausalLM, AutoTokenizer, set_seed
    set_seed(SEED)
    _tok = AutoTokenizer.from_pretrained(MODEL_ID)
    dtype = torch.float16 if torch.cuda.is_available() else torch.float32
    _model = AutoModelForCausalLM.from_pretrained(MODEL_ID, torch_dtype=dtype, device_map="auto")
    return _model, _tok


def chat(system, user, config=None):
    """Sends one system + user message pair and returns the model's raw text."""
    model, tok = load_model()
    messages = [{"role": "system", "content": system}, {"role": "user", "content": user}]
    prompt = tok.apply_chat_template(messages, tokenize=False, add_generation_prompt=True)
    inputs = tok(prompt, return_tensors="pt").to(model.device)
    out = model.generate(**inputs, **(config or GEN_CONFIG), pad_token_id=tok.eos_token_id)
    return tok.decode(out[0][inputs["input_ids"].shape[1]:], skip_special_tokens=True).strip()


# ---------------------------------------------------------------------------
# 6. Checking what comes back
# ---------------------------------------------------------------------------
EMOS = {"calm", "anxious", "defensive", "annoyed", "relieved", "curious"}
# phrases that would turn a patient line into medical advice: such lines are rejected
ADVICE = re.compile(r"\b(you should take|take \d+ ?mg|increase your dose|stop taking your)\b", re.I)


def parse_line(raw, need_claim=None):
    """need_claim: one claim id or a list of them that must appear as {{id|...}}.
    Extracts the JSON object, then checks length, emotion, markup and safety.
    Returns (line_dict, None) when the line is usable, or (None, reason) when it must be regenerated."""
    m = re.search(r"\{.*\}", raw, re.S)
    if not m:
        return None, "no JSON object"
    try:
        d = json.loads(m.group(0))
    except json.JSONDecodeError:
        return None, "invalid JSON"
    text, emo = str(d.get("text", "")).strip(), str(d.get("emo", "calm")).strip()
    if not text:
        return None, "empty text"
    if len(text) > 260:
        return None, "too long for a speech bubble"
    if emo not in EMOS:
        emo = "calm"
    if ADVICE.search(text):
        return None, "sounds like medical advice"
    for cid in ([need_claim] if isinstance(need_claim, str) else (need_claim or [])):
        if ("{{" + cid + "|") not in text:
            return None, "claim markup {{%s|...}} missing" % cid
    if re.search(r"\b(AI|language model|as a character)\b", text):
        return None, "broke character"
    return {"text": text, "emo": emo}, None


def generate_line(system, user, need_claim=None, tries=3, config=None):
    """Asks up to `tries` times until a line passes the checks. Returns (line, attempts, last_reason)."""
    reason = None
    for attempt in range(1, tries + 1):
        raw = chat(system, user, config)
        line, reason = parse_line(raw, need_claim)
        if line:
            return line, attempt, None
    return None, tries, reason
