using HotelWPF.Models;
using HotelWPF.Views;
using System.Windows;

namespace HotelWPF;

public partial class MainWindow : Window
{
    private readonly User _user;

    public MainWindow(User user)
    {
        InitializeComponent();
        _user = user;

        txtUser.Text = $"{_user.FullName} ({_user.Role.ToDisplayName()})";

        // Каждая роль видит только свой раздел
        if (_user.Role.CanUseReception())
        {
            txtTitle.Text = "Отель • Ресепшен";
            MainContent.Content = new ReceptionView();
        }
        else if (_user.Role.CanUseManagement())
        {
            txtTitle.Text = "Отель • Управление";
            MainContent.Content = new ManagerView();
        }
        else
        {
            MessageBox.Show("Для вашей роли нет доступных разделов.", "Доступ запрещён",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnLogout_Click(object sender, RoutedEventArgs e)
    {
        // Окно входа открывается до закрытия текущего окна, чтобы приложение не завершилось
        var current = this;
        App.ShowLogin();
        if (!ReferenceEquals(Application.Current.MainWindow, current))
            current.Close();
    }
}
