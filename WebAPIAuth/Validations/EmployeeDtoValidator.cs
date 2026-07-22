using FluentValidation;
using WebAPIAuth.Dto;
namespace WebAPIAuth.Validations
{
    public class EmployeeDtoValidator : AbstractValidator<EmployeeDto>
    {
        public EmployeeDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required.")
                .MaximumLength(50);

            RuleFor(x => x.EmailAddress)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Invalid Email.");

            RuleFor(x => x.Position)
                .NotEmpty()
                .WithMessage("Position is required.");

            RuleFor(x => x.Department)
                .NotEmpty()
                .WithMessage("Department is required.");

            RuleFor(x => x.DOB)
                .NotNull()
                .WithMessage("Date of Birth is required.");
        }
    }
}
