import { useEffect, useRef } from "react";

export default function useScrollToBottom(dependency) {
  const ref = useRef(null);
  useEffect(() => {
    ref.current?.scrollIntoView({ behavior: "smooth", block: "end" });
  }, [dependency]);
  return ref;
}
