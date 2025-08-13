using System;

namespace RoomApp.Models
{
    public class BookingEntity
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int RoomId { get; set; }
        public DateTime BookingDate { get; set; }

        // Navigation property (opsional)
        public RoomEntity Room { get; set; }
    }
}
