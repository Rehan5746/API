using NeptuneEHSS.Domain.Enums;

namespace NeptuneEHSS.Application.DTOs
{
    public class CreateIncidentDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public Severity Severity { get; set; }
    }
}