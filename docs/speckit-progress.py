#!/usr/bin/env python3
"""Spec Kit 進度檢查：看看你做到哪一步了。

用法（在 repo 根目錄執行）：
    python docs/speckit-progress.py                # 檢查 specs/ 底下編號最大的功能
    python docs/speckit-progress.py 002-stock-check # 指定功能資料夾名稱

只讀取檔案，不會修改任何內容。
"""
import re
import sys
from pathlib import Path

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8")

ROOT = Path(__file__).resolve().parent.parent


def read(p: Path) -> str:
    return p.read_text(encoding="utf-8") if p.exists() else ""


def pick_feature() -> Path | None:
    if len(sys.argv) > 1:
        return ROOT / "specs" / sys.argv[1]
    specs = ROOT / "specs"
    dirs = sorted(d for d in specs.glob("[0-9][0-9][0-9]-*") if d.is_dir()) if specs.exists() else []
    return dirs[-1] if dirs else None


def main() -> int:
    feature = pick_feature()
    steps = []  # (標題, 狀態 done/partial/todo, 說明)

    # 0. 環境
    ok_env = (ROOT / ".specify").is_dir() and (ROOT / ".github/skills/speckit-specify/SKILL.md").exists()
    steps.append(("0 環境就緒（.specify/ 與 Copilot skills）", "done" if ok_env else "todo",
                  "" if ok_env else "請先執行 specify init --here --force --integration copilot（Windows 加 --script ps）"))

    # 1. constitution
    c = read(ROOT / ".specify/memory/constitution.md")
    c_ok = bool(c) and "[PRINCIPLE_" not in c and "[PROJECT_NAME]" not in c
    steps.append(("1 /speckit-constitution　專案原則", "done" if c_ok else "todo",
                  "" if c_ok else "constitution.md 仍是範本，請執行 /speckit-constitution"))

    spec = plan = tasks = ""
    fdir = feature
    if fdir and fdir.is_dir():
        spec = read(fdir / "spec.md")
        plan = read(fdir / "plan.md")
        tasks = read(fdir / "tasks.md")

    # 2. specify
    s_ok = bool(spec) and "[FEATURE NAME]" not in spec
    steps.append(("2 /speckit-specify　功能規格 spec.md", "done" if s_ok else "todo",
                  "" if s_ok else "找不到 spec.md，請執行 /speckit-specify"))

    # 3. clarify
    has_clar = "## Clarifications" in spec
    open_marks = len(re.findall(r"\[NEEDS CLARIFICATION", spec))
    if s_ok and has_clar and open_marks == 0:
        st, note = "done", "已有 Clarifications，且沒有待釐清標記"
    elif s_ok and open_marks:
        st, note = "partial", f"spec.md 還有 {open_marks} 個 [NEEDS CLARIFICATION]"
    else:
        st, note = "todo", "（選擇性但強烈建議）執行 /speckit-clarify"
    steps.append(("3 /speckit-clarify　釐清模糊處", st, note))

    # 4. plan
    arts = ["plan.md", "research.md", "data-model.md", "quickstart.md"]
    have = [a for a in arts if fdir and (fdir / a).exists()]
    p_ok = len(have) == len(arts) and "[FEATURE]" not in plan
    if p_ok:
        st, note = "done", "plan / research / data-model / quickstart 都有了"
    elif have:
        st, note = "partial", "缺少：" + "、".join(a for a in arts if a not in have)
    else:
        st, note = "todo", "請執行 /speckit-plan"
    steps.append(("4 /speckit-plan　技術計畫與設計文件", st, note))

    # 5. checklist（選擇性）
    extra = [f for f in (fdir / "checklists").glob("*.md") if f.name != "requirements.md"] if fdir and (fdir / "checklists").is_dir() else []
    steps.append(("5 /speckit-checklist　需求品質檢查（選擇性）", "done" if extra else "info",
                  f"已有 {len(extra)} 份自訂檢查表；請確認逐項由你審查並打勾" if extra else "選擇性，可略過"))

    # 6. tasks
    total = len(re.findall(r"^\s*- \[[ xX]\] ", tasks, re.M))
    done = len(re.findall(r"^\s*- \[[xX]\] ", tasks, re.M))
    steps.append(("6 /speckit-tasks　任務清單 tasks.md", "done" if total else "todo",
                  f"共 {total} 項任務" if total else "請執行 /speckit-tasks"))

    # 7. analyze（唯讀，沒有檔案可檢查）
    steps.append(("7 /speckit-analyze　一致性檢查（唯讀，無檔案）", "info",
                  "請自行確認報告沒有 CRITICAL；有問題就回到對應步驟修正"))

    # 8. implement
    if total:
        pct = done * 100 // total
        st = "done" if done == total else ("partial" if done else "todo")
        steps.append(("8 /speckit-implement　實作（tasks.md 勾選比例）", st, f"{done}/{total} 項完成（{pct}%）"))
    else:
        steps.append(("8 /speckit-implement　實作", "todo", "尚無任務可實作"))

    # 9. converge
    if total and done == total:
        st, note = "partial", "任務都勾完了；請執行 /speckit-converge，直到它回報 Converged"
        if re.search(r"Convergence", tasks):
            note += "（tasks.md 已有 Convergence 區段）"
    else:
        st, note = "todo", "實作完成後執行 /speckit-converge"
    steps.append(("9 /speckit-converge　收斂檢查", st, note))

    icons = {"done": "✅", "partial": "🟡", "todo": "⬜", "info": "ℹ️ "}
    print(f"\nSpec Kit 進度　功能：{fdir.name if fdir else '（尚未建立）'}\n" + "-" * 60)
    for title, st, note in steps:
        print(f"{icons[st]} {title}" + (f"\n     └ {note}" if note else ""))
    scored = [s for s in steps if s[1] != "info"]
    score = sum(1 if s[1] == "done" else 0.5 if s[1] == "partial" else 0 for s in scored)
    pct = int(score * 100 / len(scored))
    bar = "█" * (pct // 5) + "░" * (20 - pct // 5)
    print("-" * 60 + f"\n總進度 [{bar}] {pct}%\n")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
