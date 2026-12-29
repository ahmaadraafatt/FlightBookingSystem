using FlightBookingSystem.Core.Enums;

namespace FlightBookingSystem.Core.Entities;

public class Flight : BaseEntity
{
    public string FlightNumber { get; set; } = string.Empty; // Example : "EG123", "AA456"
    public string AirlineName { get; set; } = string.Empty; // Example : "Egypt Airlines", "American Airlines"
    public string Origin { get; set; } = string.Empty; // Example : "Cairo", "New York"
    public string Destination { get; set; } = string.Empty; // Example : "London", "Tokyo"
    public DateTime DepartureTime { get; set; } // Example : "2023-07-15 10:30:00"
    public DateTime ArrivalTime { get; set; }// Example : "2023-07-15 14:30:00"
    public int TotalSeats { get; set; } // Example : 150
    public int AvailableSeats { get; set; } // Example : 50
    public decimal Price { get; set; }// Example : $500.00, $750.00
    public FlightStatus Status { get; set; } // Example : FlightStatus.OnTime, FlightStatus.Delayed, FlightStatus.Cancelled
}