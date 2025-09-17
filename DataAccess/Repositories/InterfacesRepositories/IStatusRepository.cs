using EmployeeStatsViewer.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories
{
    public interface IStatusRepository
    {
        Task<List<Status>> GetAllAsync();
    }
}
