using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<List<Employee>> GetSortedAsync(string sortColumn, string sortDirection);
        Task<List<Employee>> GetFilteredAsync(EmployeeFilterDTO filter);

    }
}
