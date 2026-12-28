using SocietyVisitorManagement.Models;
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

    public void ShowVisitorsInside()
    {
        Console.WriteLine("==========================================================");
        Console.WriteLine("Visitors that are currently inside :");
        var InVisitors = _visitorService.GetActiveVisitors();

        if (InVisitors.Count== 0)
        {
            Console.WriteLine("No visitors currently inside.");
            return;
        }
        Console.WriteLine("+------+----------------+---------------------+");
        Console.WriteLine("| ID   | Name           | Entry Time          |");
        Console.WriteLine("+------+----------------+---------------------+");

        foreach (var visitor in InVisitors)
        {
            Console.WriteLine($"| {visitor.VisitorId, -4} | {visitor.FirstName, -14} | {visitor.EntryTime, -19} |");
        }
        Console.WriteLine("+------+----------------+---------------------+");
    }

    public void UpdateExitRecord()
    {
    take_v_num:
        Console.Write("Enter the visitor id : ");
        var inputId = Console.ReadLine();
        if (!Guid.TryParse(inputId, out Guid id))
        {
            Console.WriteLine("Invalid Input!");
            goto take_v_num;
        }
        ShowVisitorsInside();

        var visitor = _visitorService.GetActiveVisitors()
            .FirstOrDefault(v => v.VisitorId == id);

        if(visitor == null)
        {
            Console.WriteLine("No active user record found with this ID!");
            return;
        }
    enter_response:
        Console.WriteLine($" Has visitor: {visitor.FirstName} {visitor.LastName} left (y/n) :");
        
        string? input = Console.ReadLine().Trim().ToLowerInvariant();

        if (input == "y")
        {
            
            bool success = _visitorService.MarkVisitorExited(id, out DateTime? exitTime);

            if (success)
            {
                Console.WriteLine($"Exit recorded successfully at {exitTime}");
            }
            else
            {
                Console.WriteLine("Unable to record visitor exit.");
            }
        }
        else if (input == "n")
        {
            Console.WriteLine("Visitor is still inside.");
        }
        else
        {
            Console.WriteLine("Invalid response!");
            goto enter_response;
        }
    }
};

