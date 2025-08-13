using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace RoomApp.Models
{
    public class BookingViewModel
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int RoomId { get; set; }
        public DateTime BookingDate { get; set; }

        public List<SelectListItem> RoomList { get; set; }
    }
}
