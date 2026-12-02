using Appilication.DTOs.Rooms;
using Appilication.Interfaces;
using Appilication.Responses;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RoomsController(IRoomsService roomsService) : ControllerBase
{
    private IRoomsService roomsService1 = roomsService;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddRoom(Rooms Rooms)
    {
        return await roomsService1.AddRoom(Rooms);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateRoom(int id,Rooms Rooms)
    {
        return await roomsService1.UpdateRoom(id,Rooms);
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<ApiResponse<bool>> RoomPatchId(int id)
    {
        return await roomsService1.RoomPatchId(id);
    }

    [HttpGet]
    public async Task<PagedResponse<List<GetRoomDto>>> GetRooms([FromQuery]RoomsFilter filter)
    {
        return await roomsService1.GetRooms(filter);
    }
}
