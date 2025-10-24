using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;


namespace DataAccessObjects
{
    public class RoomDAO
    {
        private static List<Room> rooms = new List<Room>()
        {
            new Room { RoomID=1, RoomNumber="101", RoomDescription="Single", RoomMaxCapacity=1, RoomPricePerDate=50, RoomTypeID=1 },
            new Room { RoomID=2, RoomNumber="102", RoomDescription="Double", RoomMaxCapacity=2, RoomPricePerDate=80, RoomTypeID=2 }
        };

        private static RoomDAO? instance;
        private static readonly object lockObj = new object();
        public static RoomDAO Instance
        {
            get { lock (lockObj) { instance ??= new RoomDAO(); return instance; } }
        }

        public List<Room> GetRooms() => rooms;
        public Room? GetById(int id) => rooms.SingleOrDefault(r => r.RoomID == id);
        public void Add(Room r)
        {
            if (rooms.Any(x => x.RoomID == r.RoomID || x.RoomNumber == r.RoomNumber)) throw new System.Exception("Room exists");
            rooms.Add(r);
        }
        public void Update(Room r)
        {
            var ex = GetById(r.RoomID);
            if (ex == null) throw new System.Exception("Room not found");
            ex.RoomNumber = r.RoomNumber;
            ex.RoomDescription = r.RoomDescription;
            ex.RoomMaxCapacity = r.RoomMaxCapacity;
            ex.RoomStatus = r.RoomStatus;
            ex.RoomPricePerDate = r.RoomPricePerDate;
            ex.RoomTypeID = r.RoomTypeID;
        }
        public void Delete(int id)
        {
            var ex = GetById(id);
            if (ex == null) throw new System.Exception("Room not found");
            rooms.Remove(ex);
        }
    }
}

