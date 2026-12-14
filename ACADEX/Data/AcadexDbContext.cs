using AcadexMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace AcadexMvc.Data;

public class AcadexDbContext : DbContext
{
    public AcadexDbContext(DbContextOptions<AcadexDbContext> options) : base(options)
    {
    }

    public DbSet<CareerPath> CareerPaths => Set<CareerPath>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<RoadmapMilestone> RoadmapMilestones => Set<RoadmapMilestone>();
    public DbSet<SkillBreakdown> SkillBreakdowns => Set<SkillBreakdown>();
    public DbSet<RoadmapRequest> RoadmapRequests => Set<RoadmapRequest>();
    public DbSet<CseCourse> CseCourses => Set<CseCourse>();
    public DbSet<EssentialSkill> EssentialSkills => Set<EssentialSkill>();
    public DbSet<SemesterPlan> SemesterPlans => Set<SemesterPlan>();
    public DbSet<LearningResource> LearningResources => Set<LearningResource>();
    public DbSet<ChecklistItem> ChecklistItems => Set<ChecklistItem>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DepartmentTrack> DepartmentTracks => Set<DepartmentTrack>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<InternshipVacancy> InternshipVacancies => Set<InternshipVacancy>();
    public DbSet<InternshipApplication> InternshipApplications => Set<InternshipApplication>();
    public DbSet<GraduateSubscription> GraduateSubscriptions => Set<GraduateSubscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CareerPath>(entity =>
        {
            entity.ToTable("CareerPaths", "dbo");
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students", "dbo");
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasOne(s => s.CareerPath)
                  .WithMany(c => c.Students)
                  .HasForeignKey(s => s.CareerPathId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RoadmapMilestone>(entity =>
        {
            entity.ToTable("RoadmapMilestones", "dbo");
            entity.HasOne(m => m.Student)
                  .WithMany(s => s.RoadmapMilestones)
                  .HasForeignKey(m => m.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SkillBreakdown>(entity =>
        {
            entity.ToTable("SkillBreakdowns", "dbo");
            entity.HasOne(sk => sk.Student)
                  .WithMany(s => s.SkillBreakdowns)
                  .HasForeignKey(sk => sk.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RoadmapRequest>(entity =>
        {
            entity.ToTable("RoadmapRequests", "dbo");
            entity.HasOne(r => r.TargetCareerPath)
                  .WithMany(c => c.RoadmapRequests)
                  .HasForeignKey(r => r.TargetCareerPathId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CseCourse>(entity =>
        {
            entity.ToTable("CseCourses", "dbo");
            entity.HasOne(c => c.CareerPath)
                  .WithMany(cp => cp.Courses)
                  .HasForeignKey(c => c.CareerPathId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<EssentialSkill>().ToTable("EssentialSkills", "dbo");
        modelBuilder.Entity<SemesterPlan>().ToTable("SemesterPlans", "dbo");
        modelBuilder.Entity<LearningResource>().ToTable("LearningResources", "dbo");

        modelBuilder.Entity<ChecklistItem>(entity =>
        {
            entity.ToTable("ChecklistItems", "dbo");
            entity.HasOne(ci => ci.Student)
                  .WithMany()
                  .HasForeignKey(ci => ci.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments", "dbo");
            entity.HasIndex(d => d.Slug).IsUnique();
        });

        modelBuilder.Entity<DepartmentTrack>(entity =>
        {
            entity.ToTable("DepartmentTracks", "dbo");
            entity.HasOne(t => t.Department)
                  .WithMany(d => d.Tracks)
                  .HasForeignKey(t => t.DepartmentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("Companies", "dbo");
        });

        modelBuilder.Entity<InternshipVacancy>(entity =>
        {
            entity.ToTable("InternshipVacancies", "dbo");
            entity.HasOne(v => v.Company)
                  .WithMany(c => c.Vacancies)
                  .HasForeignKey(v => v.CompanyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InternshipApplication>(entity =>
        {
            entity.ToTable("InternshipApplications", "dbo");
            entity.HasOne(a => a.Vacancy)
                  .WithMany(v => v.Applications)
                  .HasForeignKey(a => a.VacancyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GraduateSubscription>(entity =>
        {
            entity.ToTable("GraduateSubscriptions", "dbo");
            entity.HasIndex(s => s.GraduateEmail).IsUnique();
        });
    }
}
