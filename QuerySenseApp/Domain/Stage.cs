namespace QuerySenseApp.Domain
{
    public class Stage
    {
        public int Recno { get; set; }
        public string? Title { get; set; }
        public Guid? Guid { get; set; }
        public int? Calcdays { get; set; }
        public int? ProlongedCalcdays { get; set; }
        public int? Recalc { get; set; }
        public string? Notes { get; set; }
        public string? NoteProlongedCalcdays { get; set; }
        public int? StatRecno { get; set; }
        public int? StasRecno { get; set; }
        public int? StacRecno { get; set; }
        public int? PmRecno { get; set; }
        public int? Sort { get; set; }
        public int? Owner { get; set; }
        public int? Orgunit { get; set; }
        public int? Checklist { get; set; }
        public DateTime? Insertdate { get; set; }
        public DateTime? Updatedate { get; set; }
        public int? Insertby { get; set; }
        public int? Updateby { get; set; }
        public int? CaRecno { get; set; }
        public int? PrRecno { get; set; }
        public DateTime? Deadlinedate { get; set; }
        public int? Remainingdays { get; set; }
        public int? Useddays { get; set; }
        public string? Deadlinedatereason { get; set; }
        public int? EbyatRecno { get; set; }
        public int? Isinitialized { get; set; }
        public DateTime? Closedate { get; set; }
        public int? Isactivitiesinitiated { get; set; }
        public int? Ischecklistsinitiated { get; set; }
        public int? Ismilestonesinitiated { get; set; }
        public string? ProcessMark { get; set; }
        public string? ProcessId { get; set; }
        public int? Altdeadlineforpoliticalproc { get; set; }

        // --- Behaviour: every answer comes from StageRules, the single source of the business rules ---
        public bool IsClosed => StageRules.IsClosed(this);
        public bool IsOverdue => StageRules.IsOverdue(this);
        public int DaysOverdue => StageRules.DaysOverdue(this);
        public bool IsDueWithin(int days) => StageRules.IsDueWithin(this, days);
    }
}
