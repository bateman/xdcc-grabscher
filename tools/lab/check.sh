#!/usr/bin/env bash
# End-to-end check of a lab build through the Newznab and SABnzbd APIs, the way
# Prowlarr/Sonarr/Radarr use them, against a good, a flaky and a refusing bot,
# one that accepts the connection but sends nothing twice, a passive DCC bot
# and a bot that never answers.
#
#   tools/lab/check.sh <xg build dir>
#
# Expected: good, flaky, mute and passive downloads complete, the refusing and
# the silent bot fail cleanly,
# and grabbing the good release again completes quickly under a new name.
set -euo pipefail
XG="$1"
LAB="$(cd "$(dirname "$0")" && pwd)"
STATE="$(mktemp -d)"
K="0b1f5e2a-6c3d-4e7f-9a8b-1c2d3e4f5a6b"
# fail jobs of silent bots after 30s instead of 15 minutes
export XG_COMPAT_SILENT_BOT_SECONDS=30
# tv downloads get their own folder, movies stay in the download folder
export XG_CATEGORY_FOLDERS=tv
U="http://127.0.0.1:15556"
export NO_PROXY=127.0.0.1 no_proxy=127.0.0.1
trap '"$LAB/stop.sh" "$STATE"' EXIT

ready() {
	for i in $(seq 1 30); do
		curl -sS -m 2 -o /dev/null "$U/sabnzbd/api?mode=version" 2>/dev/null && return 0
		sleep 1
	done
	return 1
}
"$LAB/run.sh" "$XG" "$LAB/scenarios/arr.json" "$STATE" >/dev/null
if ! ready; then
	# the first start can crash creating xgsnapshots.db, the second works
	"$LAB/stop.sh" "$STATE"; "$LAB/run.sh" "$XG" "$LAB/scenarios/arr.json" "$STATE" >/dev/null
	ready || { echo "FAIL: XG did not start"; tail -20 "$STATE/xg.log"; exit 1; }
fi
sleep 5

# The web interface's hubs need its login, the password cookie of the browser.
# The config hub most of all: it returns every password, and the file handlers
# it saves are run as commands. The lab keeps the default password.
negotiate() {
	curl -sS -o /dev/null -w '%{http_code}' ${2:+-b "xg.password=$2"} \
		"$U/signalr/negotiate?clientProtocol=1.4&connectionData=%5B%7B%22name%22%3A%22$1%22%7D%5D"
}
page=$(curl -sS -o /dev/null -w '%{redirect_url}' "$U/")
salt=$(curl -sS -H 'Accept-Language: en' "${page%index.html}js/config/config.js" | sed -n "s/.*'SALT', '\([0-9a-f]*\)'.*/\1/p")
[[ -n "$salt" ]] || { echo "FAIL: no salt in config.js below $page"; exit 1; }
cookie=$(printf '%s' "${salt}xgisgreat${salt}" | sha256sum | cut -d' ' -f1)
for hub in confighub externalhub packethub; do
	code=$(negotiate "$hub")
	[[ $code == 401 || $code == 403 ]] || { echo "FAIL: $hub connects without login (HTTP $code)"; exit 1; }
	code=$(negotiate "$hub" "$cookie")
	[[ $code == 200 ]] || { echo "FAIL: $hub refuses the login cookie (HTTP $code)"; exit 1; }
done
echo "ok   no hub connects without login, all with it"

# The new web interface (UiModule): its files from the ui folder next to XG,
# its index.html for every other /v2 path (the pages of the single-page app),
# and nothing outside that folder.
mkdir -p "$XG/ui/assets"
printf '<!doctype html><title>lab-ui</title>' >"$XG/ui/index.html"
printf 'console.log("lab-asset")' >"$XG/ui/assets/lab.js"
printf 'lab-outside' >"$XG/lab-outside.txt"
for path in /v2 /v2/ /v2/networks /v2/settings/general; do
	[[ $(curl -sS "$U$path") == *lab-ui* ]] || { echo "FAIL: $path does not answer with the UI's index.html"; exit 1; }
done
[[ $(curl -sS "$U/v2/assets/lab.js") == *lab-asset* ]] || { echo "FAIL: /v2/assets/lab.js is not served"; exit 1; }
for path in /v2/../lab-outside.txt /v2/..%2flab-outside.txt /v2/%2e%2e/lab-outside.txt /v2/assets/../../lab-outside.txt; do
	[[ $(curl -sS --path-as-is "$U$path") != *lab-outside* ]] || { echo "FAIL: $path reads a file outside ui/"; exit 1; }
done
echo "ok   /v2 serves the new UI's files and its index.html for every page, nothing outside ui/"
# A connection that names no hub is not asked for the login by SignalR; its
# hub calls must be refused all the same. With the login, a call works.
python3 - "$U" "$cookie" <<'PY'
import json, sys, urllib.error, urllib.parse, urllib.request
u, cookie, q = sys.argv[1], sys.argv[2], "clientProtocol=1.4"
def get(path, data=None, timeout=10, login=False):
    request = urllib.request.Request(u + path, data)
    if login:
        request.add_header("Cookie", "xg.password=" + cookie)
    try:
        return urllib.request.urlopen(request, timeout=timeout).read().decode()
    except urllib.error.HTTPError as e:
        return "HTTP %d" % e.code
    except OSError as e:
        return "error %s" % e
