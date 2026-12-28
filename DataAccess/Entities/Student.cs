namespace Library.API.DataAccess.Entities;

public class Student: Member
{
    public string University { get; set; } = null!;
    public string Course { get; set; } = null!;
}