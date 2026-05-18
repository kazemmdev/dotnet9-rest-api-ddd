namespace StudentApi.Domains.Student.Validators;


using FluentValidation;
using StudentApi.Domains.Student.Models;

public class UpdateStudentValidator: AbstractValidator<UpdateStudentDto>
{
    public UpdateStudentValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MinimumLength(2).WithMessage("Name must be at least 2 characters long.")
            .MaximumLength(50).WithMessage("Name must be at most 50 characters long.");

        RuleFor(x => x.Age)
            .InclusiveBetween(5, 100).WithMessage("Age must be between 5 and 100.");

        RuleFor(x => x.Grade)
            .InclusiveBetween(0, 100).WithMessage("Grade must be between 0 and 100.");
    }    
}