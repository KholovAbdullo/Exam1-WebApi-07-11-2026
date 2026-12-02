using Appilication.DTOs.Rooms;
using Appilication.Responses;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Appilication.Interfaces;

public interface IRoomsService
{
    Task<ApiResponse<bool>> AddRoom(Rooms Rooms);
    Task<ApiResponse<bool>> UpdateRoom(int id,Rooms Rooms);
    Task<ApiResponse<bool>> DeleteRoom(int id);
    Task<ApiResponse<Rooms>> GetRoom(int id);
    Task<PagedResponse<List<GetRoomDto>>> GetRooms(RoomsFilter filter);
    Task<ApiResponse<bool>> RoomPatchId(int id);
}
