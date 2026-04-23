using Microsoft.EntityFrameworkCore;
using NeptuneEHSS.Domain.Entities;

namespace NeptuneEHSS.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Incident> Incidents { get; set; }
}