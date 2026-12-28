using SocietyVisitorManagement.Models;

namespace SocietyVisitorManagement.Services;

// PERSON 3 — Define the visitor-management contract.
// Agree these signatures with Person 4 before implementation begins.
public interface IVisitorService
{
    // TODO: Add operations to register a visitor, retrieve records,
    bool VisitorRegistration(Visitor visitor, out int id);
    // retrieve visitors currently inside, and mark a visitor as exited.
    List<Visitor> GetActiveVisitors();
    List<Visitor> GetAllVisitors();

    bool MarkVisitorExited(int id, out DateTime? exitTime);
    // Decide how records are identified (array index or a generated ID).
}


