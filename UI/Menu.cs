namespace SocietyVisitorManagement.UI;

// PERSON 10 — Menu presentation and choice reading.
// Keep this class focused on showing options and obtaining a menu choice.
// Program.cs (Person 1) remains responsible for coordinating the workflows.
public class Menu
{
    // TODO: Display:
    // 1. Register visitor/group
    // 2. View visitor records and current-inside summary
    // 3. Mark visitor/group as exited
    // 4. Exit application
    // TODO: Return a validated menu choice to Program.cs.
    public int DisplayMenu(){

        Console.WriteLine("Welcome to BinaryMarvels Housing Society");
        Console.WriteLine(" ");
        Console.WriteLine("1. Register visitor/group");
        Console.WriteLine("2. View visitor records and current-inside summary");
        Console.WriteLine("3. Mark visitor/group as exited");
        Console.WriteLine("4. Exit application");
        int choice=0;
        AskChoice:
        Console.Write("Enter your choice: ");
        if(int.TryParse(Console.ReadLine(),out choice) && choice >= 1 && choice <= 4){
            return choice;
        }
        else{
            Console.WriteLine("Invalid choice!Please try again");
            goto AskChoice;}
        

    }

}
