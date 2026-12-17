namespace HotelWPF.Models;

public enum UserRole
{
    Administrator = 1, // ресепшен: бронирование, отмена броней
    Manager = 2        // управляющий: номера, журнал бронирований
}

public static class UserRoleExtensions
{
    public static string ToDisplayName(this UserRole role) => role switch
    {
        UserRole.Administrator => "Администратор",
        UserRole.Manager => "Управляющий",
        _ => role.ToString()
    };

    public static bool CanUseReception(this UserRole role) => role == UserRole.Administrator;
    public static bool CanUseManagement(this UserRole role) => role == UserRole.Manager;
}
