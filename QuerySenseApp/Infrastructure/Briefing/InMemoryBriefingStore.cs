using QuerySenseApp.Application.Briefing;

namespace QuerySenseApp.Infrastructure.Briefing
{
    public class InMemoryBriefingStore : IBriefingStore
    {
        private readonly List<BriefingRecord> _items = new();
        private readonly object _lock = new();

        public BriefingRecord? Latest { get { lock (_lock) return _items.LastOrDefault(); } }
        public IReadOnlyList<BriefingRecord> History { get { lock (_lock) return _items.ToList(); } }

        public void Save(BriefingRecord record)
        {
            lock (_lock)
            {
                _items.Add(record);
                if (_items.Count > 14) _items.RemoveAt(0);
            }
        }
    }
}
