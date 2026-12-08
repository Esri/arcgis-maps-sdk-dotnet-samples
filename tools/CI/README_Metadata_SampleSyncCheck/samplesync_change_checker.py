import subprocess
import os
from pathlib import Path
import re
import sys


def strip_relevant_api_links(markdown):
    return re.sub(
        r'^## Relevant API[ \t]*\n.*?(?=^##[ \t]|\Z)',
        lambda section: re.sub(
            r'^([ \t]*[*-][ \t]+)\[([^\]\n]+)\]\([^\n]*\)([ \t]*)$',
            r'\1\2\3',
            section.group(0),
            flags=re.MULTILINE,
        ),
        markdown.replace('\r\n', '\n'),
        flags=re.MULTILINE | re.DOTALL,
    )


def main():

    '''
    Usage: python sample_sync.py 
    '''

    readme_script_path = os.path.join(".","tools", "readme_copy", "readme_copy.py")
    metadata_script_path = os.path.join(".", "tools", "metadata_tools", "process_metadata.py")

    readmes = {path: path.read_bytes() for path in Path("src").rglob("*.md")}
    print("Copying readmes")
    subprocess.run([sys.executable, readme_script_path], check=True)

    # Restore equivalent READMEs so metadata generation and Git retain platform links.
    ignored = 0
    for path, original in readmes.items():
        if not path.is_file():
            continue
        copied = path.read_bytes()
        if copied == original:
            continue
        original_content = strip_relevant_api_links(original.decode("utf-8"))
        copied_content = strip_relevant_api_links(copied.decode("utf-8"))
        if original_content == copied_content:
            path.write_bytes(original)
            ignored += 1
            if original.replace(b'\r\n', b'\n') != copied.replace(b'\r\n', b'\n'):
                print(f"The following file contained link differences in the Relevant API section, but will not count towards a check failure: {path}")

    print("Updating metadata")
    subprocess.run([sys.executable, metadata_script_path], check=True)

    return

if __name__ == "__main__":
    main()
