using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class RoomsRepository(Database database):IRoomsRepository
{
    private Database database1 =database;

    public async Task<bool> AddRoom(Rooms Rooms)
    {
        database1.Rooms.Add(Rooms);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteRoom(int id)
    {
        var res = await database1.Rooms.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            database1.Rooms.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<Rooms> GetRoom(int id)
    {
        var res = await database1.Rooms.FirstOrDefaultAsync(x=>x.Id==id);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<List<Rooms>> GetRooms()
    {
        return await database1.Rooms.ToListAsync();
    }

    public async Task<bool> RoomPatchId(int id)
    {
        var res = await database1.Rooms.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.Isactive=false;
        }

        var re = await database1.SaveChangesAsync();

        return re>0;
    }

    public async Task<bool> UpdateRoom(int id, Rooms Rooms)
    {
        var res = await database1.Rooms.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.Name=Rooms.Name;
            res.Isactive=Rooms.Isactive;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

}
