using System.ComponentModel.DataAnnotations;

namespace Lesson8_Asp.ViewModels.Group;

public class AddGroupViewModel
{
    [MinLength(3, ErrorMessage ="Ad 3 herfden az ola bilmez")]
    [MaxLength(10, ErrorMessage ="Ad 10 herfden cox ola bilmez")]
    [Required(ErrorMessage ="Ad hokmen daxil edilmelidir")]
    public string Name { get; set; }

    [MinLength(3, ErrorMessage = "Description 3 herfden az ola bilmez")]
    [MaxLength(10, ErrorMessage = "Description 10 herfden cox ola bilmez")]
    [Required(ErrorMessage = "Description hokmen daxil edilmelidir")]
    public string Description { get; set; }
}
