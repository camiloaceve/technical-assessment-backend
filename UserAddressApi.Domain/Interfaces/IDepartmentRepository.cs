using System.Collections.Generic;
using System.Threading.Tasks;
using UserAddressApi.Domain.Entities;

namespace UserAddressApi.Domain.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Department>> GetByCountryIdAsync(int countryId);
    }
}