using Lesson8_Asp.Models.Entities.Abstracts;

namespace Lesson8_Asp.Models.Entities.Concretes
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}