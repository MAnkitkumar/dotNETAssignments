using System;
using PettyCashSystem;
class Program
    {
        static void Main(string[] args)
        {
            // Lists to store data in memory
            List<IncomeTransaction> incomeList = new List<IncomeTransaction>();
            List<ExpenseTransaction> expenseList = new List<ExpenseTransaction>();
            
            int transactionIdCounter = 1; // Auto-increment ID ke liye

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== DIGITAL PETTY CASH SYSTEM ===");
                Console.WriteLine("1. Add Income (Replenish Fund)");
                Console.WriteLine("2. Add Expense (Spend Money)");
                Console.WriteLine("3. View Balance & History");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option: ");
                
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": // Add Income
                        Console.WriteLine("\n--- Add Income ---");
                        
                        Console.Write("Enter Amount: ");
                        decimal incAmount = decimal.Parse(Console.ReadLine());
                        
                        Console.Write("Enter Source (e.g. Main Cash): ");
                        string source = Console.ReadLine();
                        
                        Console.Write("Enter Description: ");
                        string incDesc = Console.ReadLine();
                        incomeList.Add(new IncomeTransaction
                        {
                            Id = transactionIdCounter++,
                            Date = DateTime.Now,
                            Amount = incAmount,
                            Source = source,
                            Description = incDesc
                        });

                        Console.WriteLine("Income added successfully! Press Enter...");
                        Console.ReadLine();
                        break;

                    case "2": // Add Expense
                        Console.WriteLine("\n--- Add Expense ---");
                        
                        Console.Write("Enter Amount: ");
                        decimal expAmount = decimal.Parse(Console.ReadLine());
                        
                        Console.Write("Enter Category (e.g. Food, Travel): ");
                        string category = Console.ReadLine();
                        
                        Console.Write("Enter Description: ");
                        string expDesc = Console.ReadLine();
                        expenseList.Add(new ExpenseTransaction
                        {
                            Id = transactionIdCounter++,
                            Date = DateTime.Now,
                            Amount = expAmount,
                            Category = category,
                            Description = expDesc
                        });

                        Console.WriteLine("Expense recorded successfully! Press Enter...");
                        Console.ReadLine();
                        break;

                    case "3": // View Report
                        Console.Clear();

                        decimal totalIncome = incomeList.Sum(t => t.Amount);
                        decimal totalExpense = expenseList.Sum(t => t.Amount);
                        decimal netBalance = totalIncome - totalExpense;

                        Console.WriteLine("=== FINANCIAL REPORT ===");
                        Console.WriteLine($"Total Income:  ${totalIncome}");
                        Console.WriteLine($"Total Expense: ${totalExpense}");
                        Console.WriteLine("-----------------------------");
                        Console.WriteLine($"Net Balance:   ${netBalance}");
                        Console.WriteLine("-----------------------------\n");

                        Console.WriteLine("--- Transaction History ---");

                        [cite_start]// Combining both lists to show history [cite: 41]
                        List<Transaction> allTransactions = new List<Transaction>();
                        allTransactions.AddRange(incomeList);
                        allTransactions.AddRange(expenseList);

                        // Sorting by ID to keep order
                        foreach (var trans in allTransactions.OrderBy(t => t.Id))
                        {
                            Console.WriteLine(trans.GetSummary());
                        }

                        Console.WriteLine("\nPress Enter to return to menu...");
                        Console.ReadLine();
                        break;

                        case "4": // Exit
                        return;

                    default:
                        Console.WriteLine("Invalid option. Press Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
