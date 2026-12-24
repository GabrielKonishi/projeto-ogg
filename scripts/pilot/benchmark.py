"""Measure the OGG scene probe in a disposable Unity 6000.7.1f1 project."""
import argparse
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
from time import perf_counter

PHASES = ("seed", "edit", "verify")
PREFIX = "OGG_PILOT "
PACKAGE = "com.unity.pipeline"


def run(command, timeout, env=None):
    started = perf_counter()
    proc = subprocess.run(command, capture_output=True, timeout=timeout, env=env)
    return proc, round(perf_counter() - started, 3)


def require_license(cli):
    proc, _ = run([cli, "--json", "--non-interactive", "license", "status"], 30)
    try:
        response = json.loads(proc.stdout)
    except ValueError:
        raise RuntimeError(f"Unity license status unreadable (exit {proc.returncode})") from None
    if proc.returncode or response.get("data", {}).get("active") is not True:
        codes = [error.get("code") for error in response.get("errors", [])]
        raise RuntimeError(f"No active Unity license (exit {proc.returncode}, {codes})")


def stage_probe(project):
    source = Path(__file__).with_name("OggPilotProbe.cs")
    editor_dir = project / "Assets" / "Editor"
    editor_dir.mkdir(exist_ok=True)
    target = editor_dir / source.name
    if target.exists():
        if target.read_bytes() != source.read_bytes():
            raise RuntimeError("A different probe already exists in the target project")
    else:
        shutil.copyfile(source, target)


def measure(args, phase, sample):
    label = f"{args.mode}-{sample}-{phase}"
    log_path = args.logs / f"{label}.log"
    if args.mode == "live":
        expressions = ", ".join(f"OggPilotProbe.{name.title()}()" for name in PHASES)
        code = f'return string.Join("\\n", new[] {{ {expressions} }});'
        command = [
            args.cli, "--json", "--no-banner", "command", "--result-only",
            "--project-path", args.project, "script", "eval", "--code", code,
        ]
        env = None
    else:
        command = [
            args.editor, "-batchmode", "-nographics", "-quit", "-projectPath",
            args.project, "-buildTarget", "WebGL", "-executeMethod",
            "OggPilotProbe.Batch", "-logFile", log_path,
        ]
        env = dict(os.environ, OGG_PILOT_PHASE=phase)
    proc, seconds = run(command, args.timeout, env)
    capture = args.logs / f"{label}.output"
    capture.write_bytes(proc.stdout + b"\n" + proc.stderr)
    if proc.returncode:
        raise RuntimeError(f"{label} exit {proc.returncode}; diagnostics in {capture} and {log_path}")

    result = {
        "seconds": seconds,
        "stdout_bytes": len(proc.stdout),
        "stderr_bytes": len(proc.stderr),
        "editor_launches": int(args.mode != "live"),
    }
    if args.mode == "live":
        reply = json.loads(proc.stdout)
        if not isinstance(reply, str):
            raise RuntimeError(f"{label}: expected a JSON string; see {capture}")
        lines = reply.splitlines()
    else:
        log = log_path.read_text(errors="replace")
        lines = [line[len(PREFIX):] for line in log.splitlines() if line.startswith(PREFIX)]
        result.update(
            log_bytes=log_path.stat().st_size,
            import_lines=log.count("Start importing "),
            domain_reload_lines=log.count("Begin MonoManager ReloadAssembly"),
        )

    expected = PHASES if phase == "all" else (phase,)
    if len(lines) != len(expected) or any(
        not line.startswith(f"{name} PASS ") for line, name in zip(lines, expected)
    ):
        raise RuntimeError(f"{label}: missing or unexpected verification output; see {capture}")
    result["verification"] = lines
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("mode", choices=("stage", "split", "grouped", "live"))
    parser.add_argument("--project", type=Path, required=True, help="Disposable Unity project")
    parser.add_argument("--cli", default="unity")
    parser.add_argument("--editor")
    parser.add_argument("--logs", type=Path)
    parser.add_argument("--samples", type=int, default=3)
    parser.add_argument("--timeout", type=int, default=180)
    args = parser.parse_args()
    args.project = args.project.resolve(strict=True)
    manifest = json.loads((args.project / "Packages" / "manifest.json").read_text())
    version = manifest["dependencies"].get(PACKAGE)
    if args.mode == "stage":
        stage_probe(args.project)
        return
    if not args.logs or args.samples < 1 or args.timeout < 1:
        parser.error("measurement requires --logs, positive --samples and positive --timeout")
    if args.mode == "live":
        if version != "1.2.0":
            parser.error("live measurement requires the pinned Pipeline 1.2.0")
    elif version or not args.editor:
        parser.error("batch control requires --editor and a project without Pipeline")
    args.logs.mkdir(parents=True, exist_ok=True)
    require_license(args.cli)
    if args.mode != "live":
        stage_probe(args.project)
    phases = PHASES if args.mode == "split" else ("all",)
    for sample in range(1, args.samples + 1):
        results = [measure(args, phase, sample) for phase in phases]
        print(json.dumps({"mode": args.mode, "sample": sample, "commands": results}), flush=True)


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, RuntimeError, subprocess.TimeoutExpired) as error:
        sys.exit(f"Pilot stopped: {error}")
