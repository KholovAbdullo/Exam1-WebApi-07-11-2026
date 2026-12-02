using System.Net;
using Appilication.DTOs.Patients;
using Appilication.Interfaces;
using Appilication.Responses;
using Application.Responses;
using Domain.Filters;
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

    public async Task<PagedResponse<List<GetPatientDto>>> GetPatients(PatientsFilter filter)
    {
        filter ??= new PatientsFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
        var (patients, totalRecords) = await patientsRepository1.GetPatients(filter);
        var patient = patients.Select(p=>new GetPatientDto
        {
            Id=p.Id,
            FullName=p.FullName,
            Phone=p.Phone,
            BirthDate=p.birthdate,
            IsActive=p.Isactive
        }).ToList();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<GetPatientDto>>(HttpStatusCode.OK,"Patient!",patient,totalRecords,filter.Page,filter.PageSize,totalPages);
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
