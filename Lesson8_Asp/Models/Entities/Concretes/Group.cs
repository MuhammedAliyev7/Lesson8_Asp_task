using Lesson8_Asp.Models.Entities.Abstracts;

namespace Lesson8_Asp.Models.Entities.Concretes;

public class Group : BaseEntity
{
    public string? Name { get; set; }
    public string? Description { get; set; }


    // navigation property
    public ICollection<Student> Students { get; set; }
}
