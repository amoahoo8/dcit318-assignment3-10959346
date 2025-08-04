using System;
using Assignment3.Question1;
using Assignment3.Question2;
using Assignment3.Question3;
using Assignment3.Question4;
using Assignment3.Question5;


class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========== DCIT 318 Assignment Console App ==========\n");
            Console.WriteLine("1. Finance Management System");
            Console.WriteLine("2. Healthcare System");
            Console.WriteLine("3. Warehouse Inventory Management");
            Console.WriteLine("4. School Grading System");
            Console.WriteLine("5. Inventory File Storage");
            Console.WriteLine("6. Exit");
            Console.Write("\nSelect an option (1-6): ");

            string input = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (input)
                {
                    case "1":
                        var financeApp = new FinanceApp();
                        financeApp.Run();

                        break;

                    case "2":
                        var healthApp = new HealthSystemApp();
                        healthApp.SeedData();
                        healthApp.BuildPrescriptionMap();
                        healthApp.PrintAllPatients();

                        Console.Write("\nEnter a Patient ID to see prescriptions: ");
                        if (int.TryParse(Console.ReadLine(), out int pid))
                        {
                            healthApp.PrintPrescriptionsForPatient(pid);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Patient ID.");
                        }

                        break;

                    case "3":
                        var inventoryApp = new InventoryApp();
                        inventoryApp.Run();
                        break;

                    
                    case "4":
                        try
                        {
                            var gradingApp = new StudentResultProcessor();
                            var students = gradingApp.ReadStudentsFromFile("input.txt");
                            gradingApp.WriteReportToFile(students, "output.txt");
                            Console.WriteLine("Report generated successfully in output.txt");
                        }
                        catch (FileNotFoundException)
                        {
                            Console.WriteLine("Input file not found. Please ensure 'input.txt' exists.");
                        }
                        catch (InvalidScoreFormatException ex)
                        {
                            Console.WriteLine("" + ex.Message);
                        }
                        catch (StudentMissingFieldException ex)
                        {
                            Console.WriteLine("" + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Unexpected error: " + ex.Message);
                        }
                        break;

                    case "5":
                        var fileInventoryApp = new InventoryFileApp();
                        fileInventoryApp.Run();
                        break;

                    case "6":
                        Console.WriteLine("Exiting...");
                        return;

                    default:
                        Console.WriteLine("Invalid option. Please choose from 1 to 6.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unhandled Error: " + ex.Message);
            }

            Console.WriteLine("\nPress Enter to return to main menu...");
            Console.ReadLine();
        }
    }
}
