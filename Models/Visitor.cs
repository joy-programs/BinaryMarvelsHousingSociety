//namespace SocietyVisitorManagement.Models;

// PERSON 2 — Visitor data model.
// One object represents the representative of a visiting group.
//public class Visitor
//{
    // TODO: Add properties agreed by the team:
    // FirstName, LastName, Age, NumberOfVisitors, Purpose, UnitNumber,
    // EntryTime and nullable ExitTime.
    // Consider whether a separate Status property is necessary.
//}


namespace SocietyVisitorManagement.Models;



// Represents one visiting group.
public class Visitor
{
   
    
    // Visitor information

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public int Age { get; private set; }

    public int NumberOfVisitors { get; private set; }

    public string Purpose { get; private set; }

    public int UnitNumber { get; private set; }


    
    // Entry and exit information

    public DateTime EntryTime { get; private set; }

    public DateTime? ExitTime { get; private set; }


    
    // Constructor

    public Visitor(
        string firstName,
        string lastName,
        int age,
        int numberOfVisitors,
        string purpose,
        int unitNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty.");

        if (age <= 0 || age > 120)
            throw new ArgumentException("Invalid age.");

        if (numberOfVisitors <= 0)
            throw new ArgumentException("Visitor count must be positive.");

        if (string.IsNullOrWhiteSpace(purpose))
            throw new ArgumentException("Purpose cannot be empty.");

        if (unitNumber <= 0)
            throw new ArgumentException("Invalid unit number.");

        FirstName = firstName.Trim();

        LastName = lastName.Trim();

        Age = age;

        NumberOfVisitors = numberOfVisitors;

        Purpose = purpose.Trim();

        UnitNumber = unitNumber;

        EntryTime = DateTime.Now;

        ExitTime = null;
    }


    
    // Returns visitor's full name

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }


    
    // Records visitor exit

    public void RecordExit()
    {
        if (ExitTime.HasValue)
        {
            throw new InvalidOperationException(
                "Visitor has already exited.");
        }

        ExitTime = DateTime.Now;
    }

    // Calculates visit duration

    public TimeSpan GetVisitDuration()
    {
        DateTime endTime = ExitTime ?? DateTime.Now;

        return endTime - EntryTime;
    }
}
