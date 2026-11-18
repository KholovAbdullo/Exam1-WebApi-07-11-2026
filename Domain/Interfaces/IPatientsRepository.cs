using Domain.Models;

namespace Domain.Interfaces;

public interface IPatientsRepository
{
    Task<bool> AddPatient(Patients patients);
    Task<bool> UpdatePatient(int id,Patients patients);
    Task<bool> DeletePatient(int id);
    Task<Patients> GetPatient(int id);
    Task<List<Patients>> GetPatients();
    Task<bool> PatientPatchId(int id);
}
