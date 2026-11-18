using Appilication.Interfaces;
using Appilication.Responses;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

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
    public async Task<ApiResponse<List<Doctors>>> GetDoctors()
    {
        return await doctorsService1.GetDoctors();
    }
}
