using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;
using DataAccessObjects;

namespace Repositories
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        public List<RoomType> GetRoomTypes(string? keyword = null)
        {
            var list = RoomTypeDAO.Instance.GetRoomTypes();
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(t =>
                    t.RoomTypeName.Contains(keyword, System.StringComparison.OrdinalIgnoreCase) ||
                    t.TypeDescription.Contains(keyword, System.StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
            return list;
        }

        public RoomType? GetById(int id) => RoomTypeDAO.Instance.GetById(id);
        public void Add(RoomType t) => RoomTypeDAO.Instance.Add(t);
        public void Update(RoomType t) => RoomTypeDAO.Instance.Update(t);
        public void Delete(int id) => RoomTypeDAO.Instance.Delete(id);
    }
}

