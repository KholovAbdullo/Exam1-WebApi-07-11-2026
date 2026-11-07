namespace Domain.Models;

public class Doctors
{
    public int Id { get; set; }
    public string FullName { get; set; }=null!;
    public string Specialty { get; set; }=null!;
    public bool Isactive { get; set; }=true;
    public DateOnly Hiredat { get; set; } 
}
