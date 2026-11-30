// zjz-log.zkx.ca: receives diagnostic reports from the offline game and lets the developer read them.
//   POST /v1/log        header X-ZJZ-Key or ?k= INGEST_KEY (Unity WWW from Lua cannot set headers),
//                       body: report JSON (max 512 KB) -> {id}
//   GET  /v1/logs       header Authorization: Bearer READ_KEY -> newest 50 {id, metadata}
//   GET  /v1/log/<id>   header Authorization: Bearer READ_KEY -> report body
//   POST /v1/match      same key, body: {install, device, code, summary, record} (max 2 MB) -> {id}
//   GET  /v1/matches    READ_KEY, ?cursor= -> {matches: newest 100 {id, metadata}, cursor}
//   GET  /v1/match/<id> READ_KEY -> match body
// Reports expire after 30 days; matches are kept.
const MAX = 512 * 1024;
const TTL = 30 * 24 * 3600;
const MAX_MATCH = 2 * 1024 * 1024;
const newestFirstId = (suffix) => String(9999999999999 - Date.now()).padStart(13, "0") + "-" + suffix;
const str = (v, n) => String(v === undefined || v === null ? "" : v).slice(0, n);

const json = (o, status = 200) =>
  new Response(JSON.stringify(o), { status, headers: { "content-type": "application/json; charset=utf-8" } });

export default {
  async fetch(req, env) {
    const url = new URL(req.url);
    const path = url.pathname;
    if (req.method === "POST" && path === "/v1/log") {
      if ((req.headers.get("x-zjz-key") || url.searchParams.get("k")) !== env.INGEST_KEY) return json({ error: "forbidden" }, 403);
      const body = await req.text();
      if (body.length === 0 || body.length > MAX) return json({ error: "size" }, 413);
      let meta = {};
      try {
        const r = JSON.parse(body);
        meta = { device: String(r.device || "").slice(0, 80), code: String(r.code || "").slice(0, 40),
                 reason: String(r.reason || "").slice(0, 40) };
      } catch (e) {
        return json({ error: "json" }, 400);
      }
      meta.size = body.length;
      meta.country = req.cf && req.cf.country;
      // newest first when listed: keys sort ascending, so use an inverted timestamp
      const id = String(9999999999999 - Date.now()).padStart(13, "0") + "-" + crypto.randomUUID().slice(0, 8);
      await env.LOGS.put(id, body, { expirationTtl: TTL, metadata: meta });
      return json({ id });
    }
    if (req.method === "POST" && path === "/v1/match") {
      if ((req.headers.get("x-zjz-key") || url.searchParams.get("k")) !== env.INGEST_KEY) return json({ error: "forbidden" }, 403);
      const body = await req.text();
      if (body.length === 0 || body.length > MAX_MATCH) return json({ error: "size" }, 413);
      let r;
      try { r = JSON.parse(body); } catch (e) { return json({ error: "json" }, 400); }
      const s = r.summary || {};
      const meta = { install: str(r.install, 40), device: str(r.device, 60), code: str(r.code, 40),
        match: str(s.id, 40), mode: str(s.mode, 20), win: s.win, frames: s.frames,
        scoreBefore: s.scoreBefore, scoreAfter: s.scoreAfter, size: body.length, country: req.cf && req.cf.country };
      const id = newestFirstId(str(r.install, 8) + "-" + str(s.id, 24).replace(/[^\w-]/g, ""));
      await env.MATCHES.put(id, body, { metadata: meta });
      return json({ id });
    }
    if (req.method === "GET" && path.startsWith("/v1/")) {
      if (req.headers.get("authorization") !== "Bearer " + env.READ_KEY) return json({ error: "forbidden" }, 403);
      if (path === "/v1/matches") {
        const list = await env.MATCHES.list({ limit: 100, cursor: url.searchParams.get("cursor") || undefined });
        return json({ matches: list.keys.map((k) => ({ id: k.name, ...k.metadata })), cursor: list.list_complete ? null : list.cursor });
      }
      const mm = path.match(/^\/v1\/match\/([\w-]+)$/);
      if (mm) {
        const v = await env.MATCHES.get(mm[1]);
        return v === null ? json({ error: "not found" }, 404)
          : new Response(v, { headers: { "content-type": "application/json; charset=utf-8" } });
      }
      if (path === "/v1/logs") {
        const list = await env.LOGS.list({ limit: 50 });
        return json(list.keys.map((k) => ({ id: k.name, ...k.metadata })));
      }
      const m = path.match(/^\/v1\/log\/([\w-]+)$/);
      if (m) {
        const v = await env.LOGS.get(m[1]);
        return v === null ? json({ error: "not found" }, 404)
          : new Response(v, { headers: { "content-type": "application/json; charset=utf-8" } });
      }
    }
    return json({ error: "not found" }, 404);
  },
};
