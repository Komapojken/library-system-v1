namespace LibrarySystem.Application.Dto;

public class LoansDto
{
    public int Id { get; set; }
    public string? BookTitle { get; set; }
    public string? MemberName { get; set; }
    public DateTime? EndDate { get; set; }
}