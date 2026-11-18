namespace Appilication.DTOs.Patients;

public class UpdatePatientDto
{
    public string FullName { get; set; }=null!;
    public string Phone { get; set; }=null!;
    public DateTime BirthDate { get; set; }
}
