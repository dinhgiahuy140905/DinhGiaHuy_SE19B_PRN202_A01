using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;
using Repositories;

namespace Services
{
    public class RoomTypeService : IRoomTypeService
    {
        private readonly IRoomTypeRepository _repo;
        public RoomTypeService() => _repo = new RoomTypeRepository();

        public List<RoomType> GetRoomTypes(string? keyword = null) => _repo.GetRoomTypes(keyword);
        public RoomType? GetById(int id) => _repo.GetById(id);
        public void Add(RoomType t) => _repo.Add(t);
        public void Update(RoomType t) => _repo.Update(t);
        public void Delete(int id) => _repo.Delete(id);
    }
}
