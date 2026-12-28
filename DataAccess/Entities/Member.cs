namespace Library.API.DataAccess.Entities;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Discriminator { get; set; } = null!;
    public List<Loan> Loans { get; set; } = [];
}