using Appilication.Responses;
using Domain.Models;

namespace Appilication.Interfaces;

public interface IDoctorsService
{
    Task<ApiResponse<bool>> AddDoctor(Doctors doctors);
    Task<ApiResponse<bool>> UpdateDoctor(int id,Doctors doctors);
    Task<ApiResponse<bool>> DeleteDoctor(int id);
    Task<ApiResponse<Doctors>> GetDoctor(int id);
    Task<ApiResponse<List<Doctors>>> GetDoctors();
    Task<ApiResponse<bool>> DoctorPatchId(int id);
}
