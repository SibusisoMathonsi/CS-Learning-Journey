namespace ExpenseTracker
{
    class Retriever
    {
        private readonly string _dbFile;
        public Retriever(string dbFile = "dbFile.txt")
        {
            this._dbFile = dbFile;
        }
        
        public void RetrieveData()
        {
            if (!File.Exists(_dbFile))
            {
                System.Console.WriteLine("No expenses found yet.");
                return;
            }

            string[] lines = File.ReadAllLines(_dbFile);
            decimal total = 0m;
            var idIncrement = 0;

            System.Console.WriteLine("--- SAVED EXPENSES ---");
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if(parts.Length == 3 && decimal.TryParse(parts[2].Trim(), out decimal cost))
                {
                    string id = parts[0].Trim();
                    string desc = parts[1].Trim();
                    total += cost;

                    System.Console.WriteLine($"#{id}: {desc} - {cost:F2}");
                }
            }
            System.Console.WriteLine("-------------------------");
            System.Console.WriteLine($"Total Spent: R {total:F2}\n");
        }
        public int GetNextId()
        {
            if (!File.Exists(_dbFile))
            {
                return 1;
            }

            int maxId = 0;
            string[] lines = File.ReadAllLines(_dbFile);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if(parts.Length >= 1 && int.TryParse(parts[0].Trim(), out int id))
                {
                    if(id > maxId)
                    {
                        maxId = id;
                    }
                }
            }
            return maxId + 1;
        }
    }
}