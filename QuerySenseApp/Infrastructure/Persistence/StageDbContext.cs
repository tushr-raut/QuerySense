using Microsoft.EntityFrameworkCore;
using QuerySenseApp.Domain;

namespace QuerySenseApp.Infrastructure.Persistence
{
    public class StageDbContext : DbContext
    {
        public StageDbContext(DbContextOptions<StageDbContext> options) : base(options)
        {
        }

        public DbSet<Stage> Stages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure StaStage entity to map to sta_stage table
            modelBuilder.Entity<Stage>(entity =>
            {
                entity.ToTable("sta_stage");
                entity.HasKey(e => e.Recno);

                // Configure primary key
                entity.Property(e => e.Recno)
                    .HasColumnName("sta_recno")
                    .ValueGeneratedOnAdd();

                // Configure all properties with their corresponding column names
                entity.Property(e => e.Title)
                    .HasColumnName("sta_title")
                    .HasMaxLength(500);

                entity.Property(e => e.Guid)
                    .HasColumnName("sta_guid");

                entity.Property(e => e.Calcdays)
                    .HasColumnName("sta_calcdays");

                entity.Property(e => e.ProlongedCalcdays)
                    .HasColumnName("sta_prolongedcalcdays");

                entity.Property(e => e.Recalc)
                    .HasColumnName("sta_recalc");

                entity.Property(e => e.Notes)
                    .HasColumnName("sta_notes")
                    .HasMaxLength(2000);

                entity.Property(e => e.NoteProlongedCalcdays)
                    .HasColumnName("sta_noteprolongedcalcdays")
                    .HasMaxLength(2000);

                entity.Property(e => e.StatRecno)
                    .HasColumnName("sta_stat_recno");

                entity.Property(e => e.StasRecno)
                    .HasColumnName("sta_stas_recno");

                entity.Property(e => e.StacRecno)
                    .HasColumnName("sta_stac_recno");

                entity.Property(e => e.PmRecno)
                    .HasColumnName("sta_pm_recno");

                entity.Property(e => e.Sort)
                    .HasColumnName("sta_sort");

                entity.Property(e => e.Owner)
                    .HasColumnName("sta_owner");

                entity.Property(e => e.Orgunit)
                    .HasColumnName("sta_orgunit");

                entity.Property(e => e.Checklist)
                    .HasColumnName("sta_checklist");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("sta_insertdate");

                entity.Property(e => e.Updatedate)
                    .HasColumnName("sta_updatedate");

                entity.Property(e => e.Insertby)
                    .HasColumnName("sta_insertby");

                entity.Property(e => e.Updateby)
                    .HasColumnName("sta_updateby");

                entity.Property(e => e.CaRecno)
                    .HasColumnName("sta_ca_recno");

                entity.Property(e => e.PrRecno)
                    .HasColumnName("sta_pr_recno");

                entity.Property(e => e.Deadlinedate)
                    .HasColumnName("sta_deadlinedate");

                entity.Property(e => e.Remainingdays)
                    .HasColumnName("sta_remainingdays");

                entity.Property(e => e.Useddays)
                    .HasColumnName("sta_useddays");

                entity.Property(e => e.Deadlinedatereason)
                    .HasColumnName("sta_deadlinedatereason")
                    .HasMaxLength(500);

                entity.Property(e => e.EbyatRecno)
                    .HasColumnName("sta_ebyat_recno");

                entity.Property(e => e.Isinitialized)
                    .HasColumnName("sta_isinitialized");

                entity.Property(e => e.Closedate)
                    .HasColumnName("sta_closedate");

                entity.Property(e => e.Isactivitiesinitiated)
                    .HasColumnName("sta_isactivitiesinitiated");

                entity.Property(e => e.Ischecklistsinitiated)
                    .HasColumnName("sta_ischecklistsinitiated");

                entity.Property(e => e.Ismilestonesinitiated)
                    .HasColumnName("sta_ismilestonesinitiated");

                entity.Property(e => e.ProcessMark)
                    .HasColumnName("sta_process_mark")
                    .HasMaxLength(100);

                entity.Property(e => e.ProcessId)
                    .HasColumnName("sta_process_id")
                    .HasMaxLength(100);

                entity.Property(e => e.Altdeadlineforpoliticalproc)
                    .HasColumnName("sta_altdeadlineforpoliticalproc");
            });
        }
    }
}
