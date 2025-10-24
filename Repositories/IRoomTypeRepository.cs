using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;

namespace Repositories
{
    public interface IRoomTypeRepository
    {
        List<RoomType> GetRoomTypes(string? keyword = null);
        RoomType? GetById(int id);
        void Add(RoomType t);
        void Update(RoomType t);
        void Delete(int id);
    }
}

