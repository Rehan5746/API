using NeptuneEHSS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEHSS.Application.DTOs
{
    public class UpdateIncidentDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Severity Severity { get; set; }
    }
}
