// zjz-log.zkx.ca: receives diagnostic reports from the offline game and lets the developer read them.
//   POST /v1/log        header X-ZJZ-Key or ?k= INGEST_KEY (Unity WWW from Lua cannot set headers),
//                       body: report JSON (max 512 KB) -> {id}
//   GET  /v1/logs       header Authorization: Bearer READ_KEY -> newest 50 {id, metadata}
//   GET  /v1/log/<id>   header Authorization: Bearer READ_KEY -> report body
// Reports expire after 30 days.
const MAX = 512 * 1024;
const TTL = 30 * 24 * 3600;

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
    if (req.method === "GET" && path.startsWith("/v1/")) {
      if (req.headers.get("authorization") !== "Bearer " + env.READ_KEY) return json({ error: "forbidden" }, 403);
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
