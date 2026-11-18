namespace Appilication.DTOs.Doctors;

public class UpdateDoctorDto
{
    public string FullName { get; set; }=null!;
    public string Specialty { get; set; }=null!;
    public DateTime HiredAt { get; set; }
}
