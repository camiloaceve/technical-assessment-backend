using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using UserAddressApi.Application.Features.Users.Dtos;
using UserAddressApi.Domain.Interfaces;

namespace UserAddressApi.Application.Features.Users.Queries
{
    public class GetUserByIdQuery : IRequest<UserDto?>
    {
        public Guid Id { get; }

        public GetUserByIdQuery(Guid id)
        {
            Id = id;
        }
    }

    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly IUserRepository _userRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMunicipalityRepository _municipalityRepository;

        public GetUserByIdQueryHandler(
            IUserRepository userRepository,
            ICountryRepository countryRepository,
            IDepartmentRepository departmentRepository,
            IMunicipalityRepository municipalityRepository)
        {
            _userRepository = userRepository;
            _countryRepository = countryRepository;
            _departmentRepository = departmentRepository;
            _municipalityRepository = municipalityRepository;
        }

        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
                return null;

            var country = await _countryRepository.GetByIdAsync(user.CountryId);
            var department = await _departmentRepository.GetByIdAsync(user.DepartmentId);
            var municipality = await _municipalityRepository.GetByIdAsync(user.MunicipalityId);

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Phone = user.Phone,
                Address = user.Address,
                CountryId = user.CountryId,
                CountryName = country?.Name ?? string.Empty,
                DepartmentId = user.DepartmentId,
                DepartmentName = department?.Name ?? string.Empty,
                MunicipalityId = user.MunicipalityId,
                MunicipalityName = municipality?.Name ?? string.Empty,
                CreatedAt = user.CreatedAt
            };
        }
    }
}