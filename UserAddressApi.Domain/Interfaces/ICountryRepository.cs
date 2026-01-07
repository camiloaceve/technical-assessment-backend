using System.Collections.Generic;
using System.Threading.Tasks;
using UserAddressApi.Domain.Entities;

namespace UserAddressApi.Domain.Interfaces
{
    public interface ICountryRepository
    {
        Task<IEnumerable<Country>> GetAllAsync();
        Task<Country?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}