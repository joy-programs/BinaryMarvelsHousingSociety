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

    // Assumptions taken => List<Visitor> visitors_list; is a list having the objects of Visitor class
    private List<Visitor> visitor_list = new List<Visitor>();

    public void ShowVisitorsInside()
    {
        Console.WriteLine("==========================================================");
        Console.WriteLine("Visitors that are currently inside :");
        var InVisitors = visitor_list
            .Where(x => x.OutTime == null)
            .ToList();
        if (InVisitors.Count()== 0)
        {
            Console.WriteLine("No visitors currently inside.");
            return;
        }
        Console.WriteLine("+------+----------------+---------------------+");
        Console.WriteLine("| ID   | Name           | Entry Time          |");
        Console.WriteLine("+------+----------------+---------------------+");

        foreach (var visitor in InVisitors)
        {
            Console.WriteLine($"| {visitor.Id, -4} | {visitor.FirstName, -14} | {visitor.InTime, -19} |");
        }
        Console.WriteLine("+------+----------------+---------------------+");
    }

    public void UpdateExitRecord()
    {
    take_v_num:
        Console.Write("Enter the visitor id number : ");
        if (!int.TryParse(Console.ReadLine(), out int index))
        {
            Console.WriteLine("Invalid Input!");
            goto take_v_num;
        }
        var visitor = visitor_list.FirstOrDefault(x => x.Id == index);
        if(visitor == null)
        {
            Console.WriteLine("No record found!");
            return;
        }
        if (visitor.OutTime != null || !visitor.Status)
        {
            Console.WriteLine("Visitor has already exited.");
            return;
        }

        Console.WriteLine($"Visitor: {visitor.FirstName} {visitor.LastName}");
        Console.WriteLine($"Current Status: {(visitor.Status ? "IN" : "OUT")}");

    enter_response:
        Console.WriteLine("Has the visitor left ? (y/n) : ");
        string? input = Console.ReadLine().ToLower();

        if (input == "y")
        {
           
            visitor.Status = false;
            visitor.OutTime = DateTime.Now;
            Console.WriteLine("Visitor exit recorded succsessfully!");
        }
        else if (input == "n")
        {
            Console.WriteLine("Visitor is still inside.");
        }
        else
        {
            Console.WriteLine("Enter a valid response!");
            goto enter_response;
        }
    }
};

