using SocietyVisitorManagement.Models;
using SocietyVisitorManagement.Services;

namespace SocietyVisitorManagement.Workflows;

// PERSON 5 — Registration workflow.
// Collect the required fields, create one Visitor object for the whole group,
// then ask IVisitorService to store it. Do not store a second copy of the array here.
public class VisitorRegistration
{
    private readonly IVisitorService _visitorService;

    public VisitorRegistration(IVisitorService visitorService)
    {
        _visitorService = visitorService;
    }

    // TODO: Implement the registration interaction.
    // Coordinate with Person 8 on how input is read and validated.
}
