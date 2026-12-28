#!/bin/zsh
# final2.sh <men|women> [state]  - export, check, renders on white and black linen, sheet (one Blender at a time)
cd "$(dirname "$0")"
B=/Applications/Blender.app/Contents/MacOS/Blender
G=$1; ST=${2:-s8}
mkdir -p out/renders
$B -b -P finish2.py -- $G $ST 2>&1 | grep -E "hem z|person:|AO baked|FINISH|glb8|note:|WARNING|Error|Traceback|line "
python3 glbinfo.py out/$G.glb | grep -E "bytes|  mesh|COLOR_0|TEXCOORD"
python3 tex2.py out/$G.zones.json trial tmp/${G}_emb.png 4096 > /dev/null
python3 tex2.py out/$G.zones.json trial tmp/${G}_emb_dark.png 4096 dark > /dev/null
python3 tex2.py out/$G.zones.json checker tmp/${G}_chk.png 4096 > /dev/null
$B -b -P render2.py -- out/$G.blend out/renders/${G}_white --views front,q_left,side,back,q_right,shoulder,shoulder_back,neck,armpit,sleeve --shirt shirt --show body,clothes --linen white --emb tmp/${G}_emb.png --ao --res 1400 --samples 32 2>&1 | grep -E "Error|Traceback"
$B -b -P render2.py -- out/$G.blend out/renders/${G}_black --views front,q_left,side,back --shirt shirt --show body,clothes --linen black --emb tmp/${G}_emb_dark.png --ao --res 1400 --samples 32 2>&1 | grep -E "Error|Traceback"
$B -b -P render2.py -- out/$G.blend out/renders/${G}_checker --views front,sleeve --shirt shirt --show body,clothes --linen none --emb tmp/${G}_chk.png --ao --res 1400 --samples 24 2>&1 | grep -E "Error|Traceback"
R=out/renders
python3 sheet.py contact out/${G}_sheet.png 5 1000 "white front=$R/${G}_white_front.png" "white three-quarter=$R/${G}_white_q_left.png" "white side=$R/${G}_white_side.png" "white back=$R/${G}_white_back.png" "white three-quarter right=$R/${G}_white_q_right.png" \
  "black front=$R/${G}_black_front.png" "black three-quarter=$R/${G}_black_q_left.png" "black side=$R/${G}_black_side.png" "black back=$R/${G}_black_back.png" "zones check=$R/${G}_checker_front.png" \
  "shoulder=$R/${G}_white_shoulder.png" "shoulder from behind=$R/${G}_white_shoulder_back.png" "neck=$R/${G}_white_neck.png" "armpit=$R/${G}_white_armpit.png" "sleeve and cuff=$R/${G}_white_sleeve.png"
