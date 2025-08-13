using Microsoft.AspNetCore.Mvc;
using RoomApp.Data;
using System.Linq;

namespace RoomApp.Controllers
{
    public class RoomController : Controller
    {
        private readonly ApplicationDbContext _db;

        public RoomController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var rooms = _db.Rooms.ToList();
            return View(rooms);
        }
    }
}
