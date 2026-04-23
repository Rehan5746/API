using Microsoft.EntityFrameworkCore; 
using NeptuneEHSS.Domain.Entities;
using NeptuneEHSS.Domain.Interfaces;
using NeptuneEHSS.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NeptuneEHSS.Infrastructure.Repositories;

public class IncidentRepository(ApplicationDbContext context) : IIncidentRepository
{
    public async Task AddAsync(Incident incident)
    {
        context.Incidents.Add(incident);
        await context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Incident>> GetAllAsync()
    {
        var data = await context.Incidents.AsNoTracking().ToListAsync();

        return data;
    }

    public async Task<Incident?> GetByIdAsync(int id)
    {

        var dataByID = await context.Incidents.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
        return dataByID;
    }

    public async Task UpdateAsync(Incident incident)
    {
        context.Incidents.Update(incident);
        await context.SaveChangesAsync();
    }
  

    public async Task DeleteAsync(Incident incident)
    {

        context.Incidents.Remove(incident);
        await context.SaveChangesAsync();
    }

}