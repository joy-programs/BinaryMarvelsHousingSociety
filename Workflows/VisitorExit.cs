using SocietyVisitorManagement.Services;

namespace SocietyVisitorManagement.Workflows;

// PERSON 7 — Visitor exit workflow.
public class VisitorExit
{
    private readonly IVisitorService _visitorService;

    public VisitorExit(IVisitorService visitorService)
    {
        _visitorService = visitorService;
    }

    // TODO: Show visitors who are currently inside.
    // TODO: Let the operator choose one record and mark its ExitTime.
    // TODO: Prevent an already-exited visitor from being exited again.
}
