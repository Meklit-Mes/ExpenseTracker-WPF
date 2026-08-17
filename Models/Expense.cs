using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Models
{
    
        public class Expense
        {
            public int Id { get; set; }
            public double Amount { get; set; }
            public string Category { get; set; }
            public System.DateTime Date { get; set; }
            public string Notes { get; set; }
        }
 }

