using Appilication.DTOs.Patients;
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
public class PatientsController(IPatientsService patientsService) : ControllerBase
{
    private IPatientsService patient = patientsService;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddPatient(Patients patients)
    {
        return await patient.AddPatient(patients);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdatePatient(int id,Patients patients)
    {
        return await patient.UpdatePatient(id,patients);
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<ApiResponse<bool>> PatientPatchId(int id)
    {
        return await patient.PatientPatchId(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<Patients>> GetPatient(int id)
    {
        return await patient.GetPatient(id);
    }

    [HttpGet]
    public async Task<PagedResponse<List<GetPatientDto>>> GetPatients([FromQuery]PatientsFilter filter)
    {
        return await patient.GetPatients(filter);
    }
}
