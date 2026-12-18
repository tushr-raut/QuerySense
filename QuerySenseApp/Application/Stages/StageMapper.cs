using QuerySenseApp.Domain;

namespace QuerySenseApp.Application.Stages
{
    /// <summary>Which fields a query returns. Smaller views keep LLM prompts short.</summary>
    public enum StageView { Overdue, Closed, Upcoming, Detail, Search, Full }

    public static class StageMapper
    {
        public static StageDto ToDto(Stage s, StageView view) => view switch
        {
            StageView.Overdue => new StageDto
            {
                Recno = s.Recno, Title = s.Title, Deadlinedate = s.Deadlinedate, Calcdays = s.Calcdays, Useddays = s.Useddays,
                Remainingdays = s.Remainingdays, ProlongedCalcdays = s.ProlongedCalcdays, DaysOverdue = s.DaysOverdue
            },
            StageView.Closed => new StageDto
            {
                Recno = s.Recno, Title = s.Title, Deadlinedate = s.Deadlinedate, Closedate = s.Closedate,
                Remainingdays = s.Remainingdays, Calcdays = s.Calcdays, ProlongedCalcdays = s.ProlongedCalcdays
            },
            StageView.Upcoming => new StageDto
            {
                Recno = s.Recno, Title = s.Title, Deadlinedate = s.Deadlinedate,
                Remainingdays = s.Remainingdays, Calcdays = s.Calcdays, ProlongedCalcdays = s.ProlongedCalcdays
            },
            StageView.Search => new StageDto
            {
                Recno = s.Recno, Title = s.Title, Deadlinedate = s.Deadlinedate, Closedate = s.Closedate, Remainingdays = s.Remainingdays,
                Calcdays = s.Calcdays, Useddays = s.Useddays, ProlongedCalcdays = s.ProlongedCalcdays, Notes = s.Notes
            },
            StageView.Detail => Detail(s),
            _ => Full(s)
        };

        private static StageDto Detail(Stage s) => new()
        {
            Recno = s.Recno, Title = s.Title, Deadlinedate = s.Deadlinedate, Closedate = s.Closedate, Remainingdays = s.Remainingdays,
            Calcdays = s.Calcdays, Useddays = s.Useddays, ProlongedCalcdays = s.ProlongedCalcdays, Notes = s.Notes, DaysOverdue = s.DaysOverdue
        };

        private static StageDto Full(Stage s)
        {
            var dto = Detail(s);
            dto.Insertdate = s.Insertdate;
            dto.Updatedate = s.Updatedate;
            dto.Owner = s.Owner;
            dto.Orgunit = s.Orgunit;
            return dto;
        }
    }
}
