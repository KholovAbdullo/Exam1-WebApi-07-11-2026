using Appilication.Interfaces;
using Appilication.Responses;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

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
    public async Task<ApiResponse<List<Rooms>>> GetRooms()
    {
        return await roomsService1.GetRooms();
    }
}
