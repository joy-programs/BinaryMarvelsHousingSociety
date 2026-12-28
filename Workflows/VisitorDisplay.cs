
using SocietyVisitorManagement.Models;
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

    // Display all visitor records
    public void ShowAllVisitors()
    {
        List<Visitor> visitors = _visitorService.GetAllVisitors();

        Console.WriteLine("==================================================");
        Console.WriteLine("             ALL VISITOR RECORDS");
        Console.WriteLine("==================================================");

        if (visitors.Count == 0)
        {
            Console.WriteLine("No visitor records found.");
            return;
        }

        // Calculate dynamic name column width
        int nameWidth = Math.Max(
            13,
            visitors.Max(v => v.GetFullName().Length)
        );

        // Table heading
        Console.WriteLine(
            $"| {"Name",-nameWidth} | Unit | Visitors | Entry Time | Exit Time |");

        // Display visitor records
        foreach (var visitor in visitors)
        {
            Console.WriteLine(
                $"| {visitor.GetFullName(),-nameWidth} | " +
                $"{visitor.UnitNumber,-4} | " +
                $"{visitor.NumberOfVisitors,-8} | " +
                $"{visitor.EntryTime,-10} | " +
                $"{(visitor.ExitTime?.ToString() ?? "Inside"),-10} |");
        }
    }

        Console.WriteLine("==================================================");
        Console.WriteLine("             VISITOR SUMMARY");
        Console.WriteLine("==================================================");

        Console.WriteLine($"Total visitor groups: {visitors.Count}");

        Console.WriteLine($"Groups currently inside: {groupsInside}");

        Console.WriteLine($"People currently inside: {peopleInside}");

        Console.WriteLine("==================================================");
    }
}


