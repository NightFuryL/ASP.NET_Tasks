using AspNetAssignments.CQRSTemplate.Entity;
using Microsoft.EntityFrameworkCore;

namespace AspNetAssignments.CQRSTemplate.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
}
