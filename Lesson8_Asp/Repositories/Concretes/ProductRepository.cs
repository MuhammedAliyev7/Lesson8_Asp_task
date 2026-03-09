using Lesson8_Asp.Datas;
using Lesson8_Asp.Models.Entities.Concretes;
using Lesson8_Asp.Repositories.Abstracts;

namespace Lesson8_Asp.Repositories.Concretes
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}