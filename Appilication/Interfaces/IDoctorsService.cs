using Appilication.DTOs.Doctors;
using Appilication.Responses;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Appilication.Interfaces;

public interface IDoctorsService
{
    Task<ApiResponse<bool>> AddDoctor(Doctors doctors);
    Task<ApiResponse<bool>> UpdateDoctor(int id,Doctors doctors);
    Task<ApiResponse<bool>> DeleteDoctor(int id);
    Task<ApiResponse<Doctors>> GetDoctor(int id);
    Task<PagedResponse<List<GetDoctorDto>>> GetDoctors(DoctorsFilter filter);
    Task<ApiResponse<bool>> DoctorPatchId(int id);
}
