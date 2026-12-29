using FlightBookingSystem.Core.Enums;

namespace FlightBookingSystem.Core.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;// Example : "john.doe@example.com"
    public string PasswordHash { get; set; } = string.Empty;// Example : "$2b$12$..."
    public UserRole Role { get; set; }// Example : UserRole.User, UserRole.Admin
}