"""Build the API 13 ICE package, verify it, and optionally deploy it.

Usage (from any directory):
    python api13/build_deploy.py              # build and verify the package
    python api13/build_deploy.py --dry-run    # also compare the package with the deployed copy
    python api13/build_deploy.py --deploy     # also copy the Release output and verify hashes

DALAMUD_HOME must point at the API 13 Dalamud. The deploy destination is machine-local: it is
`deployRoot` in the DalamudPlugins home repo's .local/dalamud.json, one folder above this repo
(dalamud-plugin-build's find_home.py --set-deploy-root writes it). The plugin lands in
<deployRoot>/ICE.
"""
import argparse
import hashlib
import json
import os
import shutil
import subprocess
import sys
import zipfile
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
RELEASE = REPO / "ICE" / "bin" / "Release"
PACKAGE = RELEASE / "ICE" / "latest.zip"
LOCAL_CONFIG = REPO.parent / ".local" / "dalamud.json"
API_LEVEL = 13


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def build() -> None:
    home = os.environ.get("DALAMUD_HOME")
    if not home:
        sys.exit("DALAMUD_HOME is not set.")
    lib_path = home.rstrip("\\/") + os.sep
    result = subprocess.run(
        ["dotnet", "build", str(REPO / "ICE" / "ICE.csproj"), "-c", "Release", "--nologo",
         f"-p:DalamudLibPath={lib_path}"],
        capture_output=True, text=True, encoding="utf-8", errors="replace")
    errors = sorted({line.strip() for line in result.stdout.splitlines() if ": error " in line})
    for line in errors:
        print(line)
    if result.returncode != 0:
        sys.exit(f"Build failed with {len(errors)} distinct error line(s).")
    print("Build succeeded.")


def verify_package() -> None:
    if not PACKAGE.is_file() or PACKAGE.stat().st_size == 0:
        sys.exit(f"Missing package: {PACKAGE}")
    with zipfile.ZipFile(PACKAGE) as package:
        manifest = json.loads(package.read("ICE.json").decode("utf-8-sig"))
    if manifest.get("DalamudApiLevel") != API_LEVEL:
        sys.exit(f"Package DalamudApiLevel is {manifest.get('DalamudApiLevel')}, expected {API_LEVEL}.")
    print(f"Package DalamudApiLevel {API_LEVEL}, AssemblyVersion {manifest['AssemblyVersion']}, sha256 {sha256(PACKAGE)}")


def release_files() -> list[Path]:
    return [p for p in RELEASE.rglob("*") if p.is_file() and p.relative_to(RELEASE).parts[0] != "ICE"]


def destination() -> Path:
    if not LOCAL_CONFIG.is_file():
        sys.exit(f"Missing {LOCAL_CONFIG}; see the usage at the top of this script.")
    root = json.loads(LOCAL_CONFIG.read_text(encoding="utf-8"))["deployRoot"]
    return Path(root) / "ICE"


def compare(target: Path) -> int:
    differing = 0
    for source in release_files():
        deployed = target / source.relative_to(RELEASE)
        if not deployed.is_file() or sha256(deployed) != sha256(source):
            differing += 1
            print(f"differs: {source.relative_to(RELEASE)}")
    return differing


def deploy(target: Path) -> None:
    for source in release_files():
        deployed = target / source.relative_to(RELEASE)
        deployed.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(source, deployed)
    differing = compare(target)
    if differing:
        sys.exit(f"{differing} deployed file(s) do not match the Release output.")
    print(f"Deployed {len(release_files())} files to {target}; every SHA-256 matches.")


def main() -> None:
    parser = argparse.ArgumentParser()
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--dry-run", action="store_true", help="compare with the deployed copy, copy nothing")
    mode.add_argument("--deploy", action="store_true", help="copy the Release output and verify it")
    args = parser.parse_args()

    build()
    verify_package()
    if args.dry_run:
        target = destination()
        print(f"{compare(target)} of {len(release_files())} file(s) differ from {target}.")
    elif args.deploy:
        deploy(destination())


if __name__ == "__main__":
    main()
