using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;

namespace DataAccessObjects
{
    public class BookingDAO
    {
        private static readonly List<Booking> bookings = new()
        {
            new Booking { BookingID = 1, RoomID = 1, CustomerID = 1, StartDate = new DateTime(2025,9,1), EndDate = new DateTime(2025,9,3), TotalAmount = 100m },
            new Booking { BookingID = 2, RoomID = 2, CustomerID = 2, StartDate = new DateTime(2025,9,5), EndDate = new DateTime(2025,9,7), TotalAmount = 160m },
            new Booking { BookingID = 3, RoomID = 1, CustomerID = 2, StartDate = new DateTime(2025,10,1), EndDate = new DateTime(2025,10,5), TotalAmount = 200m }
        };

        private static BookingDAO? instance;
        private static readonly object lockObj = new();

        public static BookingDAO Instance
        {
            get
            {
                lock (lockObj)
                {
                    instance ??= new BookingDAO();
                    return instance;
                }
            }
        }

        public List<Booking> GetBookings() => bookings;

        public List<Booking> GetBookingsBetween(DateTime start, DateTime end)
        {
            return bookings.Where(b =>
                b.StartDate < end && b.EndDate > start // overlap
            ).ToList();
        }

        public void Add(Booking b)
        {
            if (bookings.Any(x => x.BookingID == b.BookingID))
                throw new Exception("Booking exists");
            bookings.Add(b);
        }
    }
}
