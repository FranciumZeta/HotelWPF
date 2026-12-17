using HotelWPF.Models;
using HotelWPF.Services;
using System.Windows;
using System.Windows.Input;

namespace HotelWPF.Views;

public partial class LoginWindow : Window
{
    private readonly AuthService _auth = new();

    /// <summary>Пользователь, успешно прошедший вход.</summary>
    public User? LoggedInUser { get; private set; }

    public LoginWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => txtLogin.Focus();
    }

    private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) BtnLogin_Click(sender, e);
    }

    private async void BtnLogin_Click(object sender, RoutedEventArgs e)
    {
        btnLogin.IsEnabled = false;
        txtError.Text = string.Empty;

        var user = await _auth.LoginAsync(txtLogin.Text, txtPassword.Password);
        if (user == null)
        {
            txtError.Text = "Неверный логин или пароль.";
            txtPassword.Clear();
            btnLogin.IsEnabled = true;
            return;
        }

        LoggedInUser = user;
        DialogResult = true;
    }
}
