using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Common;
using System.Text;

namespace ExpenseTracker
{
    class ExpenseEntry
    {

        public void Database()
        {
            var dbFile = "dbFile.txt";
            int counter = 0;

            System.Console.WriteLine("EXPENSE ENTRY");
            while (true)
            {
                counter++;
                System.Console.Write($"Enter expense #{counter} description: ");
                string? description = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(description))
                {
                    break;
                }

                System.Console.Write($"Enter price of {description}: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal cost))
                {
                    System.Console.WriteLine("Invalid price. Please try again.");
                    counter--;
                    continue;
                }
                
                string entry = $"{counter} | {description} | {cost}";
                File.AppendAllText(dbFile, entry + Environment.NewLine);
                System.Console.WriteLine("Saved!\n");
            }
        }
        void Icaller() {
            Database();
        }
    }
}