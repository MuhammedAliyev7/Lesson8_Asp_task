using System.ComponentModel.DataAnnotations;

namespace Lesson8_Asp.ViewModels.Student;

public class AddStudentVM
{
    [MinLength(3, ErrorMessage = "Ad 3 herfden az ola bilmez")]
    public string? Name { get; set; }
    [MinLength(3, ErrorMessage = "Soyad 3 herfden az ola bilmez")]
    public string? Surname { get; set; }
    [EmailAddress(ErrorMessage = "Email adress duzgun deyil")]
    [Required(ErrorMessage ="Email hokmen daxil edilmelidir")]
    public string? Email { get; set; }
    [Required(ErrorMessage = "Group hokmen secilmelidir")]
    public int GroupId { get; set; }

}
