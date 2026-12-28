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



using System;
using System.Threading;

namespace SocietyVisitorManagement.Models;

public class Visitor
{
    // Generates sequential, thread-safe IDs
    private static int _nextVisitorId = 0;

    // Unique visitor identification
    public int VisitorId { get; private set; }

    // Personal information
    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public int Age { get; private set; }

    // Visit information
    public int NumberOfVisitors { get; private set; }

    public string Purpose { get; private set; }

    public int UnitNumber { get; private set; }

    // Entry and exit information
    public DateTime EntryTime { get; private set; }

    public DateTime? ExitTime { get; private set; }

    // Computed properties
    public bool IsInside => ExitTime == null;

    public string FullName => $"{FirstName} {LastName}";

    // Constructor
    public Visitor(
        string firstName,
        string lastName,
        int age,
        int numberOfVisitors,
        string purpose,
        int unitNumber)
    {
        // Validate first name
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException(
                "First name cannot be empty.");

        // Validate last name
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException(
                "Last name cannot be empty.");

        // Validate age
        if (age <= 0 || age > 120)
            throw new ArgumentException(
                "Age must be between 1 and 120.");

        // Validate visitor count
        if (numberOfVisitors <= 0)
            throw new ArgumentException(
                "Number of visitors must be positive.");

        // Validate purpose
        if (string.IsNullOrWhiteSpace(purpose))
            throw new ArgumentException(
                "Purpose cannot be empty.");

        // Validate unit number
        if (unitNumber <= 0)
            throw new ArgumentException(
                "Unit number must be positive.");

        // Generate unique sequential visitor ID
        VisitorId = Interlocked.Increment(
            ref _nextVisitorId);

        // Initialize properties
        FirstName = firstName.Trim();

        LastName = lastName.Trim();

        Age = age;

        NumberOfVisitors = numberOfVisitors;

        Purpose = purpose.Trim();

        UnitNumber = unitNumber;

        EntryTime = DateTime.Now;

        ExitTime = null;
    }

    // Get full name
    public string GetFullName()
    {
        return FullName;
    }

    // Record visitor exit
    public void RecordExit()
    {
        if (!IsInside)
        {
            throw new InvalidOperationException(
                "Visitor has already exited.");
        }

        ExitTime = DateTime.Now;
    }

    // Calculate visit duration
    public TimeSpan GetVisitDuration()
    {
        DateTime endTime = ExitTime ?? DateTime.Now;

        return endTime - EntryTime;
    }
}

