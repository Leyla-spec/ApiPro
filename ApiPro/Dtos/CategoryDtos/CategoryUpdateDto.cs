using FluentValidation;

namespace ApiPro.Dtos.CategoryDtos
{
    public class CategoryUpdateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IFormFile File { get; set; }
    }
    public class CategoryUpdateDtoValidator : AbstractValidator<CategoryUpdateDto>
    {
        public CategoryUpdateDtoValidator() 
        {
            RuleFor(c => c.Name).NotEmpty().WithMessage("Name required")
                .MaximumLength(10).WithMessage("Name cannot exceed 10 character");
            RuleFor(c => c.Description).NotEmpty().WithMessage("Description required")
              .MaximumLength(500).WithMessage("Description cannot exceed 500 character");
            RuleFor(c => c)
                .Custom((c, context) =>
                {
                    if (c.File == null)
                    {
                        if (!c.File.ContentType.Contains("image/"))
                        {
                            context.AddFailure("File", "Only image files are allowed.");
                        }
                        if (c.File.Length > 2 * 1024 * 1024)
                        {
                            context.AddFailure("File", "File size must be less than or equal to 2MB.");
                        }
                    }
                });
        }
    }
}
