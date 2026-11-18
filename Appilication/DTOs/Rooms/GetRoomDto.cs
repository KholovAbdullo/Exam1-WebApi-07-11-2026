namespace Appilication.DTOs.Rooms;

public class GetRoomDto
{
    public int Id { get; set; }
    public string Name { get; set; }=null!;
    public bool IsActive { get; set; }
}
