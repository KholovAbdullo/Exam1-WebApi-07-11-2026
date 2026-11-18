using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class PatientsRepository(Database database):IPatientsRepository
{
    private Database database1 = database;

    public async Task<bool> AddPatient(Patients patients)
    {
        database1.Patients.Add(patients);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeletePatient(int id)
    {
        var res = await database1.Patients.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            database1.Patients.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<Patients> GetPatient(int id)
    {
        var res = await database1.Patients.FirstOrDefaultAsync(x=>x.Id==id);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<List<Patients>> GetPatients()
    {
        return await database1.Patients.ToListAsync();
    }

    public async Task<bool> PatientPatchId(int id)
    {
        var res = await database1.Patients.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.Isactive=false;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<bool> UpdatePatient(int id, Patients patients)
    {
        var res = await database1.Patients.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.FullName=patients.FullName;
            res.Phone=patients.Phone;
            res.birthdate=patients.birthdate;
            res.Isactive=patients.Isactive;
            res.Createdat=patients.Createdat;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

}
