using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;  

namespace Repositories
{
    public interface IRoomRepository
    {
        List<Room> GetRooms(string? keyword = null);
        Room? GetById(int id);
        void Add(Room room);
        void Update(Room room);
        void Delete(int id);
    }
}

