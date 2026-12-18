using System;
using GRES.Data.Models;
using Microsoft.EntityFrameworkCore;
using GRES.Services.Lifetime.PlatformServices;
using System.IO;

namespace GRES.Data;

public class DBContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    // public DbSet<Game> Games => Set<Game>();
    public DBContext() 
    {
        Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { 
        string path = GetOrCreatePathForDB();
        optionsBuilder.UseSqlite($"Data Source={path}");
    }
    
    private static string GetOrCreatePathForDB()
    {
        string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string dbFolder = Path.Combine(appDataPath, "GRES");
        Directory.CreateDirectory(dbFolder);
        string dbPath = Path.Combine(dbFolder, "database.db");

        return dbPath;
    }
}
