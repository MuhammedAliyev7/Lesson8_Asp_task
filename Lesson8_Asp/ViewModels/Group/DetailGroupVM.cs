namespace Lesson8_Asp.ViewModels.Group;

public class DetailGroupVM
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int StudentCount { get; set; }

    public List<StudentForGroupViewModel> Students { get; set; }
}



public class StudentForGroupViewModel
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Email { get; set; }
}
