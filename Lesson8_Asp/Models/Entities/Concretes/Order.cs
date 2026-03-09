using Lesson8_Asp.Models.Entities.Abstracts;

namespace Lesson8_Asp.Models.Entities.Concretes
{
    public class Order : BaseEntity
    {
        public int ProductId { get; set; }

        public Product Product { get; set; }

        public int Quantity { get; set; }
    }
}