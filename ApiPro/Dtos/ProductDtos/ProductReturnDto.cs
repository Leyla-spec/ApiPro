namespace ApiPro.Dtos.ProductDtos
{
    public class ProductReturnDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public CategoryInProductReturnDto Category { get; set; }
    }
    public class CategoryInProductReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
