namespace RoomApp.Models;

public class RoomEntity
{
    public int Id { get; set; }
    public string RoomName { get; set; }
    public string Capacity { get; set; }
    public string Facility { get; set; }
    public int Availability { get; set; }

     public string AvailabilityText => Availability == 1 ? "Available" : "Booked";
}