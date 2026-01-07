using FluentValidation;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using UserAddressApi.Application.Features.Users.Dtos;
using UserAddressApi.Domain.Interfaces;

namespace UserAddressApi.Application.Features.Users.Commands
{
    public class CreateUserCommand : IRequest<UserDto>
    {
        public CreateUserDto UserDto { get; }

        public CreateUserCommand(CreateUserDto userDto)
        {
            UserDto = userDto;
        }
    }

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMunicipalityRepository _municipalityRepository;
        private readonly IValidator<CreateUserDto> _validator;

        public CreateUserCommandHandler(
            IUserRepository userRepository,
            ICountryRepository countryRepository,
            IDepartmentRepository departmentRepository,
            IMunicipalityRepository municipalityRepository,
            IValidator<CreateUserDto> validator)
        {
            _userRepository = userRepository;
            _countryRepository = countryRepository;
            _departmentRepository = departmentRepository;
            _municipalityRepository = municipalityRepository;
            _validator = validator;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // Validar DTO
            var validationResult = await _validator.ValidateAsync(request.UserDto, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            // Validar que existan las referencias
            var countryExists = await _countryRepository.ExistsAsync(request.UserDto.CountryId);
            if (!countryExists)
                throw new ArgumentException($"El país con ID {request.UserDto.CountryId} no existe");

            var departmentExists = await _departmentRepository.ExistsAsync(request.UserDto.DepartmentId);
            if (!departmentExists)
                throw new ArgumentException($"El departamento con ID {request.UserDto.DepartmentId} no existe");

            var municipalityExists = await _municipalityRepository.ExistsAsync(request.UserDto.MunicipalityId);
            if (!municipalityExists)
                throw new ArgumentException($"El municipio con ID {request.UserDto.MunicipalityId} no existe");

            // Crear usuario
            var user = new Domain.Entities.User(
                request.UserDto.Name,
                request.UserDto.Phone,
                request.UserDto.Address,
                request.UserDto.CountryId,
                request.UserDto.DepartmentId,
                request.UserDto.MunicipalityId
            );

            var createdUser = await _userRepository.AddAsync(user);

            // Obtener datos relacionados
            var country = await _countryRepository.GetByIdAsync(createdUser.CountryId);
            var department = await _departmentRepository.GetByIdAsync(createdUser.DepartmentId);
            var municipality = await _municipalityRepository.GetByIdAsync(createdUser.MunicipalityId);

            return new UserDto
            {
                Id = createdUser.Id,
                Name = createdUser.Name,
                Phone = createdUser.Phone,
                Address = createdUser.Address,
                CountryId = createdUser.CountryId,
                CountryName = country?.Name ?? string.Empty,
                DepartmentId = createdUser.DepartmentId,
                DepartmentName = department?.Name ?? string.Empty,
                MunicipalityId = createdUser.MunicipalityId,
                MunicipalityName = municipality?.Name ?? string.Empty,
                CreatedAt = createdUser.CreatedAt
            };
        }
    }
}