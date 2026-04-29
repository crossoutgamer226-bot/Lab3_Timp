using System.Windows;
using AuthLib.Models;

namespace Lab3_timp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var login = new LoginWindow();
            if (login.ShowDialog() == true)
            {
                var main = new MainWindow(login.AuthorizedUser!);
                main.Show();
            }
            else
            {
                Shutdown();
            }
        }
    }
}
