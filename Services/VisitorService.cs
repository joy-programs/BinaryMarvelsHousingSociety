using SocietyVisitorManagement.Models;

namespace SocietyVisitorManagement.Services;

public class VisitorService : IVisitorService
{
    private List<Visitor> visitors = new List<Visitor>();

    public bool VisitorRegistration(Visitor visitor, out int id)
    {
        id = 0;

        if (visitor == null)
        {
            return false;
        }

        visitors.Add(visitor);

        id = visitors.Count + 100;

        return true;
    }

    public List<Visitor> GetAllVisitors()
    {
        return new List<Visitor>(visitors);
    }

    public List<Visitor> GetActiveVisitors()
    {
        List<Visitor> activeVisitors = new List<Visitor>();

        foreach (Visitor v in visitors)
        {
            if (v.ExitTime == null)
            {
                activeVisitors.Add(v);
            }
        }

        return activeVisitors;
    }

    public bool MarkVisitorExited(int id, out DateTime? exitTime)
    {
        exitTime = null;

        int index = id - 101;

        if (index < 0 || index >= visitors.Count)
        {
            return false;
        }

        Visitor v = visitors[index];

        if (v.ExitTime != null)
        {
            return false;
        }

        v.RecordExit();

        exitTime = v.ExitTime;

        return true;
    }
}