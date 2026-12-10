#!/usr/bin/env python3

import subprocess as sp

def main():

    print("** Starting sample sync **")
    sp.run(['python3', '/samplesync_change_checker.py'], check=True)


if __name__ == '__main__':
    main()