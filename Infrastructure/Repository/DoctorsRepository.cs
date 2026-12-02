using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class DoctorsRepository(Database database) : IDoctorsRepository
{
    private Database database1 = database;

    public async Task<bool> AddDoctor(Doctors doctors)
    {
        database1.Doctors.Add(doctors);
        var res = await database1.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteDoctor(int id)
    {
        var res = await database1.Doctors.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            database1.Doctors.Remove(res);
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<bool> DoctorPatchId(int id)
    {
        var res = await database1.Doctors.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.Isactive=false;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

    public async Task<Doctors> GetDoctor(int id)
    {
        var res = await database1.Doctors.FirstOrDefaultAsync(x=>x.Id==id);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<(List<Doctors> doctors, int TotalCount)> GetDoctors(DoctorsFilter filter)
    {
        IQueryable<Doctors> doctor = database1.Doctors.AsNoTracking();
    
        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            doctor = doctor.Where(x => x.FullName.ToLower().Contains(filter.FullName.ToLower()));
        }
    
        if (!string.IsNullOrWhiteSpace(filter.Specialty))
        {
            doctor = doctor.Where(x => x.Specialty.ToLower().Contains(filter.Specialty.ToLower()));
        }
    
        if (filter.Isactive.HasValue)
        {
            doctor = doctor.Where(x => x.Isactive == filter.Isactive);
        }
    
        if (filter.Hiredat.HasValue)
        {
            doctor = doctor.Where(x => x.Hiredat == filter.Hiredat);
        }
    
        var totalRecords = await doctor.CountAsync();
    
        var offset = ((long)filter.Page - 1) * filter.PageSize;
    
        if (offset > int.MaxValue)
        {
            return (new List<Doctors>(), totalRecords);
        }
    
        var pageDoctors = await doctor
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();
    
        return (pageDoctors, totalRecords);
    }

    public async Task<bool> UpdateDoctor(int id,Doctors doctors)
    {
        var res = await database1.Doctors.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            res.FullName=doctors.FullName;
            res.Hiredat=doctors.Hiredat;
            res.Isactive=doctors.Isactive;
            res.Specialty=doctors.Specialty;
        }

        var re = await database1.SaveChangesAsync();
        return re>0;
    }

}
