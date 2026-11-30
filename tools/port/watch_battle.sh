#!/usr/bin/env bash
# Print the port battle state every 15 s until it ends (dev build, Offline/Port active).
cd "$(dirname "$0")/../.."
for i in $(seq 1 ${1:-60}); do
  sleep 15
  out=$(bash tools/lua.sh 'local P=OfflineServer.Port; local ok,b=pcall(P.BattleState); local r=P.report or {}; print("f",P.frame,"ended",ok and b.ended,"winner",ok and b.winner,"mm",r.mismatches,"ev",r.events,"in",r.inputs and #r.inputs, r.first and r.first[1])' 10 2>/dev/null | tail -1)
  echo "$out"
  echo "$out" | grep -q "ended	true" && break
done
echo DONE
