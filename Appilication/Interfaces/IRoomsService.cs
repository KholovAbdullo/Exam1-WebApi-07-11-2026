using Appilication.Responses;
using Domain.Models;

namespace Appilication.Interfaces;

public interface IRoomsService
{
    Task<ApiResponse<bool>> AddRoom(Rooms Rooms);
    Task<ApiResponse<bool>> UpdateRoom(int id,Rooms Rooms);
    Task<ApiResponse<bool>> DeleteRoom(int id);
    Task<ApiResponse<Rooms>> GetRoom(int id);
    Task<ApiResponse<List<Rooms>>> GetRooms();
    Task<ApiResponse<bool>> RoomPatchId(int id);
}
