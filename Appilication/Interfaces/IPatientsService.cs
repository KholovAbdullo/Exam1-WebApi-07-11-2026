using Appilication.Responses;
using Domain.Models;

namespace Appilication.Interfaces;

public interface IPatientsService
{
    Task<ApiResponse<bool>> AddPatient(Patients patients);
    Task<ApiResponse<bool>> UpdatePatient(int id,Patients patients);
    Task<ApiResponse<bool>> DeletePatient(int id);
    Task<ApiResponse<Patients>> GetPatient(int id);
    Task<ApiResponse<List<Patients>>> GetPatients();
    Task<ApiResponse<bool>> PatientPatchId(int id);
}