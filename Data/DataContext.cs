using Merkadin.Models;
using Microsoft.EntityFrameworkCore;

namespace Merkadin.Data;

public class DataContext : DbContext{
    public virtual DbSet<Market> Markets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){
        string folder = Path.Combine(AppContext.BaseDirectory, "Data");
        Directory.CreateDirectory(folder);
        string dbPath = Path.Combine(folder, "merkadin.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }
}