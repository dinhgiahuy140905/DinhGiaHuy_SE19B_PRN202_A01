using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace BusinessObjects
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int RoomID { get; set; }
        public int CustomerID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalAmount { get; set; } // có thể tính = (EndDate-StartDate).Days * RoomPricePerDate
    }
}

