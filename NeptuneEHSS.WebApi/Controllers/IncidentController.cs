using Microsoft.AspNetCore.Mvc;
using NeptuneEHSS.Application.DTOs;
using NeptuneEHSS.Application.Interfaces;

namespace NeptuneEHSS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController(IIncidentService incidentService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentDto request)
    {
        var incidentID = await incidentService.CreateIncidentAsync(request);
        var incident = await incidentService.GetIncidentByIdAsync(incidentID);

        return CreatedAtAction(nameof(GetIncidentById), new { id = incidentID }, incident);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<IncidentResponseDto>))]
    public async Task<IActionResult> GetAllIncidents()
    {
        var incidents = await incidentService.GetAllIncidentsAsync();
        return Ok(incidents);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetIncidentById(int id)
    {
        var incident = await incidentService.GetIncidentByIdAsync(id);

        if (incident == null)
        {
            return NotFound(new { Message = "Incident not found" });
        }
        return Ok(incident);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateIncident(int id, [FromBody] UpdateIncidentDto dto)
    {
        var updatedIncident = await incidentService.UpdateIncidentAsync(id, dto);

        if (updatedIncident == null)
        {
            return NotFound(new { Message = "Incident not found" });
        }
        return Ok(updatedIncident);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteIncident(int id)
    {
        var isDeleted = await incidentService.DeleteIncidentAsync(id);
        if (!isDeleted)
        {
            return NotFound(new { Message = "Incident not found" });
        }
        return NoContent();
    }
}