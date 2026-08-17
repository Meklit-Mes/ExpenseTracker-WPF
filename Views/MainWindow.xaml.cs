using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows;
using ExpenseTracker.Models;

namespace ExpenseTracker
{
    public partial class MainWindow : Window
    {
        private readonly string connectionString = "Data Source=expenses.db;Version=3;";

        public MainWindow()
        {
            InitializeComponent();
            LoadExpenses();
        }

        private void LoadExpenses()
        {
            var expenses = new List<Expense>();

            using var conn = new SQLiteConnection(connectionString);
            conn.Open();
            string sql = "SELECT * FROM Expenses";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                expenses.Add(new Expense
                {
                    Id = reader.GetInt32(0),
                    Amount = reader.GetDouble(1),
                    Category = reader.GetString(2),
                    Date = System.DateTime.Parse(reader.GetString(3)),
                    Notes = reader.GetString(4)
                });
            }

            ExpenseGrid.ItemsSource = expenses;
        }

        private void AddExpense_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new Views.AddExpenseWindow();
            addWindow.ShowDialog();
            LoadExpenses(); // refresh grid after adding
        }
    }
}
