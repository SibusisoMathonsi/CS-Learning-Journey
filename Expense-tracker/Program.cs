namespace ExpenseTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> id = new List<int>();
            Dictionary<string, decimal> description = new Dictionary<string, decimal>();

            ExpenseEntry expenseEntry = new ExpenseEntry();

            expenseEntry.Database();
        }
    }
}