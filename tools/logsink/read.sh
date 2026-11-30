#!/usr/bin/env bash
# Read reports from zjz-log.zkx.ca. Needs READ_KEY in ~/.config/zjz/logsink.env (not in git).
#   tools/logsink/read.sh            newest 50 reports (id, device, code, reason, size, country)
#   tools/logsink/read.sh <id>       one report: header fields, then the log lines
#   tools/logsink/read.sh latest     the newest report
#   tools/logsink/read.sh matches    newest 100 uploaded matches (metadata)
#   tools/logsink/read.sh match <id> one match record (JSON: install, device, code, summary, record)
set -e
. "$HOME/.config/zjz/logsink.env"
H="Authorization: Bearer $READ_KEY"
B=https://zjz-log.zkx.ca/v1
id="$1"
if [ "$id" = matches ]; then curl -s "$B/matches" -H "$H" | python -c "import json,sys; [print(x) for x in json.load(sys.stdin)['matches']]"; exit; fi
if [ "$id" = match ]; then curl -s "$B/match/$2" -H "$H"; echo; exit; fi
if [ -z "$id" ]; then curl -s "$B/logs" -H "$H" | python -c "import json,sys; [print(x) for x in json.load(sys.stdin)]"; exit; fi
if [ "$id" = latest ]; then id=$(curl -s "$B/logs" -H "$H" | python -c "import json,sys; print(json.load(sys.stdin)[0]['id'])"); fi
curl -s "$B/log/$id" -H "$H" | python -c "
import json,sys
d=json.load(sys.stdin)
for k,v in d.items():
    if k!='lines': print(f'{k}: {v}')
print('----')
print('\n'.join(d.get('lines',[])))"
