using HotelWPF.Views;

using System.Windows;
using System.Windows.Media;

namespace HotelWPF;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowReception();
    }

    private void BtnReception_Click(object sender, RoutedEventArgs e) => ShowReception();
    private void BtnManager_Click(object sender, RoutedEventArgs e) => ShowManager();

    private void ShowReception()
    {
        MainContent.Content = new ReceptionView();
        SetActiveButton(isReception: true);
    }

    private void ShowManager()
    {
        MainContent.Content = new ManagerView();
        SetActiveButton(isReception: false);
    }

    private void SetActiveButton(bool isReception)
    {
        var activeBg = new SolidColorBrush(Color.FromRgb(59, 130, 246));
        var inactiveBg = new SolidColorBrush(Color.FromRgb(51, 65, 85));

        btnReception.Background = isReception ? activeBg : inactiveBg;
        btnReception.Foreground = Brushes.White;

        btnManager.Background = !isReception ? activeBg : inactiveBg;
        btnManager.Foreground = Brushes.White;
    }
}