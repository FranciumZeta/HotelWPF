using HotelWPF.Data;
using HotelWPF.Services;
using HotelWPF.Views;
using System.Windows;

namespace HotelWPF
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Пока показывается окно входа, приложение не должно закрываться само
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            using (var db = new HotelDbContext())
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            }
            await AuthService.SeedAsync();

            ShowLogin();
        }

        /// <summary>Показывает окно входа; после успешного входа открывает главное окно.</summary>
        public static void ShowLogin()
        {
            AuthService.Logout();

            var login = new LoginWindow();
            if (login.ShowDialog() == true && login.LoggedInUser != null)
            {
                var main = new MainWindow(login.LoggedInUser);
                Current.MainWindow = main;
                Current.ShutdownMode = ShutdownMode.OnMainWindowClose;
                main.Show();
            }
            else
            {
                Current.Shutdown();
            }
        }
    }
}
