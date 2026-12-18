const ROOT = import.meta.env.VITE_API_BASE ?? "";
const BASE = `${ROOT}/api/aiagent`;

async function request(path, options = {}) {
  const url = path.startsWith("/api/") ? ROOT + path : BASE + path; // "/api/..." paths address other controllers
  const res = await fetch(url, { headers: { "Content-Type": "application/json" }, ...options });
  let body = null;
  try { body = await res.json(); } catch { /* not JSON */ }
  if (body === null) throw new Error(`HTTP ${res.status}: the server sent no JSON. Is the API running?`);
  return { status: res.status, body };
}

const post = (path, payload) => request(path, { method: "POST", body: JSON.stringify(payload) });

export const askQuestion = (question) => post("/ask", { question });
export const sendChat = (message, conversationId) => post("/chat", { message, conversationId });
export const getSummary = () => request("/summary");
export const getStatus = () => request("/status");
export const clearConversation = (id) => request(`/conversations/${id}`, { method: "DELETE" });

// Agent mode and daily briefing. Briefing endpoints wrap the agent response in { generatedUtc, result }.
const unwrap = (r) => ({ status: r.status, body: r.body.result ?? r.body });

export const runAgent = (goal) => post("/agent", { goal });
export const getLatestBriefing = async () => unwrap(await request("/briefing/latest"));
export const runBriefing = async () => unwrap(await request("/briefing/run", { method: "POST" }));

// Agent evals (EvalsController)
export const runEvals = () => request("/api/evals/run", { method: "POST" });
