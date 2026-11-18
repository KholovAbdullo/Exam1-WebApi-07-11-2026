using System.Net;
using Appilication.Interfaces;
using Appilication.Responses;
using Domain.Interfaces;
using Domain.Models;

namespace Appilication.Servise;

public class PatientsService(IPatientsRepository patientsRepository):IPatientsService
{
    private IPatientsRepository patientsRepository1 = patientsRepository;

    public async Task<ApiResponse<bool>> AddPatient(Patients patients)
    {
        var res = await patientsRepository1.AddPatient(patients);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"Added!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not Added!",res);
    }

    public async Task<ApiResponse<bool>> DeletePatient(int id)
    {
        var res = await patientsRepository1.DeletePatient(id);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"delete!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not delete!",res);
    }

    public async Task<ApiResponse<Patients>> GetPatient(int id)
    {
        var res = await patientsRepository1.GetPatient(id);
        return res!=null
        ? new ApiResponse<Patients>(HttpStatusCode.OK, "Patient id!",res)
        : new ApiResponse<Patients>(HttpStatusCode.NotFound, "Not Patient id!",res!);
    }

    public async Task<ApiResponse<List<Patients>>> GetPatients()
    {
        var res = await patientsRepository1.GetPatients();
        return new ApiResponse<List<Patients>>(HttpStatusCode.OK,"Patient!",res);
    }

    public async Task<ApiResponse<bool>> PatientPatchId(int id)
    {
        var res = await patientsRepository1.PatientPatchId(id);
        if (res != true)
        {
            return new ApiResponse<bool>(HttpStatusCode.NotFound, "PatientPatchid not found!",res);
        }

        return new ApiResponse<bool>(HttpStatusCode.OK, "Patient Patch id!",res);
    }


    public async Task<ApiResponse<bool>> UpdatePatient(int id,Patients patients)
    {
        var res = await patientsRepository1.UpdatePatient(id,patients);
        return res==true
        ? new ApiResponse<bool>(HttpStatusCode.OK,"Update!",res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError,"Not update!",res);
    }

}
