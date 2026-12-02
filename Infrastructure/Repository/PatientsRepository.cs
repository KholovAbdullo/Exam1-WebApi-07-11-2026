using Dapper;
using Domain.Filters;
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

    public async Task<(List<Patients> patients, int TotalCount)> GetPatients(PatientsFilter filter)
    {
        IQueryable<Patients> patient = database1.Patients.AsNoTracking();
    
        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            patient = patient.Where(x => x.FullName.ToLower().Contains(filter.FullName.ToLower()));
        }
    
        if (!string.IsNullOrWhiteSpace(filter.Phone))
        {
            patient = patient.Where(x => x.Phone.Contains(filter.Phone));
        }
    
        if (filter.birthdate.HasValue)
        {
            patient = patient.Where(x => x.birthdate == filter.birthdate);
        }
    
        if (filter.Isactive.HasValue)
        {
            patient = patient.Where(x => x.Isactive == filter.Isactive);
        }
    
        if (filter.Createdat.HasValue)
        {
            patient = patient.Where(x => x.Createdat.Date == filter.Createdat.Value.Date);
        }
    
        var totalRecords = await patient.CountAsync();
    
        var offset = ((long)filter.Page - 1) * filter.PageSize;
    
        if (offset > int.MaxValue)
        {
            return (new List<Patients>(), totalRecords);
        }
    
        var pagePatients = await patient
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();
    
        return (pagePatients, totalRecords);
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
