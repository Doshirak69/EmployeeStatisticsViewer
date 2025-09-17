using EmployeeStatsViewer.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories
{
    public interface IPostRepository
    {
        Task<List<Post>> GetAllAsync();
    }
}
