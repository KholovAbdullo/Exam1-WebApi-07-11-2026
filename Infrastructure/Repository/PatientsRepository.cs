using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repository;

public class PatientsRepository(Database database):IPatientsRepository
{
    private Database database1 = database;

    public async Task<bool> AddPatient(Patients patients)
    {
        using var conn = database1.Connection();
        conn.Open();
        var query = "insert into Patients(fullname,phone,birthdate,isactive,createdat) values(@Fullname,@Phone,@Birthdate,@Isactive,@Createdat)";
        var res = await conn.ExecuteAsync(query,patients);
        return res > 0;
    }

    public async Task<bool> DeletePatient(int id)
    {
        using var conn = database1.Connection();
        conn.Open();
        var query ="delete from Patients where id=@id";
        var res = await conn.ExecuteAsync(query,new {id});
        return res > 0;
    }

    public async Task<Patients> GetPatient(int id)
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = "select * from Patients where id=@id";
        var res = await conn.QuerySingleOrDefaultAsync<Patients>(query,new{id});
        return res!;
    }

    public async Task<List<Patients>> GetPatients()
    {
        using var conn=database1.Connection();
        conn.Open();
        var query = await conn.QueryAsync<Patients>("select * from Patients");
        return query.ToList();
    }

    public async Task<bool> UpdatePatient(Patients patients)
    {
        using var conn = database1.Connection();
        conn.Open();
        var query = "update Patients set fullname=@Fullname,phone=@Phone,birthdate=@Birthdate,isactive=@Isactive,createdat=@Createdat where id=@id";
        var res = await conn.ExecuteAsync(query,patients);
        return res > 0;
    }

}
