"""Second Opinion - writes the approved dialogue banks as JSON for Unity.

The persona LLMs draft lines offline; the approved text lives in the *_data.py
modules (common, day0 ... day7). This script dumps them to
Assets/StreamingAssets/Data/*.json, which the game reads at runtime.

usage: python make_data.py <output folder>
"""
import json, os, sys
from common_data import common
from day0_data import day0
from day1_data import day1
from day2_data import day2
from day3_data import day3
from day4_data import day4
from day5_data import day5
from day6_data import day6
from day7_data import day7


def clean(x):
    """Drop None values and empty containers so JsonUtility never sees null objects."""
    if isinstance(x, dict):
        out = {}
        for k, v in x.items():
            v = clean(v)
            if v is None:
                continue
            out[k] = v
        return out
    if isinstance(x, list):
        return [clean(v) for v in x if v is not None]
    return x


def main():
    out = sys.argv[1] if len(sys.argv) > 1 else "."
    os.makedirs(out, exist_ok=True)
    files = {"common.json": common(), "day0.json": day0(), "day1.json": day1(), "day2.json": day2(), "day3.json": day3(), "day4.json": day4(), "day5.json": day5(), "day6.json": day6(), "day7.json": day7()}
    for name, data in files.items():
        path = os.path.join(out, name)
        with open(path, "w", encoding="utf-8") as f:
            json.dump(clean(data), f, ensure_ascii=False, indent=1)
        print("wrote", path, os.path.getsize(path), "bytes")


if __name__ == "__main__":
    main()
