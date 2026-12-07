using HotelWPF.Services;
using HotelWPF.Models;
using HotelWPF.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelWPF.Views;

public class GuestEntry
{
    public string FullName { get; set; } = string.Empty;
}

public partial class ReceptionView : UserControl
{
    private readonly HotelService _service = new();
    private readonly ObservableCollection<GuestEntry> _guests = new();
    private bool _datesInitialized;
    private bool _isUpdatingDates;

    public ReceptionView()
    {
        InitializeComponent();
        lbGuests.ItemsSource = _guests;
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (!_datesInitialized)
        {
            _isUpdatingDates = true;
            dpCheckIn.SelectedDate = DateTime.Today;
            dpCheckOut.SelectedDate = DateTime.Today.AddDays(1);
            _isUpdatingDates = false;
            _datesInitialized = true;
        }

        await LoadDataAsync();
        UpdateBookingSummary();
    }

    private async Task LoadDataAsync()
    {
        if (!dpCheckIn.SelectedDate.HasValue || !dpCheckOut.SelectedDate.HasValue)
            return;

        var rooms = await _service.GetRoomsAvailabilityAsync(
            dpCheckIn.SelectedDate.Value,
            dpCheckOut.SelectedDate.Value);

        if (chkOnlyAvailable.IsChecked == true)
            rooms = rooms.Where(r => !r.IsBooked).ToList();

        dgRooms.ItemsSource = rooms;
        dgBookings.ItemsSource = await _service.GetAllBookingsAsync();
    }

    private async void Dates_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || _isUpdatingDates) return;

        if (dpCheckIn.SelectedDate.HasValue && dpCheckOut.SelectedDate.HasValue)
        {
            if (dpCheckOut.SelectedDate.Value.Date <= dpCheckIn.SelectedDate.Value.Date)
            {
                _isUpdatingDates = true;
                dpCheckOut.SelectedDate = dpCheckIn.SelectedDate.Value.Date.AddDays(1);
                _isUpdatingDates = false;
            }
        }

        await LoadDataAsync();
        UpdateBookingSummary();
    }

    private async void Filter_Changed(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        await LoadDataAsync();
    }

    private void DgRooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateBookingSummary();
    }

    private void UpdateBookingSummary()
    {
        if (dgRooms.SelectedItem is RoomStatusDto room &&
            dpCheckIn.SelectedDate.HasValue &&
            dpCheckOut.SelectedDate.HasValue)
        {
            int nights = Math.Max(1, (dpCheckOut.SelectedDate.Value.Date - dpCheckIn.SelectedDate.Value.Date).Days);
            txtSelectedRoom.Text = $"№{room.RoomNumber} (вместимость: до {room.Capacity} чел.)";
            txtTotalPrice.Text = $"{nights * room.PricePerNight:N2} (ночей: {nights})";
            txtGuestsHeader.Text = $"Гости ({_guests.Count} / {room.Capacity}):";
            txtGuestsHeader.Foreground = _guests.Count > room.Capacity
                ? Brushes.Crimson
                : new SolidColorBrush(Color.FromRgb(85, 85, 85));
        }
        else
        {
            txtSelectedRoom.Text = "Не выбран";
            txtTotalPrice.Text = "0.00";
            txtGuestsHeader.Text = $"Гости ({_guests.Count}):";
            txtGuestsHeader.Foreground = new SolidColorBrush(Color.FromRgb(85, 85, 85));
        }
    }

    private void BtnAddGuest_Click(object sender, RoutedEventArgs e) => AddGuestFromInput();

    private void TxtGuestInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            AddGuestFromInput();
            e.Handled = true;
        }
    }

    private void AddGuestFromInput()
    {
        string name = txtGuestInput.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return;

        if (dgRooms.SelectedItem is RoomStatusDto room && _guests.Count >= room.Capacity)
        {
            MessageBox.Show(
                $"В номере №{room.RoomNumber} максимум {room.Capacity} мест. Больше гостей добавить нельзя.",
                "Ограничение вместимости", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _guests.Add(new GuestEntry { FullName = name });
        txtGuestInput.Clear();
        txtGuestInput.Focus();
        UpdateBookingSummary();
    }

    private void BtnRemoveGuest_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: GuestEntry entry })
        {
            _guests.Remove(entry);
            UpdateBookingSummary();
        }
    }

    private async void BtnBook_Click(object sender, RoutedEventArgs e)
    {
        if (dgRooms.SelectedItem is not RoomStatusDto selectedRoom)
        {
            MessageBox.Show("Выберите номер из списка слева.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!dpCheckIn.SelectedDate.HasValue || !dpCheckOut.SelectedDate.HasValue)
        {
            MessageBox.Show("Выберите даты заезда и выезда.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Если в списке пусто, но пользователь ввел имя в поле ввода — подхватываем его автоматически
        if (_guests.Count == 0 && !string.IsNullOrWhiteSpace(txtGuestInput.Text))
            AddGuestFromInput();

        var result = await _service.CreateBookingAsync(
            selectedRoom.RoomId,
            _guests.Select(g => g.FullName),
            dpCheckIn.SelectedDate.Value,
            dpCheckOut.SelectedDate.Value);

        if (result.Success)
        {
            MessageBox.Show(result.Message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            _guests.Clear();
            txtGuestInput.Clear();
            await LoadDataAsync();
            UpdateBookingSummary();
        }
        else
        {
            MessageBox.Show(result.Message, "Ошибка бронирования", MessageBoxButton.OK, MessageBoxImage.Error);
            await LoadDataAsync();
        }
    }

    private async void BtnCancelBooking_Click(object sender, RoutedEventArgs e)
    {
        if (dgBookings.SelectedItem is not BookingDto booking)
        {
            MessageBox.Show("Выберите бронирование в нижней таблице.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Отменить бронь номера {booking.RoomNumber} (гости: {booking.GuestsSummary})?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (confirm != MessageBoxResult.Yes) return;

        var result = await _service.CancelBookingAsync(booking.Id);
        if (result.Success)
            await LoadDataAsync();
        else
            MessageBox.Show(result.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}