import { useCallback, useState } from "react";

/** Runs one API call at a time and tracks loading / result / error. */
export default function useAgentRequest() {
  const [state, setState] = useState({ loading: false, result: null, error: null });

  const run = useCallback(async (fn) => {
    setState({ loading: true, result: null, error: null });
    try {
      setState({ loading: false, result: await fn(), error: null });
    } catch (e) {
      setState({ loading: false, result: null, error: e.message });
    }
  }, []);

  return { ...state, run };
}
