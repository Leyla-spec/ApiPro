using ApiPro.Dtos;
using ApiPro.Dtos.ProductDtos;
using ApiPro.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController
        (ApiDbContext apiDbContext)
        : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = apiDbContext.Products
                .Include(p => p.Category)
                .ToList();
            var productReturnDtos = products.Select(product => new ProductReturnDto
            {
                Name = product.Name,
                Price = product.Price,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                Category = new CategoryInProductReturnDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description
                }
            }).ToList();

            return Ok(productReturnDtos);
        }
        [HttpGet("{id}")]
        public ActionResult<Product> GetProductById(int id)
        {
            var product = apiDbContext.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id );
            if (product == null)
            {
                return NotFound();
            }
            var productReturnDto = new ProductReturnDto
            {
                Name = product.Name,
                Price = product.Price,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                Category = new CategoryInProductReturnDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description
                }
            };
            return Ok(productReturnDto);
        }
        [HttpPost]
        public ActionResult<Product> CreateProduct(ProductCategoryDto productCategotyDto)
        {
            var category = apiDbContext.Categories.Find(productCategotyDto.CategoryId);
            if (category == null)
            {
                return BadRequest("Invalid CategoryId");
            }
            var product = new Product
            {
                Name = productCategotyDto.Name,
                Price = productCategotyDto.Price,
                CategoryId = productCategotyDto.CategoryId, 
                CreatedAt = DateTime.UtcNow
            };
            apiDbContext.Products.Add(product);
            apiDbContext.SaveChanges();
            return StatusCode(201);
        }
        [HttpPut("{id}")]
        public ActionResult<Product> UpdateProduct(int id, Product updatedProduct)
        {
            var product = apiDbContext.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            apiDbContext.SaveChanges();
            return Ok(product);
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteProduct(int id)
        {
            var product = apiDbContext.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            apiDbContext.Products.Remove(product);
            apiDbContext.SaveChanges();
            return NoContent();
        }
    }
}
