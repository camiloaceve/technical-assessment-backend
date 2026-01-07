using FluentValidation;
using UserAddressApi.Application.Features.Users.Dtos;

namespace UserAddressApi.Application.Features.Users.Validators
{
    public class CreateUserValidator : AbstractValidator<CreateUserDto>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es requerido")
                .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("El teléfono es requerido")
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Formato de teléfono inválido")
                .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("La dirección es requerida")
                .MaximumLength(500).WithMessage("La dirección no puede exceder 500 caracteres");

            RuleFor(x => x.CountryId)
                .GreaterThan(0).WithMessage("El país es requerido");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("El departamento es requerido");

            RuleFor(x => x.MunicipalityId)
                .GreaterThan(0).WithMessage("El municipio es requerido");
        }
    }

    public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es requerido")
                .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("El teléfono es requerido")
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Formato de teléfono inválido")
                .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("La dirección es requerida")
                .MaximumLength(500).WithMessage("La dirección no puede exceder 500 caracteres");

            RuleFor(x => x.CountryId)
                .GreaterThan(0).WithMessage("El país es requerido");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("El departamento es requerido");

            RuleFor(x => x.MunicipalityId)
                .GreaterThan(0).WithMessage("El municipio es requerido");
        }
    }
}