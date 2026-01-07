using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UserAddressApi.Application.Features.Users.Dtos;
using UserAddressApi.Domain.Interfaces;

namespace UserAddressApi.Application.Features.Users.Queries
{
    public class GetAllUsersQuery : IRequest<IEnumerable<UserDto>>
    {
    }

    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMunicipalityRepository _municipalityRepository;

        public GetAllUsersQueryHandler(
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

        public async Task<IEnumerable<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAllAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var country = await _countryRepository.GetByIdAsync(user.CountryId);
                var department = await _departmentRepository.GetByIdAsync(user.DepartmentId);
                var municipality = await _municipalityRepository.GetByIdAsync(user.MunicipalityId);

                userDtos.Add(new UserDto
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
                });
            }

            return userDtos;
        }
    }
}