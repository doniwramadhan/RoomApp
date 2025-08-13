namespace RoomApp.Models
{
    public class BookingDetailsViewModel
    {
        public int RoomId { get; set; } // ID ruangan, untuk booking
        public string RoomName { get; set; }
        public int Availability { get; set; } // 1 = available, 0 = booked

        public List<BookingInfo> Bookings { get; set; } = new List<BookingInfo>();
    }

    public class BookingInfo
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
