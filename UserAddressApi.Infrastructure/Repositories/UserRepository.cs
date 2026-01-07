using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using UserAddressApi.Domain.Entities;
using UserAddressApi.Domain.Interfaces;
using UserAddressApi.Infrastructure.Data;

namespace UserAddressApi.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public UserRepository(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<User> AddAsync(User user)
        {
            using var connection = new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var parameters = new DynamicParameters();
            parameters.Add("p_name", user.Name);
            parameters.Add("p_phone", user.Phone);
            parameters.Add("p_address", user.Address);
            parameters.Add("p_country_id", user.CountryId);
            parameters.Add("p_department_id", user.DepartmentId);
            parameters.Add("p_municipality_id", user.MunicipalityId);
            parameters.Add("p_user_id", dbType: DbType.Guid, direction: ParameterDirection.InputOutput);

            await connection.ExecuteAsync("sp_create_user", parameters,
                commandType: CommandType.StoredProcedure);

            //user.Id = parameters.Get<Guid>("p_user_id");
            return user;
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            using var connection = new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var parameters = new { p_id = id };
            var result = await connection.QueryFirstOrDefaultAsync<UserDto>(
                "SELECT * FROM sp_get_user_by_id(@p_id)",
                parameters);

            if (result == null)
                return null;

            return MapToUser(result);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            using var connection = new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var results = await connection.QueryAsync<UserDto>(
                "SELECT * FROM sp_get_all_users()");

            var users = new List<User>();
            foreach (var result in results)
            {
                users.Add(MapToUser(result));
            }

            return users;
        }

        public async Task UpdateAsync(User user)
        {
            using var connection = new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var parameters = new
            {
                p_id = user.Id,
                p_name = user.Name,
                p_phone = user.Phone,
                p_address = user.Address,
                p_country_id = user.CountryId,
                p_department_id = user.DepartmentId,
                p_municipality_id = user.MunicipalityId
            };

            await connection.ExecuteAsync("sp_update_user", parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task DeleteAsync(Guid id)
        {
            using var connection = new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var parameters = new { p_id = id };
            await connection.ExecuteAsync("sp_delete_user", parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Users.AnyAsync(u => u.Id == id);
        }

        private User MapToUser(UserDto dto)
        {
            return new User(
                dto.Name,
                dto.Phone,
                dto.Address,
                dto.CountryId,
                dto.DepartmentId,
                dto.MunicipalityId
            )
            {
                //Id = dto.Id,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt
            };
        }

        private class UserDto
        {
            [Column("Id")]
            public Guid Id { get; set; }

            [Column("Name")]
            public string Name { get; set; } = string.Empty;

            [Column("Phone")]
            public string Phone { get; set; } = string.Empty;

            [Column("Address")]
            public string Address { get; set; } = string.Empty;

            [Column("country_id")]
            public int CountryId { get; set; }

            [Column("country_name")]
            public string CountryName { get; set; } = string.Empty;

            [Column("department_id")]
            public int DepartmentId { get; set; }

            [Column("department_name")]
            public string DepartmentName { get; set; } = string.Empty;

            [Column("municipality_id")]
            public int MunicipalityId { get; set; }

            [Column("municipality_name")]
            public string MunicipalityName { get; set; } = string.Empty;

            [Column("created_at")]
            public DateTime CreatedAt { get; set; }

            [Column("updated_at")]
            public DateTime UpdatedAt { get; set; }
        }
    }
}