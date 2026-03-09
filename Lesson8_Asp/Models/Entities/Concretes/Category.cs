using Lesson8_Asp.Models.Entities.Abstracts;

namespace Lesson8_Asp.Models.Entities.Concretes
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }

        public List<Product> Products { get; set; }
    }
}