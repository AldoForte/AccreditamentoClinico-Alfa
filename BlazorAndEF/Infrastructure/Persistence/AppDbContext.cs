using BlazorAndEF.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorAndEF.Infrastructure.Persistence;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Requirement> Requirements => Set<Requirement>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<HumanResource> HumanResources => Set<HumanResource>();
    public DbSet<Login>  Logins => Set<Login>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Requirement>()
            .HasMany(r => r.HumanResources)
            .WithMany()
            .UsingEntity(j => j.ToTable("RequirementHumanResources"));
        
        modelBuilder.Entity<Section>()
            .HasOne(s => s.ParentSection)
            .WithMany(s => s.SubSections)                                                                                                                                               
            .HasForeignKey(s => s.ParentSectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}