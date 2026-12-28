#!/bin/zsh
# run2.sh <men|women> [from_stage]  - build2 + sim2 stages sew, sew2, hang, lower1, lower2, comb, settle1, settle2
# (one Blender at a time; the final state is work/<g>_s8.blend)
cd "$(dirname "$0")"
B=/Applications/Blender.app/Contents/MacOS/Blender
G=$1; FROM=${2:-0}
[ $FROM -le 0 ] && $B -b -P build2.py -- $G 2>&1 | grep -E "BUILD|Error|Traceback|line "
i=1
for st in "s0 s1 sew" "s1 s2 sew2" "s2 s3 hang" "s3 s4 lower1" "s4 s5 lower2" "s5 s6 comb" "s6 s7 settle1" "s7 s8 settle2"; do
  if [ $FROM -le $i ]; then $B -b -P sim2.py -- $G ${=st} 2>&1 | grep -E "DONE|open seam|Error|Traceback|nan=True"; fi
  i=$((i+1))
done
echo "RUN_DONE $G"
