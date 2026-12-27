using SocietyVisitorManagement.Services;

namespace SocietyVisitorManagement.Workflows;

// PERSON 6 — Display and summary workflow.
public class VisitorDisplay
{
    private readonly IVisitorService _visitorService;

    public VisitorDisplay(IVisitorService visitorService)
    {
        _visitorService = visitorService;
    }

    // TODO: Display all records with their entry/exit details.
    // TODO: Display how many groups/people are currently inside.
    // Be clear about the difference between number of records and people count.
}
