using SocietyVisitorManagement.Models;
using SocietyVisitorManagement.Services;
using SocietyVisitorManagement.Utilities;

namespace SocietyVisitorManagement.Workflows;

// PERSON 5 — Registration workflow.
// Collect the required fields, create one Visitor object for the whole group,
// then ask IVisitorService to store it. Do not store a second copy of the array here.
public class VisitorRegistration
{
    private IVisitorService service;
    private InputHelper input;

    public VisitorRegistration(IVisitorService s, InputHelper i)
        {
            service = s;
            input = i;
        }

        public void Register()
        {
            Console.WriteLine("\n--- Visitor Registration ---");

            string fname = input.ReadRequiredText("Enter first name: ");
            string lname = input.ReadRequiredText("Enter last name: ");
            int age = input.ReadInt("Enter age: ", 1, 120);
            int count = input.ReadInt("Enter group size: ", 1, int.MaxValue);
        string purpose = input.ReadRequiredText("Enter purpose: ");
        int unit = input.ReadInt("Enter unit number: ", 1, int.MaxValue);

            Visitor v = new Visitor(fname, lname, age, count, purpose, unit);
            string id;
            //if (service.TryRegisterVisitor(v, out id))
            //{
            //    Console.WriteLine("\nVisitor registered successfully!");
            //    Console.WriteLine("Visitor ID: " + id);
            //    Console.WriteLine("Name: " + fname + " " + lname);
            //    Console.WriteLine("Group size: " + count);
            //    Console.WriteLine("Entry time: " + v.EntryTime);
            //}
            //else
            //{
            //    Console.WriteLine("\nRegistration failed. No space available.");
            //}
        }
 }

    // TODO: Implement the registration interaction.
    // Coordinate with Person 8 on how input is read and validated.

