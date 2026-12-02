using Appilication.DTOs.Doctors;
using Appilication.Interfaces;
using Appilication.Responses;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DoctorsController(IDoctorsService doctorsService) : ControllerBase
{
    private IDoctorsService doctorsService1 = doctorsService;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddDoctor(Doctors doctors)
    {
        return await doctorsService1.AddDoctor(doctors);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateDoctor(int id,Doctors doctors)
    {
        return await doctorsService1.UpdateDoctor(id,doctors);
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<ApiResponse<bool>> DoctorPatchId(int id)
    {
        return await doctorsService1.DoctorPatchId(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<Doctors>> GetDoctor(int id)
    {
        return await doctorsService1.GetDoctor(id);
    }

    [HttpGet]
    public async Task<PagedResponse<List<GetDoctorDto>>> GetDoctors([FromQuery]DoctorsFilter filter)
    {
        return await doctorsService1.GetDoctors(filter);
    }
}
