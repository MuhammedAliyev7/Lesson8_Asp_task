using Lesson8_Asp.Models.Entities.Abstracts;

namespace Lesson8_Asp.Models.Entities.Concretes;

public class Student : BaseEntity
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Email { get; set; }

    // Fk
    public int GroupId { get; set; }

    // Navigation Property
    public Group Group { get; set; }
}
