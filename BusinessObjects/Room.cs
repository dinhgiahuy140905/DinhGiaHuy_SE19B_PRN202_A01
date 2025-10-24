using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects
{
    public class Room
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomDescription { get; set; } = string.Empty;
        public int RoomMaxCapacity { get; set; }
        public int RoomStatus { get; set; } = 1; // 1 active, 2 deleted
        public decimal RoomPricePerDate { get; set; }
        public int RoomTypeID { get; set; }
        public RoomType? RoomType { get; set; }
    }
}

