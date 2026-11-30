#!/usr/bin/env bash
# Read reports from zjz-log.zkx.ca. Needs READ_KEY in ~/.config/zjz/logsink.env (not in git).
#   tools/logsink/read.sh            newest 50 reports (id, device, code, reason, size, country)
#   tools/logsink/read.sh <id>       one report: header fields, then the log lines
#   tools/logsink/read.sh latest     the newest report
set -e
. "$HOME/.config/zjz/logsink.env"
H="Authorization: Bearer $READ_KEY"
B=https://zjz-log.zkx.ca/v1
id="$1"
if [ -z "$id" ]; then curl -s "$B/logs" -H "$H" | python -c "import json,sys; [print(x) for x in json.load(sys.stdin)]"; exit; fi
if [ "$id" = latest ]; then id=$(curl -s "$B/logs" -H "$H" | python -c "import json,sys; print(json.load(sys.stdin)[0]['id'])"); fi
curl -s "$B/log/$id" -H "$H" | python -c "
import json,sys
d=json.load(sys.stdin)
for k,v in d.items():
    if k!='lines': print(f'{k}: {v}')
print('----')
print('\n'.join(d.get('lines',[])))"
