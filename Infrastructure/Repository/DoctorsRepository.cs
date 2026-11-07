using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repository;

public class DoctorsRepository(Database database) : IDoctorsRepository
{
    private Database database1 = database;

    public async Task<bool> AddDoctor(Doctors doctors)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = "insert into Doctors(fullname,specialty,isactive,hiredat) values(@Fullname,@Specialty,@Isactive,@Hiredat)";
        var res = await conn.ExecuteAsync(query,doctors);
        return res>0; 
    }

    public async Task<bool> DeleteDoctor(int id)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = "delete from Doctors where id=@id";
        var res = await conn.ExecuteAsync(query,new {id});
        return res>0;
    }

    public async Task<Doctors> GetDoctor(int id)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = "select * from Doctors where id=@id";
        var res = await conn.QuerySingleOrDefaultAsync<Doctors>(query,new{id});
        return res!;
    }

    public async Task<List<Doctors>> GetDoctors()
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = await conn.QueryAsync<Doctors>("select * from Doctors");
        return query.ToList();
    }

    public async Task<bool> UpdateDoctor(Doctors doctors)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = "update Doctors set fullname=@Fullname,specialty=@Specialty,isactive=@Isactive,hiredat=@hiredat where id=@id";
        var res = await conn.ExecuteAsync(query,doctors);
        return res>0;
    }

}
