using System.Configuration;
using System.Data;
using System.Windows;

namespace Подготовка_к_экзамену
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            LoginWindow1 login = new LoginWindow1();
            login.Show();
        }
    }

}
