namespace SocietyVisitorManagement.Exceptions;

// PERSON 9 — Implementation of the exception-handling contract.
public class ExceptionHandler : IExceptionHandler
{
    public void Handle(Exception exception)
    {
        Console.WriteLine("Error occurred!");
        Console.WriteLine($"Reason: {exception.Message}");
    }
}
