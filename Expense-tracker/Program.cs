namespace ExpenseTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            ExpenseEntry expenseEntry = new ExpenseEntry();
            Retriever retriever = new Retriever();

            expenseEntry.Database();
            retriever.RetrieveData();
        }
    }
}