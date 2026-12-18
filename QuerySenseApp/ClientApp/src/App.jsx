import { useState } from "react";
import SearchIcon from "@mui/icons-material/Search";
import ChatBubbleOutlineIcon from "@mui/icons-material/ChatBubbleOutlineOutlined";
import AssessmentOutlinedIcon from "@mui/icons-material/AssessmentOutlined";
import DnsOutlinedIcon from "@mui/icons-material/DnsOutlined";
import FactCheckOutlinedIcon from "@mui/icons-material/FactCheckOutlined";
import SmartToyOutlinedIcon from "@mui/icons-material/SmartToyOutlined";
import WbSunnyOutlinedIcon from "@mui/icons-material/WbSunnyOutlined";
import AppShell from "./layout/AppShell";
import AskPage from "./pages/AskPage";
import ChatPage from "./pages/ChatPage";
import ActionPage from "./pages/ActionPage";
import AgentPage from "./pages/AgentPage";
import BriefingPage from "./pages/BriefingPage";
import EvalsPage from "./pages/EvalsPage";
import { getStatus, getSummary } from "./api/agentApi";

const PAGES = [
  { key: "ask", label: "Ask", icon: <SearchIcon />, title: "Ask a question", subtitle: "One-off questions about cases and stages", element: <AskPage /> },
  { key: "chat", label: "Chat", icon: <ChatBubbleOutlineIcon />, title: "Chat", subtitle: "Follow-up questions with conversation memory", element: <ChatPage /> },
  { key: "agent", label: "Agent", icon: <SmartToyOutlinedIcon />, title: "Agent", subtitle: "Give a goal. The agent plans, calls several functions and shows its steps", element: <AgentPage /> },
  { key: "briefing", label: "Briefing", icon: <WbSunnyOutlinedIcon />, title: "Morning briefing", subtitle: "Prepared automatically each day by the agent", element: <BriefingPage /> },
  {
    key: "summary", label: "Summary", icon: <AssessmentOutlinedIcon />, title: "Executive summary", subtitle: "Overdue items, upcoming deadlines and recommendations",
    element: <ActionPage description="Generate an AI-written overview of the current case load." buttonLabel="Generate summary" action={getSummary} />,
  },
  { key: "evals", label: "Evals", icon: <FactCheckOutlinedIcon />, title: "Agent evals", subtitle: "Quality checks that run real questions against the agent", element: <EvalsPage /> },
  {
    key: "status", label: "Status", icon: <DnsOutlinedIcon />, title: "Agent status", subtitle: "LLM provider configuration and available plugin functions",
    element: <ActionPage description="Check the model provider and the functions the agent can call." buttonLabel="Refresh" action={getStatus} autoRun />,
  },
];

export default function App() {
  const [active, setActive] = useState("ask");
  const page = PAGES.find((p) => p.key === active);

  return (
    <AppShell items={PAGES} active={active} onChange={setActive} title={page.title} subtitle={page.subtitle}>
      {/* All pages stay mounted so chat history and results survive tab switches */}
      {PAGES.map((p) => (
        <div key={p.key} hidden={p.key !== active}>{p.element}</div>
      ))}
    </AppShell>
  );
}
