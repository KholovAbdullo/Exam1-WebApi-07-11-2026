namespace Domain.Models;

public class Patients
{
    public int Id { get; set; }
    public string FullName { get; set;}=null!;
    public string Phone { get; set; }=null!;
    public DateOnly birthdate { get; set; }
    public bool Isactive { get; set; }=true; 
    public DateTime Createdat { get; set; }=DateTime.Now; 
}
