using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RoomApp.Data;
using RoomApp.Models;
using System.Linq;

namespace RoomApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BookingController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Ambil list ruangan yang masih available
        private List<SelectListItem> GetAvailableRooms()
        {
            return _db.Rooms
                .Where(r => r.Availability == 1)
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.RoomName
                })
                .ToList();
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new BookingViewModel
            {
                RoomList = GetAvailableRooms()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BookingViewModel booking)
        {

            var newBooking = new BookingEntity
            {
                EmployeeId = booking.EmployeeId,
                EmployeeName = booking.EmployeeName,
                RoomId = booking.RoomId,
                BookingDate = booking.BookingDate
            };

            _db.Bookings.Add(newBooking);

            var room = _db.Rooms.Find(booking.RoomId);
            if (room != null)
            {
                room.Availability = 0;
            }

            _db.SaveChanges();

            return RedirectToAction("Index", "Room");
        }

        [HttpGet]
        public IActionResult Details(int roomId)
        {
            var room = _db.Rooms.FirstOrDefault(r => r.Id == roomId);
            if (room == null)
            {
                return NotFound();
            }

            var bookings = _db.Bookings
                .Where(b => b.RoomId == roomId)
                .Select(b => new BookingInfo
                {
                    EmployeeId = b.EmployeeId,
                    EmployeeName = b.EmployeeName,
                    BookingDate = b.BookingDate
                })
                .ToList();

            var viewModel = new BookingDetailsViewModel
            {
                RoomId = room.Id,
                RoomName = room.RoomName,
                Availability = room.Availability, // ini dipakai untuk cek tombol booking
                Bookings = bookings
            };

            return View(viewModel);
        }


    }
}
