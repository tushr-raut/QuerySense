using System.Linq.Expressions;

namespace QuerySenseApp.Domain
{
    /// <summary>
    /// The business rules for stages, defined exactly once.
    /// Each rule is an expression, so the database filters with it (EF Core turns it into SQL)
    /// and in-memory code evaluates the very same definition. They cannot drift apart.
    /// </summary>
    public static class StageRules
    {
        /// <summary>Largest page any query may return, to keep responses small for the LLM.</summary>
        public const int MaxPageSize = 50;

        /// <summary>Window used for the "upcoming deadlines" figure in statistics.</summary>
        public const int UpcomingWindowDays = 7;

        public static readonly Expression<Func<Stage, bool>> Closed =
            s => s.Closedate.HasValue;

        public static readonly Expression<Func<Stage, bool>> Open =
            s => !s.Closedate.HasValue;

        /// <summary>Overdue: not closed, and the days used exceed the calculated days allowed.</summary>
        public static readonly Expression<Func<Stage, bool>> Overdue =
            s => s.Calcdays.HasValue && s.Useddays.HasValue && s.Calcdays.Value < s.Useddays.Value && !s.Closedate.HasValue;

        /// <summary>Due soon: not closed, and 0 to <paramref name="days"/> days remain.</summary>
        public static Expression<Func<Stage, bool>> DueWithin(int days)
        {
            var window = Math.Max(0, days);
            return s => s.Remainingdays.HasValue && s.Remainingdays.Value >= 0 && s.Remainingdays.Value <= window && !s.Closedate.HasValue;
        }

        public static Expression<Func<Stage, bool>> HasInitStatus(int isInitialized) =>
            s => s.Isinitialized == isInitialized;

        public static Expression<Func<Stage, bool>> MatchesKeyword(string term) =>
            s => (s.Title != null && s.Title.Contains(term)) || (s.Notes != null && s.Notes.Contains(term));

        /// <summary>Converts a requested size to a safe page size. Zero or less means "no limit".</summary>
        public static int? ClampPageSize(int requested) =>
            requested > 0 ? Math.Min(requested, MaxPageSize) : null;

        // In-memory evaluation of the same rules
        private static readonly Func<Stage, bool> OverdueCheck = Overdue.Compile();

        public static bool IsClosed(Stage stage) => stage.Closedate.HasValue;

        public static bool IsOverdue(Stage stage) => OverdueCheck(stage);

        public static int DaysOverdue(Stage stage) =>
            IsOverdue(stage) ? stage.Useddays!.Value - stage.Calcdays!.Value : 0;

        public static bool IsDueWithin(Stage stage, int days) => DueWithin(days).Compile()(stage);
    }
}