def load(hubs, login):
    neg = get("/signalr/negotiate?" + q + hubs, login=login)
    if not neg.startswith("{"):
        return "negotiate: " + neg
    base = "transport=longPolling&%s&connectionToken=%s%s" % (q, urllib.parse.quote(json.loads(neg)["ConnectionToken"], safe=""), hubs)
    get("/signalr/connect?" + base, login=login)
    call = urllib.parse.urlencode({"data": json.dumps({"H": "confighub", "M": "Load", "A": [], "I": 0})}).encode()
    answer = get("/signalr/send?" + base, call, login=login)
    if '"R"' not in answer:
        answer += " | poll: " + get("/signalr/poll?" + base, timeout=15, login=login)
    return answer
answer = load("", False)
if "IrcPasswort" in answer:
    print("FAIL: a connection without hubs and login called confighub.Load: " + answer[:160]); sys.exit(1)
answer = load("&connectionData=" + urllib.parse.quote('[{"name":"confighub"}]'), True)
if "IrcPasswort" not in answer:
    print("FAIL: confighub.Load does not work with the login: " + answer[:160]); sys.exit(1)
print("ok   no hub call runs without login, with it confighub.Load works")
PY

grab() {
	local link
	link=$(curl -sS "$U/newznab/api?t=search&q=$1&apikey=$K" | grep -o '<link>[^<]*t=get[^<]*' | head -1 | sed 's/<link>//; s/&amp;/\&/g' || true)
	[[ -n "$link" ]] || { echo "FAIL: no search result for $1"; exit 1; }
	curl -sS -o "$STATE/grab.nzb" "$link"
	curl -sS -F "name=@$STATE/grab.nzb" "$U/sabnzbd/api?mode=addfile&cat=$2&apikey=$K&output=json" | grep -q '"status":true' || { echo "FAIL: addfile $1"; exit 1; }
}
grab "good%20show" tv
grab "flaky%20movie" movies
grab "refuse%20show" tv
grab "mute%20show" tv
grab "passive%20show" tv
grab "silent%20show" tv

for i in $(seq 1 40); do
	sleep 3
	history=$(curl -sS "$U/sabnzbd/api?mode=history&apikey=$K")
	[[ $(grep -o '"status":"\(Completed\|Failed\)"' <<<"$history" | wc -l) -ge 6 ]] && break
done

python3 - "$history" <<'PY'
import json, sys
slots = {s["name"]: s for s in json.loads(sys.argv[1])["history"]["slots"]}
expected = {
    "Good.Show.S01E01.720p.mkv": "Completed",
    "Flaky.Movie.2014.1080p.mkv": "Completed",
    "Refuse.Show.S01E01.720p.mkv": "Failed",
    "Mute.Show.S01E01.720p.mkv": "Completed",
    "Passive.Show.S01E01.720p.mkv": "Completed",
    "Silent.Show.S01E01.720p.mkv": "Failed",
}
ok = True
for name, status in expected.items():
    got = slots.get(name, {}).get("status", "missing")
    print(("ok   " if got == status else "FAIL ") + name + ": " + got + " (expected " + status + ")")
    ok = ok and got == status
for name, folder in (("Good.Show.S01E01.720p.mkv", "/dl/tv/"), ("Flaky.Movie.2014.1080p.mkv", "/dl/")):
    storage = slots.get(name, {}).get("storage", "")
    good = storage.endswith(folder + name)
    print(("ok   " if good else "FAIL ") + name + " stored in " + folder + ": " + storage)
    ok = ok and good
sys.exit(0 if ok else 1)
PY

# grabbing the same release again must not wait for the old request timer
# and must not replace the first file
grab "good%20show" tv
for i in $(seq 1 15); do
	sleep 3
	history=$(curl -sS "$U/sabnzbd/api?mode=history&apikey=$K")
	[[ $(grep -o '"status":"\(Completed\|Failed\)"' <<<"$history" | wc -l) -ge 7 ]] && break
done
python3 - "$history" <<'PY'
import json, sys
paths = sorted(s["storage"] for s in json.loads(sys.argv[1])["history"]["slots"]
               if s["name"] == "Good.Show.S01E01.720p.mkv" and s["status"] == "Completed")
ok = len(paths) == 2 and paths[0].endswith("Good.Show.S01E01.720p (1).mkv")
print(("ok   " if ok else "FAIL ") + "second grab of Good.Show.S01E01.720p.mkv: " + ", ".join(paths))
sys.exit(0 if ok else 1)
PY

# every IRC message must be handled once; a second copy of an offer shows up as this
if grep -q "is already connected" "$STATE/xg.log"; then
	echo "FAIL a DCC offer was handled twice:"
	grep "is already connected" "$STATE/xg.log" | head -3
	exit 1
fi
echo "ok   every DCC offer was handled once"
