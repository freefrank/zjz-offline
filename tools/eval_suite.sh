#!/usr/bin/env bash
# Rule-bot evaluation suite (left side = selfBot, right side = opponent)
cd "$(dirname "$0")/.."
run() { echo "== $1"; bash tools/eval.sh "$2" "$3" 10 | python -I -c "
import json,sys
s=json.loads(sys.stdin.read().strip().splitlines()[-1])
g=s['games']
print('  left wins %d/%d' % (s['wins'], s['total']), ' frames', [x.get('frames') for x in g])
print('  left built/upg/heroes', [(x.get('built'), x.get('upgraded'), x.get('heroes')) for x in g])
print('  right built/upg/heroes', [(x.get('oppBuilt'), x.get('oppUpgraded'), x.get('oppHeroes')) for x in g])
"; }
run "L3 vs native hard" 4 '{cfg=40007, controller="native", aiGold=3, selfBot=3}'
run "L2 vs native hard" 3 '{cfg=40007, controller="native", aiGold=3, selfBot=2}'
run "L5 vs L3" 4 '{cfg=40007, controller="rule", botLevel=3, selfBot=5}'
run "L3 vs L5 (sides swapped)" 4 '{cfg=40007, controller="rule", botLevel=5, selfBot=3}'
run "L4 vs L3" 3 '{cfg=40007, controller="rule", botLevel=3, selfBot=4}'
echo SUITE DONE
