namespace Domain.Filters;

public class RoomsFilter
{
    public string? Name { get; set; }
    public bool? Isactive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
