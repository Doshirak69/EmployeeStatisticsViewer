using EmployeeStatsViewer.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAllAsync();
    }
}
