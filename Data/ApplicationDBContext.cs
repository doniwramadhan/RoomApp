namespace RoomApp.Data;

using Microsoft.EntityFrameworkCore;
using RoomApp.Models;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }

    public DbSet<RoomEntity> Rooms { get; set; }
    public DbSet<BookingEntity> Bookings { get; set; }
}