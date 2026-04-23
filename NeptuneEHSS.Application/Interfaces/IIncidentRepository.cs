using NeptuneEHSS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NeptuneEHSS.Domain.Interfaces
{
    public interface IIncidentRepository
    {
        Task AddAsync(Incident incident);
        Task<IEnumerable<Incident>> GetAllAsync();

        Task <Incident?> GetByIdAsync(int id);

        Task UpdateAsync(Incident incident);
        Task DeleteAsync(Incident incident);
    }
}