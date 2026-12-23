#!/usr/bin/env python3
"""Build a fresh WebGL package or replay a verified M1 package."""
import argparse
import fcntl
import hashlib
import json
import os
from pathlib import Path, PurePosixPath
import re
import subprocess
import sys
import zipfile

ROOT = Path(__file__).resolve().parents[1]


def git(*args):
    return subprocess.check_output(["git", *args], text=True, cwd=ROOT).strip()


def sha256(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def run_logged(args, log, env=None):
    with log.open("wb") as stream:
        completed = subprocess.run(args, cwd=ROOT, stdout=stream, stderr=subprocess.STDOUT, env=env)
    if completed.returncode:
        lines = log.read_text(errors="replace").splitlines()
        pattern = r"error CS\d+|^error\b|Exception:|AssertionError|^\S*Error:|^\.\./release|Build Failed"
        first_error = next((line for line in lines if re.search(pattern, line, re.I)), "")
        if first_error:
            print(first_error, file=sys.stderr)
        raise RuntimeError(f"exit={completed.returncode} log={log}")


def repo_version():
    return (ROOT / "game/ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[-1]


def validate_zip(archive, extract_to=None):
    with zipfile.ZipFile(archive) as package:
        files = package.namelist()
        if "index.html" not in files or not any(f.startswith("Build/") and f.endswith(".wasm") for f in files):
            raise ValueError("ZIP must contain index.html at the root and a WebAssembly player")
        for name in files:
            path = PurePosixPath(name)
            if path.is_absolute() or ".." in path.parts or "\\" in name:
                raise ValueError(f"unsafe archive entry: {name}")
        if len(set(files)) != len(files):
            raise ValueError("duplicate archive entries")
        bad = package.testzip()
        if bad:
            raise ValueError(f"corrupt archive entry: {bad}")
        if extract_to is not None:
            package.extractall(extract_to)


def build(options, output):
    if git("status", "--porcelain", "--untracked-files=all", "--", "game"):
        raise ValueError("commit game inputs before generating a revision-labelled build")
    revision = git("rev-parse", "HEAD")
    game_tree = git("rev-parse", "HEAD:game")
    unity = options.unity.resolve(strict=True)
    engine_output = output / "player"
    log = output / "unity.log"
    lockfile = ROOT / "game/Library/OggWebBuild.lock"
    lockfile.parent.mkdir(exist_ok=True)
    with lockfile.open("a") as lock:
        try:
            fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except BlockingIOError as exc:
            raise RuntimeError("another OGG WebGL build is using this checkout") from exc
        run_logged([str(unity), "-batchmode", "-nographics", "-quit", "-projectPath",
                    str(ROOT / "game"), "-buildTarget", "WebGL", "-executeMethod",
                    "WebBuild.Run", "-oggOutputPath", str(engine_output), "-logFile", "-"], log)
    version = re.search(r"^Initialize engine version:\s*(\S+)", log.read_text(errors="replace"), re.M)
    if not version or version[1] != repo_version():
        raise ValueError(f"editor version missing or differs from ProjectVersion.txt; log={log}")
    if git("rev-parse", "HEAD:game") != game_tree or git(
        "status", "--porcelain", "--untracked-files=all", "--", "game"
    ):
        raise ValueError("game inputs changed during the build")
    if not (engine_output / "index.html").is_file():
        raise ValueError(f"Unity produced no player; log={log}")
    archive = output / "webgl.zip"
    with zipfile.ZipFile(archive, "x", zipfile.ZIP_DEFLATED) as package:
        for path in sorted(engine_output.rglob("*")):
            if path.is_file():
                package.write(path, path.relative_to(engine_output))
    validate_zip(archive)
    manifest = dict(revision=revision, game_tree=game_tree, unity=version[1], target="WebGL",
                    profile="Development", sha256=sha256(archive))
    (output / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")
    print(f"PASS WebGL {manifest['sha256']} {archive}")


def replay(options, output):
    archive = options.archive.resolve(strict=True)
    actual = sha256(archive)
    if actual != options.sha256.lower():
        raise ValueError(f"ZIP hash mismatch: {actual}")
    web = output / "web"
    validate_zip(archive, web)
    captures = output / "captures"
    captures.mkdir()
    env = dict(os.environ, OGG_WEB=str(web), OGG_CAPTURES=str(captures))
    env.pop("WIDTH", None)
    env.pop("PYTHONOPTIMIZE", None)
    if options.width:
        env["WIDTH"] = options.width
    log = output / "regression.log"
    run_logged([sys.executable, str(ROOT / "scripts/webgl_regression.py")], log, env)
    report = log.read_text(errors="replace")
    for width in ([options.width] if options.width else ["960", "640"]):
        if f"{width} PASS reload, consequence, end, repeat FREE, no errors" not in report:
            raise RuntimeError(f"missing end-to-end pass for width {width}; log={log}")
    (output / "replay.json").write_text(json.dumps(dict(sha256=actual, runner=git("rev-parse", "HEAD"),
        widths=[int(options.width)] if options.width else [960,640]), indent=2) + "\n")
    print(f"PASS M1 regression and captures {actual} {output}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    sub = parser.add_subparsers(dest="mode", required=True)
    fresh = sub.add_parser("build")
    fresh.add_argument("--unity", type=Path, required=True)
    reuse = sub.add_parser("replay")
    reuse.add_argument("--archive", type=Path, required=True)
    reuse.add_argument("--sha256", required=True)
    reuse.add_argument("--width", choices=["960", "640"])
    for command in (fresh, reuse):
        command.add_argument("--out", type=Path, required=True, help="new directory outside the repository")
    options = parser.parse_args()
    output = options.out.resolve()
    if output == ROOT or ROOT in output.parents:
        parser.error("--out must be outside the repository")
    try:
        output.mkdir(parents=True, exist_ok=False)
        if options.mode == "build":
            build(options, output)
        else:
            replay(options, output)
    except (OSError, ValueError, RuntimeError, subprocess.SubprocessError, zipfile.BadZipFile) as exc:
        print(f"FAIL {options.mode}: {exc}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
