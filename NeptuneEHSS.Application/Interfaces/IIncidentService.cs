using NeptuneEHSS.Application.DTOs;

namespace NeptuneEHSS.Application.Interfaces
{
    public interface IIncidentService
    {
        Task<int> CreateIncidentAsync(CreateIncidentDto dto);
        Task<IEnumerable<IncidentResponseDto>> GetAllIncidentsAsync();

        Task <IncidentResponseDto?> GetIncidentByIdAsync(int id);

        Task<IncidentResponseDto?> UpdateIncidentAsync(int id, UpdateIncidentDto dto);
        Task <bool> DeleteIncidentAsync(int id);

    }
}