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

        Console.WriteLine(
            "| Name          | Unit | Visitors | Entry Time | Exit Time |");

        foreach (var visitor in visitors)
        {
            Console.WriteLine(
                $"| {visitor.GetFullName(),-13} | " +
                $"{visitor.UnitNumber,-4} | " +
                $"{visitor.NumberOfVisitors,-8} | " +
                $"{visitor.EntryTime,-10} | " +
                $"{(visitor.ExitTime?.ToString() ?? "Inside"),-10} |");
        }
    }

    // Display visitor summary
    public void ShowVisitorSummary()
    {
        List<Visitor> visitors = _visitorService.GetAllVisitors();

        // Groups currently inside
        int groupsInside = visitors.Count(
            v => v.ExitTime == null);

        // Total people currently inside
        int peopleInside = visitors
            .Where(v => v.ExitTime == null)
            .Sum(v => v.NumberOfVisitors);

        Console.WriteLine("==================================================");
        Console.WriteLine("             VISITOR SUMMARY");
        Console.WriteLine("==================================================");

        Console.WriteLine($"Total visitor groups: {visitors.Count}");
        Console.WriteLine($"Groups currently inside: {groupsInside}");
        Console.WriteLine($"People currently inside: {peopleInside}");
    }
}

