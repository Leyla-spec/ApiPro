using ApiPro.Dtos.CategoryDtos;
using ApiPro.Helper;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController
        (ApiDbContext apiDbContext, 
        IMapper mapper)
        : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            var categories = apiDbContext.Categories
                .Include(c => c.Products)
                .ToList();
           var categoryReturnDtos = mapper.Map<List<CategoryReturnDto>>(categories);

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
            var categoryReturnDto = mapper.Map<CategoryReturnDto>(category);

            return Ok(categoryReturnDto);
        }
        [HttpPost]
        public ActionResult<Category> CreateCategory([FromForm]CategoryCreateDto categoryCreateDto)
        {
            var category = mapper.Map<Category>(categoryCreateDto);
            apiDbContext.Categories.Add(category);
            apiDbContext.SaveChanges();
            return StatusCode(201, category);

        }

        [HttpPut("{id}")]
        public ActionResult<Category> UpdateCategory([FromRoute] int id,[FromForm] CategoryUpdateDto categoryUpdateDto)
        {
            var category = apiDbContext.Categories.Find(id);
            if (category == null)
                return NotFound();
            string oldImageUrl = category.ImageUrl;
            mapper.Map(categoryUpdateDto, category);
            if (categoryUpdateDto.File != null)
            {
                FileManager.DeleteFile("images", oldImageUrl);
            }
            apiDbContext.SaveChanges();
            return NoContent();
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
