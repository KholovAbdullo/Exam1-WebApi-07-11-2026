using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IRoomsRepository
{
    Task<bool> AddRoom(Rooms Rooms);
    Task<bool> UpdateRoom(int id,Rooms Rooms);
    Task<bool> DeleteRoom(int id);
    Task<Rooms> GetRoom(int id);
    Task<(List<Rooms> rooms, int TotalCount)> GetRooms(RoomsFilter filter);
    Task<bool> RoomPatchId(int id);
}
