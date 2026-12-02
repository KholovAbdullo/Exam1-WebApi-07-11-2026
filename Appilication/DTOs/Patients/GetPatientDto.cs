namespace Appilication.DTOs.Patients;

public class GetPatientDto
{
    public int Id { get; set; }
    public string FullName { get; set; }=null!;
    public string Phone { get; set; }=null!;
    public int BirthDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
