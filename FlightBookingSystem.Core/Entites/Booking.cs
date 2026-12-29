using FlightBookingSystem.Core.Enums;

namespace FlightBookingSystem.Core.Entities;

public class Booking : BaseEntity
{
    public string BookingReference { get; set; } = string.Empty;// Example : "BR123456", "BR789012"
    public int UserId { get; set; }// Example This is the ID of the user who made the booking
    public User User { get; set; } = null!;// Example This is the user who made the booking
    public int FlightId { get; set; }// Example This is the ID of the flight that was booked
    public Flight Flight { get; set; } = null!;// Example This is the flight that was booked
    public int NumberOfPassengers { get; set; }// Example : 1, 2, 3
    public decimal TotalPrice { get; set; }// Example : $500.00, $750.00
    public BookingStatus Status { get; set; }// Example : BookingStatus.Confirmed, BookingStatus.Cancelled
    public DateTime BookingDate { get; set; }// Example : "2023-07-01 12:00:00"
}