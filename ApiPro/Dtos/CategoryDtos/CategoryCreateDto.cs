using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace ApiPro.Dtos.CategoryDtos
{
    public class CategoryCreateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IFormFile File { get; set; }
    }
    public class CategoryCreateDtoValidator : AbstractValidator<CategoryCreateDto>
    {
        public CategoryCreateDtoValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
            RuleFor(c => c.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
            RuleFor(c => c.File)
                .Must(file => file == null || file.Length <= 2*1024*1024)
                .WithMessage("File must not be empty if provided.")
                .Must(file => file == null || file.ContentType
                .StartsWith("image/")).WithMessage("Only image files are allowed.");
            RuleFor(c => c)
                .Custom((c, context) =>                 {
                    if (c.File == null)
                    {
                        context.AddFailure("File", "File is required.");
                        return;
                    }
                    if(!c.File.ContentType.Contains("image/"))
                    {
                        context.AddFailure("File", "Only image files are allowed.");
                    }
                    if(c.File.Length > 2*1024*1024)
                    {
                        context.AddFailure("File", "File size must be less than 2 MB.");
                    }
                });
        }
    }

}
