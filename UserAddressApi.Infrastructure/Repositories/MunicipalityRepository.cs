using Microsoft.EntityFrameworkCore;
using UserAddressApi.Domain.Entities;
using UserAddressApi.Domain.Interfaces;
using UserAddressApi.Infrastructure.Data;

namespace UserAddressApi.Infrastructure.Repositories
{
    public class MunicipalityRepository : IMunicipalityRepository
    {
        private readonly ApplicationDbContext _context;

        public MunicipalityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Municipality>> GetAllAsync()
        {
            return await _context.Municipalities
                .Include(m => m.Department)
                .ThenInclude(d => d.Country)
                .ToListAsync();
        }

        public async Task<Municipality?> GetByIdAsync(int id)
        {
            return await _context.Municipalities
                .Include(m => m.Department)
                .ThenInclude(d => d.Country)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Municipalities.AnyAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Municipality>> GetByDepartmentIdAsync(int departmentId)
        {
            return await _context.Municipalities
                .Where(m => m.DepartmentId == departmentId)
                .ToListAsync();
        }
    }
}