using Appilication.DTOs.Patients;
using Appilication.Responses;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Appilication.Interfaces;

public interface IPatientsService
{
    Task<ApiResponse<bool>> AddPatient(Patients patients);
    Task<ApiResponse<bool>> UpdatePatient(int id,Patients patients);
    Task<ApiResponse<bool>> DeletePatient(int id);
    Task<ApiResponse<Patients>> GetPatient(int id);
    Task<PagedResponse<List<GetPatientDto>>> GetPatients(PatientsFilter filter);
    Task<ApiResponse<bool>> PatientPatchId(int id);
}