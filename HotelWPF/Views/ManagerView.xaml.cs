using HotelWPF.Models;
using HotelWPF.Services;

using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace HotelWPF.Views;

public partial class ManagerView : UserControl
{
    private readonly HotelService _service = new();
    private bool _dateInitialized;

    public ManagerView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (!_dateInitialized)
        {
            dpStatusDate.SelectedDate = DateTime.Today;
            _dateInitialized = true;
        }

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var date = dpStatusDate.SelectedDate ?? DateTime.Today;
        dgRooms.ItemsSource = await _service.GetRoomsStatusForDateAsync(date);
        dgAllBookings.ItemsSource = await _service.GetAllBookingsAsync();
    }

    private async void BtnAddRoom_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(txtCapacity.Text.Trim(), out int capacity))
        {
            MessageBox.Show("Введите корректное целое число для вместимости.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Поддержка и точки и запятой в цене
        string priceText = txtPrice.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
        {
            MessageBox.Show("Введите корректную цену.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = await _service.AddRoomAsync(txtRoomNumber.Text, capacity, price);
        if (result.Success)
        {
            txtRoomNumber.Clear();
            txtCapacity.Clear();
            txtPrice.Clear();
            await LoadDataAsync();
            MessageBox.Show(result.Message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            MessageBox.Show(result.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnDeleteRoom_Click(object sender, RoutedEventArgs e) //удалить комнату
    {
        if (dgRooms.SelectedItem is not RoomStatusDto room)
        {
            MessageBox.Show("Выберите номер в таблице.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var confirm = MessageBox.Show($"Удалить номер «{room.RoomNumber}»?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (confirm != MessageBoxResult.Yes) return;

        var result = await _service.DeleteRoomAsync(room.RoomId);
        if (result.Success)
            await LoadDataAsync();
        else
            MessageBox.Show(result.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private async void DpStatusDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded) return;
        await LoadDataAsync();
    }

    private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }
}