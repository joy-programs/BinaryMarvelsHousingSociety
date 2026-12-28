namespace SocietyVisitorManagement.Utilities;

// PERSON 8 — Reusable console input and ordinary input validation.
// Expected mistakes (blank text, non-numeric age, non-positive count) should
// normally be handled with validation/TryParse, not exceptions.
public class InputHelper
{
    // TODO: Add reusable methods for required text and positive integers.
    // TODO: Decide how cancellation/back-to-menu should work, if supported.

    public static string ReadName(string prompt)
    {
        // Validation logic

        Console.WriteLine(prompt);

        string? name = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(name) ||
               !name.All(char.IsLetter))
        {
            Console.WriteLine("Please enter a valid name.");
            Console.WriteLine(prompt);

            name = Console.ReadLine();
        }

        return name;

    }




    public static int ReadAge()
    {
        // Input and validation logic
       Console.WriteLine("Please enter your age:");

        string? input = Console.ReadLine();

        int age;

        while (!int.TryParse(input, out age) ||age <= 0||age>=100)
        {
            Console.WriteLine("Please enter a valid positive integer for age.");
            Console.WriteLine("Please enter your age:");
            input = Console.ReadLine();
        }
        return age;
    }




    public static int ReadGroupSize()
    {
        // Input and validation logic
        Console.WriteLine("Please enter the number of people in your group:");

        string? input = Console.ReadLine();

        int groupSize;

        while (!int.TryParse(input, out groupSize) || groupSize <= 0)
        {

            Console.WriteLine("Please enter a valid positive integer for group size.");

            Console.WriteLine("Please enter the number of people in your group:");

            input = Console.ReadLine();

        }
        return groupSize;

    }


    public static string ReadPurposeOfVisit()
    {
        Console.WriteLine("Enter Purpose of Visit:")

        string? purpose = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(purpose) || purpose.Any(char.IsDigit))
        {
            Console.WriteLine("Purpose of visit cannot be empty and cannot contain digits.");

            Console.WriteLine("Enter Purpose of Visit:");

            purpose = Console.ReadLine();
        }

        return purpose.Trim();// Trim whitespace from the input
    }



    //here we are voilating dry concept but we are doing it for the sake of simplicity and clarity in this example. In a real-world application, you might want to refactor this to avoid code duplication.


    public static int ReadUnitNumber()
    {
        // Input and validation logic


        Console.WriteLine("Please enter the unit number you are visiting:");
        string? input = Console.ReadLine();

        int unitNumber;

        while (!int.TryParse(input, out unitNumber) || unitNumber <= 0)
        {
            Console.WriteLine("Please enter a valid positive integer for the unit number.");
            Console.WriteLine("Please enter the unit number you are visiting:");
            input = Console.ReadLine();
        }

        return unitNumber;
    }


   

    public static int ReadMenuChoice()
    {
        Console.WriteLine("Enter your choice (1-4):");
        string? input = Console.ReadLine();

        int choice;

        while (!int.TryParse(input, out choice) || choice < 1 || choice > 4)
        {
            Console.WriteLine("Invalid choice. Please enter a number between 1 and 4.");
            input = Console.ReadLine();
        }

        return choice;
    }


    public static string ReadVisitorId()
    {
        Console.WriteLine("Enter Visitor ID:");

        string? visitorId = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(visitorId) ||
               !visitorId.All(char.IsLetterOrDigit))
        {
            Console.WriteLine("Please enter a valid Visitor ID.");
            Console.WriteLine("Enter Visitor ID:");

            visitorId = Console.ReadLine();
        }

        return visitorId;
    }






}
