using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repository;

public class RoomsRepository(Database database):IRoomsRepository
{
    private Database database1 =database;

    public async Task<bool> AddRoom(Rooms Rooms)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query="insert into Rooms(name,isactive) values(@Name,@Isactive)";
        var res = await conn.ExecuteAsync(query,Rooms);
        return res>0;
    }

    public async Task<bool> DeleteRoom(int id)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query="delete from Rooms where id=@id";
        var res = await conn.ExecuteAsync(query,new{id});
        return res>0;
    }

    public async Task<Rooms> GetRoom(int id)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = "select * from Rooms";
        var res = await conn.QuerySingleOrDefaultAsync<Rooms>(query);
        return res!;
    }

    public async Task<List<Rooms>> GetRooms()
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = await conn.QueryAsync<Rooms>("select * from Rooms");
        return query.ToList();
    }

    public async Task<bool> UpdateRoom(Rooms Rooms)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query="update Rooms set name=@Name,isactive=@Isactive where id=@id";
        var res = await conn.ExecuteAsync(query,Rooms);
        return res>0;
    }

}
