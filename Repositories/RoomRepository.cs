using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;
using DataAccessObjects;

namespace Repositories
{
    public class RoomRepository : IRoomRepository
    {
        public List<Room> GetRooms(string? keyword = null)
        {
            var list = RoomDAO.Instance.GetRooms().Where(r => r.RoomStatus == 1);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(r =>
                    r.RoomNumber.Contains(keyword, System.StringComparison.OrdinalIgnoreCase) ||
                    r.RoomDescription.Contains(keyword, System.StringComparison.OrdinalIgnoreCase)
                );
            }

            return list.ToList();
        }

        public Room? GetById(int id)
        {
            return RoomDAO.Instance.GetById(id);
        }

        public void Add(Room room)
        {
            RoomDAO.Instance.Add(room);
        }

        public void Update(Room room)
        {
            RoomDAO.Instance.Update(room);
        }

        public void Delete(int id)
        {
            RoomDAO.Instance.Delete(id);
        }
    }
}
