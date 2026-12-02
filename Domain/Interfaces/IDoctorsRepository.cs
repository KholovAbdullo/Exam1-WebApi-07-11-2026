using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IDoctorsRepository
{
    Task<bool> AddDoctor(Doctors doctors);
    Task<bool> UpdateDoctor(int id,Doctors doctors);
    Task<bool> DeleteDoctor(int id);
    Task<Doctors> GetDoctor(int id);
    Task<(List<Doctors> doctors, int TotalCount)> GetDoctors(DoctorsFilter filter);
    Task<bool> DoctorPatchId(int id);
}
