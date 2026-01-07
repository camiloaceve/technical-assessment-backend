using System.Collections.Generic;
using System.Threading.Tasks;
using UserAddressApi.Domain.Entities;

namespace UserAddressApi.Domain.Interfaces
{
    public interface IMunicipalityRepository
    {
        Task<IEnumerable<Municipality>> GetAllAsync();
        Task<Municipality?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Municipality>> GetByDepartmentIdAsync(int departmentId);
    }
}