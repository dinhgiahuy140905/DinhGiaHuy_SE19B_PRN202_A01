using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;

namespace DataAccessObjects
{
    public class RoomTypeDAO
    {
        private static readonly List<RoomType> roomTypes = new()
        {
            new RoomType { RoomTypeID = 1, RoomTypeName = "Single", TypeDescription = "Phòng đơn 1 người", TypeNote = "Giá rẻ" },
            new RoomType { RoomTypeID = 2, RoomTypeName = "Double", TypeDescription = "Phòng đôi 2 người", TypeNote = "Phù hợp cặp đôi" },
            new RoomType { RoomTypeID = 3, RoomTypeName = "Family", TypeDescription = "Phòng gia đình 4 người", TypeNote = "Rộng, tiện nghi" }
        };

        private static RoomTypeDAO? instance;
        private static readonly object lockObj = new();

        public static RoomTypeDAO Instance
        {
            get
            {
                lock (lockObj)
                {
                    instance ??= new RoomTypeDAO();
                    return instance;
                }
            }
        }

        public List<RoomType> GetRoomTypes() => roomTypes;

        public RoomType? GetById(int id) => roomTypes.SingleOrDefault(t => t.RoomTypeID == id);

        public void Add(RoomType t)
        {
            if (roomTypes.Any(x => x.RoomTypeID == t.RoomTypeID || x.RoomTypeName == t.RoomTypeName))
                throw new System.Exception("RoomType already exists!");
            roomTypes.Add(t);
        }

        public void Update(RoomType t)
        {
            var ex = GetById(t.RoomTypeID);
            if (ex == null) throw new System.Exception("RoomType not found!");
            ex.RoomTypeName = t.RoomTypeName;
            ex.TypeDescription = t.TypeDescription;
            ex.TypeNote = t.TypeNote;
        }

        public void Delete(int id)
        {
            var ex = GetById(id);
            if (ex == null) throw new System.Exception("RoomType not found!");
            roomTypes.Remove(ex);
        }
    }
}

