using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;
using Repositories;

namespace Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _repo;
        public RoomService() => _repo = new RoomRepository();

        public List<Room> GetRooms(string? keyword = null) => _repo.GetRooms(keyword);
        public Room? GetById(int id) => _repo.GetById(id);
        public void Add(Room room) => _repo.Add(room);
        public void Update(Room room) => _repo.Update(room);
        public void Delete(int id) => _repo.Delete(id);
    }
}

