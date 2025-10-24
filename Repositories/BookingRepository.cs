using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;
using DataAccessObjects;

namespace Repositories
{
    public class BookingRepository : IBookingRepository
    {
        public List<Booking> GetBookings() => BookingDAO.Instance.GetBookings();
        public List<Booking> GetBookingsBetween(DateTime start, DateTime end) => BookingDAO.Instance.GetBookingsBetween(start, end);
        public void Add(Booking b) => BookingDAO.Instance.Add(b);
    }
}
