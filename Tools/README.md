# Tools · content pipeline

```
persona LLMs (offline)  ->  approved lines in content/*.py  ->  make_data.py  ->  Assets/StreamingAssets/Data/*.json  ->  validate_data.py  ->  Unity
```

- `content/common_data.py`: terms, Handbook pages, tips, explanation approaches, intake questions, blind spots, shop items.
- `content/day0_data.py`, `day1_data.py`, `day2_data.py`: patients (chips, items, links, counsel reactions, outcome rules), town lines, evening, cutscenes, tutorial steps.
- `content/make_data.py`: writes the JSON the game reads.
- `validate_data.py`: checks that every id used by a rule, chip, link, tip or tutorial step exists.

Regenerate and check (from the project folder):

```
python Tools/content/make_data.py Assets/StreamingAssets/Data
python Tools/validate_data.py Assets/StreamingAssets/Data
```

The LLM step (Hugging Face model, system prompts per persona, temperature/top_p/top_k, example prompts) comes next. It fills the dialogue fields listed in `Docs/Data_Format.md`. Medical correctness always stays in the rules (`outcomes`, `literacyNeed`), never in generated text.
