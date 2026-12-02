using System.Net;
using Appilication.DTOs.Doctors;
using Appilication.Interfaces;
using Appilication.Responses;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Appilication.Servise;

public class DoctorsService(IDoctorsRepository doctorsRepository) : IDoctorsService
{
    private IDoctorsRepository doctorsService = doctorsRepository;
    public async Task<ApiResponse<bool>> AddDoctor(Doctors doctors)
    {
        var res = await doctorsService.AddDoctor(doctors);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"Added!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not Added!",res);
    }

    public async Task<ApiResponse<bool>> DeleteDoctor(int id)
    {
        var res = await doctorsService.DeleteDoctor(id);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"delete!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not delete!",res);
    }

    public async Task<ApiResponse<bool>> DoctorPatchId(int id)
    {
        var res = await doctorsService.DoctorPatchId(id);
        if (res!=true)
        {
            return new ApiResponse<bool>(HttpStatusCode.NotFound, "Doctor not found!",res);
        }

        return new ApiResponse<bool>(HttpStatusCode.OK, "DoctorPatch!",res);
    }

    public async Task<ApiResponse<Doctors>> GetDoctor(int id)
    {
        var res = await doctorsService.GetDoctor(id);
        return res!=null
        ? new ApiResponse<Doctors>(HttpStatusCode.OK, "Doctors id!",res)
        : new ApiResponse<Doctors>(HttpStatusCode.NotFound, "Not Doctors id!",res!);
    }

    public async Task<PagedResponse<List<GetDoctorDto>>> GetDoctors(DoctorsFilter filter)
    {
        filter ??= new DoctorsFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
        var (doctors, totalRecords) = await doctorsService.GetDoctors(filter);
        var doctor = doctors.Select(d=>new GetDoctorDto
        {
            Id=d.Id,
            FullName=d.FullName,
            Specialty=d.Specialty,
            IsActive=d.Isactive,
        }).ToList();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<GetDoctorDto>>(HttpStatusCode.OK,"Doctors!",doctor,totalRecords,filter.Page,filter.PageSize,totalPages);
    }

    public async Task<ApiResponse<bool>> UpdateDoctor(int id,Doctors doctors)
    {
        var res = await doctorsService.UpdateDoctor(id,doctors);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"Update!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not Update!",res);
    }

}
