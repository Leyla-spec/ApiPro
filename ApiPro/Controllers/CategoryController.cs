using ApiPro.Dtos.CategoryDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController
        (ApiDbContext apiDbContext)
        : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            var categories = apiDbContext.Categories
                .Include(c => c.Products)
                .ToList();
            var categoryReturnDtos = categories.Select(category => new CategoryReturnDto
            {
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                Products = category.Products?.Select(product => new ProductInCategoryReturnDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price
                }).ToList()
            }).ToList();

            return Ok(categoryReturnDtos);
        }
        [HttpGet("{id}")]
        public ActionResult<Category> GetCategoryById(int id)
        {
            var category = apiDbContext.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            var categoryReturnDto = new CategoryReturnDto
            {
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                Products = category.Products.Select(product => new ProductInCategoryReturnDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price
                }).ToList()
            };

            return Ok(categoryReturnDto);
        }
        [HttpPost]
        public ActionResult<Category> CreateCategory(CategoryCreateDto categoryCreateDto)
        {
            var category = new Category
            {
                Name = categoryCreateDto.Name,
                Description = categoryCreateDto.Description,
                CreatedAt = DateTime.UtcNow
            };
            apiDbContext.Categories.Add(category);
            apiDbContext.SaveChanges();
            return StatusCode(201, category);

        }
        [HttpPut("{id}")]
        public ActionResult<Category> UpdateCategory(int id, Category updatedCategory)
        {
            var category = apiDbContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Name = updatedCategory.Name;
            apiDbContext.SaveChanges();
            return Ok(category);
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteCategory(int id)
        {
            var category = apiDbContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            apiDbContext.Categories.Remove(category);
            apiDbContext.SaveChanges();
            return NoContent();
        }
        [HttpPatch("{id}")]
        public ActionResult<Category> PatchCategory(int id, string name)
        {
            var category = apiDbContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Name = name;
            category.Id = id;
            apiDbContext.SaveChanges();
            return NoContent();
        }
    }
}
