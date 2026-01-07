using Microsoft.EntityFrameworkCore;
using UserAddressApi.Domain.Entities;
using UserAddressApi.Domain.Interfaces;
using UserAddressApi.Infrastructure.Data;

namespace UserAddressApi.Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments.Include(d => d.Country).ToListAsync();
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .Include(d => d.Country)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Departments.AnyAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Department>> GetByCountryIdAsync(int countryId)
        {
            return await _context.Departments
                .Where(d => d.CountryId == countryId)
                .ToListAsync();
        }
    }
}