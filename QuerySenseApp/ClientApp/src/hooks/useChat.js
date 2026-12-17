import { useCallback, useRef, useState } from "react";
import { clearConversation, sendChat } from "../api/agentApi";

export default function useChat() {
  const conversationId = useRef(crypto.randomUUID());
  const [turns, setTurns] = useState([]);
  const [busy, setBusy] = useState(false);

  const send = useCallback(async (text) => {
    const message = text.trim();
    if (!message) return;
    const id = crypto.randomUUID();
    const patch = (extra) => setTurns((t) => t.map((x) => (x.id === id ? { ...x, ...extra } : x)));
    setTurns((t) => [...t, { id, text: message }]);
    setBusy(true);
    try {
      patch(await sendChat(message, conversationId.current));
    } catch (e) {
      patch({ error: e.message });
    }
    setBusy(false);
  }, []);

  const reset = useCallback(async () => {
    await clearConversation(conversationId.current).catch(() => {});
    conversationId.current = crypto.randomUUID();
    setTurns([]);
  }, []);

  return { turns, busy, send, reset };
}
