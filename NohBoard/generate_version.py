#!/usr/bin/env python3
"""Cross-platform replacement for gotri.exe template substitution on non-Windows builds."""
import pathlib
import re
import sys


def main():
    if len(sys.argv) != 4:
        sys.exit("Usage: generate_version.py <version> <template_path> <output_path>")

    version = sys.argv[1].strip()
    if not version.startswith("v"):
        version = "v" + version
    numeric = version.lstrip("v").split("-")[0]
    parts = numeric.split(".")
    while len(parts) < 3:
        parts.append("0")
    four_part = ".".join(parts[:3]) + ".0"

    src = pathlib.Path(sys.argv[2]).read_text(encoding="utf-8")
    out = src
    out = re.sub(r'public const string Get = ".*?";', f'public const string Get = "{version}";', out)
    out = re.sub(r'AssemblyVersion\(".*?"\)', f'AssemblyVersion("{four_part}")', out)
    out = re.sub(r'AssemblyFileVersion\(".*?"\)', f'AssemblyFileVersion("{four_part}")', out)
    out = re.sub(r'AssemblyInformationalVersion\(".*?"\)', f'AssemblyInformationalVersion("{version}")', out)

    pathlib.Path(sys.argv[3]).write_text(out, encoding="utf-8")


if __name__ == "__main__":
    main()
