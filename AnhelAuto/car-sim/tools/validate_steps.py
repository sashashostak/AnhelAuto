import json
import sys
from pathlib import Path


def load_json(path: Path):
    with path.open("r", encoding="utf-8") as f:
        return json.load(f)


def validate(module_dir: Path) -> int:
    errors = []

    bom_path = module_dir / "bom.json"
    dis_path = module_dir / "steps_disassembly.json"
    asm_path = module_dir / "steps_assembly.json"

    for p in [bom_path, dis_path, asm_path]:
        if not p.exists():
            errors.append(f"Missing file: {p.name}")

    if errors:
        print("\n".join(errors))
        return 1

    bom = load_json(bom_path)
    dis = load_json(dis_path)
    asm = load_json(asm_path)

    part_ids = {p["id"] for p in bom.get("parts", [])}
    if not part_ids:
        errors.append("BOM has no parts")

    def check_steps(steps_json, label):
        step_ids = set()
        for step in steps_json.get("steps", []):
            step_id = step.get("id")
            part_id = step.get("part_id")
            if not step_id:
                errors.append(f"{label}: step missing id")
                continue
            if step_id in step_ids:
                errors.append(f"{label}: duplicate step id: {step_id}")
            step_ids.add(step_id)
            if part_id not in part_ids:
                errors.append(f"{label}: invalid part_id: {part_id}")

    check_steps(dis, "disassembly")
    check_steps(asm, "assembly")

    if errors:
        print("\n".join(errors))
        return 1

    print("OK")
    return 0


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print("Usage: python tools/validate_steps.py <module_dir>")
        sys.exit(1)

    module_dir = Path(sys.argv[1])
    sys.exit(validate(module_dir))
