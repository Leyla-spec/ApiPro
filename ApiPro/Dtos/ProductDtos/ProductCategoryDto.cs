using System.ComponentModel.DataAnnotations;

namespace ApiPro.Dtos.ProductDtos
{
    public class ProductCategoryDto
    {
        [MaxLength(10)]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
