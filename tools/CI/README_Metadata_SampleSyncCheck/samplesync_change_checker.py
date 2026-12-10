import subprocess
import os
import sys


def main():

    '''
    Usage: python sample_sync.py 
    '''

    readme_script_path = os.path.join(".","tools", "readme_copy", "readme_copy.py")
    metadata_script_path = os.path.join(".", "tools", "metadata_tools", "process_metadata.py")

    print("Copying readmes")
    subprocess.run([sys.executable, readme_script_path], check=True)

    print("Updating metadata")
    subprocess.run([sys.executable, metadata_script_path], check=True)

    return

if __name__ == "__main__":
    main()
