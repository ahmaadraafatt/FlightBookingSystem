namespace FlightBookingSystem.Core.Entities;

public class Passenger : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;// Example : "John"
    public string LastName { get; set; } = string.Empty;// Example : "Doe"
    public string PassportNumber { get; set; } = string.Empty;// Example : "A12345678"
    public int BookingId { get; set; }// Example This is the ID of the booking associated with the passenger
    public Booking Booking { get; set; } = null!;// Example This is the booking associated with the passenger
}