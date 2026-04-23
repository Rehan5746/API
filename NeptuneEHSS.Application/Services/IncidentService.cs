using NeptuneEHSS.Application.DTOs;
using NeptuneEHSS.Application.Interfaces;
using NeptuneEHSS.Domain.Entities;
using NeptuneEHSS.Domain.Interfaces;

namespace NeptuneEHSS.Application.Services
{
    public class IncidentService(IIncidentRepository _repository) : IIncidentService
    {
        public async Task<int> CreateIncidentAsync(CreateIncidentDto dto)
        {
            Incident incident = new Incident
            {
                Title = dto.Title,
                Description = dto.Description,
                Severity = dto.Severity
            };

            await _repository.AddAsync(incident);

            return incident.Id;
        }

        public async Task<IEnumerable<IncidentResponseDto>> GetAllIncidentsAsync()
        {
            var incidents = await _repository.GetAllAsync();

            return incidents.Select(i => new IncidentResponseDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Severity = i.Severity,
                Status = i.Status,
                CreatedAt = i.CreatedAt
            });
        }

        public async Task<IncidentResponseDto?> GetIncidentByIdAsync(int id)
        {
            var incident = await _repository.GetByIdAsync(id);
            if (incident == null)
            {
                return null;
            }

            return new IncidentResponseDto
            {
                Id = incident.Id,
                Title = incident.Title,
                Description = incident.Description,
                Severity = incident.Severity,
                Status = incident.Status,
                CreatedAt = incident.CreatedAt
            };
        }

        public async Task<IncidentResponseDto?> UpdateIncidentAsync(int id, UpdateIncidentDto dto)
        {
            var incident = await _repository.GetByIdAsync(id);
            if (incident == null)
            {
                return null;
            }

            incident.Title = dto.Title;
            incident.Description = dto.Description;
            incident.Severity = dto.Severity;

            await _repository.UpdateAsync(incident);

            return new IncidentResponseDto
            {
                Id = incident.Id,
                Title = incident.Title,
                Description = incident.Description,
                Severity = incident.Severity,
                Status = incident.Status,
                CreatedAt = incident.CreatedAt
            };
        }

            public async Task<bool> DeleteIncidentAsync(int id)
        {                 
            var incident = await _repository.GetByIdAsync(id);
            if (incident == null)
            {
                return false;
            }
            await _repository.DeleteAsync(incident);
            return true;
        }
        }
    }
