using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories
{
    public class PostRepository: IPostRepository
    {
        private readonly CompanyDbContext _dbContext;
        public PostRepository(CompanyDbContext dbContext) => _dbContext = dbContext;

        public async Task<List<Post>> GetAllAsync()
        {
            return await _dbContext.Database
              .SqlQuery<Post>("EXEC GetPosts")
              .ToListAsync();
        }
    }
}
