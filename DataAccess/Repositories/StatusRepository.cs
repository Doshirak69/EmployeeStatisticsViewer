using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories
{
    public class StatusRepository: IStatusRepository
    {
        private readonly CompanyDbContext _dbContext;
        public StatusRepository(CompanyDbContext dbContext) => _dbContext = dbContext;

        public async Task<List<Status>> GetAllAsync()
        {
            return await _dbContext.Database
                .SqlQuery<Status>("EXEC GetStatus")
                .ToListAsync();
        }

    }
}
