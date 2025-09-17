using EmployeeStatsViewer.DataAccess.DTO;
using EmployeeStatsViewer.UI.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.Services.InterfacesServices
{
    public interface IEmployeeService
    {
        Task<List<EmployeeViewModel>> GetAllAsync();
        Task<List<EmployeeViewModel>> GetSortedAsync(string column, SortDirection dir);
        Task<List<EmployeeViewModel>> GetByFilterAsync(EmployeeFilterDTO filter);

    }
}
