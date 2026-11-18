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

    public async Task<List<Doctors>> GetDoctors()
    {
        return await database1.Doctors.ToListAsync();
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
