using System;
using System.Collections.Generic;
using System.Linq;

namespace PettyCashSystem
{
    // Interface
    public interface IReportable
    {
        string GetSummary();
    }

    // Abstract Base Class
    public abstract class Transaction : IReportable
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }

        public abstract string GetSummary();
    }

    // Derived Class: Income
    public class IncomeTransaction : Transaction
    {
        public string? Source { get; set; }

        public override string GetSummary()
        {
            return $"[INCOME] {Date.ToShortDateString()} | {Description} | +${Amount} | Source: {Source}";
        }
    }

    // Derived Class: Expense
    public class ExpenseTransaction : Transaction
    {
        public string? Category { get; set; }

        public override string GetSummary()
        {
            return $"[EXPENSE] {Date.ToShortDateString()} | {Description} | -${Amount} | Category: {Category}";
        }
    }


    public class Ledger<T> where T : Transaction
    {
        private List<T> _transactions = new List<T>(); // 

        // Add Entry 
        public void AddEntry(T entry)
        {
            _transactions.Add(entry);
        }

        // Get Transactions By Date 
        public List<T> GetTransactionsByDate(DateTime date)
        {
            return _transactions.Where(t => t.Date.Date == date.Date).ToList();
        }


        public decimal CalculateTotal()
        {
            return _transactions.Sum(t => t.Amount);
        }
        
        
        public List<T> GetAllRecords()
        {
            return _transactions;
        }
    }

}