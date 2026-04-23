using System;
using NeptuneEHSS.Domain.Enums;

namespace NeptuneEHSS.Application.DTOs;

public class IncidentResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } 
    public string Description { get; set; }
    public Severity Severity { get; set; }
    public IncidentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}