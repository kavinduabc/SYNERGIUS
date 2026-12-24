using Microsoft.EntityFrameworkCore;
using Synergius.Api.Model.Organization;

namespace Synergius.Api.Model;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Branch> Branches => Set<Branch>();
}
