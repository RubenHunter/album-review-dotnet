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
    
    
}