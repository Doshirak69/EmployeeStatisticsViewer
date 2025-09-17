using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly CompanyDbContext _dbContext;
        public DepartmentRepository(CompanyDbContext dbContext) => _dbContext = dbContext;

        public async Task<List<Department>> GetAllAsync()
        {
            return await _dbContext.Database
                .SqlQuery<Department>("EXEC GetDepartments")
                .ToListAsync();
        }

    }
}
