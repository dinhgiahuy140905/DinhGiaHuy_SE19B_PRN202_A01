using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;
using Repositories;

namespace Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repo;
        public BookingService() => _repo = new BookingRepository();

        public List<Booking> GetBookings() => _repo.GetBookings();
        public List<Booking> GetBookingsBetween(DateTime start, DateTime end) => _repo.GetBookingsBetween(start, end);
        public void Add(Booking b) => _repo.Add(b);
    }
}

