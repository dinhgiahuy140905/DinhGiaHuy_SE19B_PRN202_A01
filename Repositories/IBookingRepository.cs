using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;

namespace Repositories
{
    public interface IBookingRepository
    {
        List<Booking> GetBookings();
        List<Booking> GetBookingsBetween(DateTime start, DateTime end);
        void Add(Booking b);
    }
}

