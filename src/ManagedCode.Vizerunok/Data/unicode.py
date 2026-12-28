"""Rebuild the pinned normalization and simple case tables with Python 3.12."""
import struct
import unicodedata as ud
from pathlib import Path

assert ud.unidata_version == '15.0.0'
with Path(__file__).with_name('Unicode.bin').open('wb') as out:
    for code in range(0x110000):
        char = chr(code)
        lower = char.lower()
        if lower != char and code != 0x130:  # invariant casing leaves dotted I alone
            out.write(struct.pack('<BII', 0, code, ord(lower)))
        if combining := ud.combining(char):
            out.write(struct.pack('<BIB', 1, code, combining))
        mapping = ud.decomposition(char)
        if mapping and not mapping.startswith('<'):
            parts = [int(x, 16) for x in mapping.split()]
            compose = len(parts) == 2 and ud.normalize('NFC', ''.join(map(chr, parts))) == char
            out.write(struct.pack('<BIII', 3 if compose else 2, code, parts[0], parts[1] if len(parts) == 2 else 0))
