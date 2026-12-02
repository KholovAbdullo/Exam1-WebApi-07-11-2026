namespace Domain.Filters;

public class PatientsFilter
{
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public int? birthdate { get; set; }
    public bool? Isactive { get; set; }
    public DateTime? Createdat { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
