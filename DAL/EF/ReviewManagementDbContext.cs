using System.Diagnostics;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ReviewManagement.BL.Domain;

namespace ReviewManagement.DAL.EF;

public class ReviewManagementDbContext: IdentityDbContext
{
    public DbSet<Album> Albums { get; set; }
    public DbSet<Critic> Critics { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<ReviewAssignment> ReviewAssignments { get; set; }
    public DbSet<Publisher> Publishers { get; set; }

    public ReviewManagementDbContext(DbContextOptions options)
        : base(options)
    {
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=ReviewManagement.db");
        }
        
        optionsBuilder.LogTo(logMsg => Debug.WriteLine(logMsg), LogLevel.Information);
    }
    
    // Method to create or reset the database
    public bool CreateDatabase(bool shouldDeleteExisting = true)
    {
        if (shouldDeleteExisting)
        {
            // Delete the database if necessary
            Database.EnsureDeleted();
        }

        // Create the database
        return Database.EnsureCreated(); // Return true if the database was created, false if it already existed
    }
    
    //Sprint 4
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // ReviewAssignment relationships
        modelBuilder.Entity<ReviewAssignment>()
            .HasKey(ra => ra.Id);

        modelBuilder.Entity<ReviewAssignment>()
            .HasOne(ra => ra.Review)
            .WithMany(r => r.ReviewAssignments)
            .HasForeignKey(ra => ra.ReviewId);

        modelBuilder.Entity<ReviewAssignment>()
            .HasOne(ra => ra.Critic)
            .WithMany(c => c.ReviewAssignments)
            .HasForeignKey(ra => ra.CriticId);

        // Review and Publisher relationship
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Publisher)
            .WithMany(p => p.Reviews)
            .HasForeignKey(r => r.PublisherId);

        // Album and Review relationship
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Album)
            .WithMany(a => a.Reviews)
            .HasForeignKey(r => r.AlbumId);

        modelBuilder.Entity<Review>()
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();
    }
    
}