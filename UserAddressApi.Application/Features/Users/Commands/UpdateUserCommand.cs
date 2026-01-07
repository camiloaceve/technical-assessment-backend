using FluentValidation;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using UserAddressApi.Application.Features.Users.Dtos;
using UserAddressApi.Domain.Interfaces;

namespace UserAddressApi.Application.Features.Users.Commands
{
    public class UpdateUserCommand : IRequest
    {
        public Guid Id { get; }
        public UpdateUserDto UserDto { get; }

        public UpdateUserCommand(Guid id, UpdateUserDto userDto)
        {
            Id = id;
            UserDto = userDto;
        }
    }

    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMunicipalityRepository _municipalityRepository;
        private readonly IValidator<UpdateUserDto> _validator;

        public UpdateUserCommandHandler(
            IUserRepository userRepository,
            ICountryRepository countryRepository,
            IDepartmentRepository departmentRepository,
            IMunicipalityRepository municipalityRepository,
            IValidator<UpdateUserDto> validator)
        {
            _userRepository = userRepository;
            _countryRepository = countryRepository;
            _departmentRepository = departmentRepository;
            _municipalityRepository = municipalityRepository;
            _validator = validator;
        }

        public async Task Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            // Validar DTO
            var validationResult = await _validator.ValidateAsync(request.UserDto, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            // Validar que exista el usuario
            var existingUser = await _userRepository.GetByIdAsync(request.Id);
            if (existingUser == null)
                throw new ArgumentException($"El usuario con ID {request.Id} no existe");

            // Validar referencias
            var countryExists = await _countryRepository.ExistsAsync(request.UserDto.CountryId);
            if (!countryExists)
                throw new ArgumentException($"El país con ID {request.UserDto.CountryId} no existe");

            var departmentExists = await _departmentRepository.ExistsAsync(request.UserDto.DepartmentId);
            if (!departmentExists)
                throw new ArgumentException($"El departamento con ID {request.UserDto.DepartmentId} no existe");

            var municipalityExists = await _municipalityRepository.ExistsAsync(request.UserDto.MunicipalityId);
            if (!municipalityExists)
                throw new ArgumentException($"El municipio con ID {request.UserDto.MunicipalityId} no existe");

            // Actualizar usuario
            existingUser.Update(
                request.UserDto.Name,
                request.UserDto.Phone,
                request.UserDto.Address,
                request.UserDto.CountryId,
                request.UserDto.DepartmentId,
                request.UserDto.MunicipalityId
            );

            await _userRepository.UpdateAsync(existingUser);
        }
    }
}