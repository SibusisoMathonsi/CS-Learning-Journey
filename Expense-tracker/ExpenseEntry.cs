using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Common;
using System.Text;
using Microsoft.VisualBasic;

namespace ExpenseTracker
{
    class ExpenseEntry
    {
        protected const string dbFile = "dbFile.txt";
        Retriever retriever = new Retriever();

        public void Database()
        {
            var counter = 0;
            int nextId = retriever.GetNextId();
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
                    continue;
                }

            
                string entry = $"{nextId} | {description} | {cost}";
                File.AppendAllText(dbFile, entry + Environment.NewLine);
                System.Console.WriteLine("Saved!\n");
                nextId++;
            }
        }
    }
}