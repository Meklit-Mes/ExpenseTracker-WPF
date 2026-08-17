using System.Configuration;
using System.Data;
using System.Windows;
using ExpenseTracker.Data;

namespace ExpenseTracker
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var db = new Database();
            db.Initialize(); // Creates the database file and table if not already present
        }

    }

}
