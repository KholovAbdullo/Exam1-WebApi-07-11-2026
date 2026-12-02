using System.Net;
using Appilication.DTOs.Rooms;
using Appilication.Interfaces;
using Appilication.Responses;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Appilication.Servise;

public class RoomService(IRoomsRepository roomsRepository) : IRoomsService
{
    private IRoomsRepository roomsRepository1 = roomsRepository;
    public async Task<ApiResponse<bool>> AddRoom(Rooms Rooms)
    {
        var res = await roomsRepository1.AddRoom(Rooms);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"Added!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not Added!",res);
    }

    public async Task<ApiResponse<bool>> DeleteRoom(int id)
    {
        var res = await roomsRepository1.DeleteRoom(id);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"delete!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not delete!",res);
    }

    public async Task<ApiResponse<Rooms>> GetRoom(int id)
    {
        var res = await roomsRepository1.GetRoom(id);
        return res!=null
        ? new ApiResponse<Rooms>(HttpStatusCode.OK, "Rooms id!",res)
        : new ApiResponse<Rooms>(HttpStatusCode.NotFound, "Not Room id!",res!);
    }

    public async Task<PagedResponse<List<GetRoomDto>>> GetRooms(RoomsFilter filter)
    {
        filter ??= new RoomsFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
        var (rooms, totalRecords) = await roomsRepository1.GetRooms(filter);
        var room = rooms.Select(r=>new GetRoomDto
        {
            Id=r.Id,
            Name=r.Name,
            IsActive=r.Isactive
        }).ToList();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<GetRoomDto>>(HttpStatusCode.OK,"Rooms!",room,totalRecords,filter.Page,filter.PageSize,totalPages);
    }

    public async Task<ApiResponse<bool>> RoomPatchId(int id)
    {
        var res = await roomsRepository1.RoomPatchId(id);
        if (res != true)
        {
            return new ApiResponse<bool>(HttpStatusCode.NotFound, "RoomRatchid not found!",res);
        }

        return new ApiResponse<bool>(HttpStatusCode.OK, "RoomPatchid!",res);
    }


    public async Task<ApiResponse<bool>> UpdateRoom(int id,Rooms Rooms)
    {
        var res = await roomsRepository1.UpdateRoom(id,Rooms);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"Update!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not Update!",res);
    }

}
