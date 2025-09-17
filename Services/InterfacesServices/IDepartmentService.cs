using EmployeeStatsViewer.UI.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.Services.InterfacesServices
{
    public interface IDepartmentService
    {
        Task<List<DepartmentViewModel>> GetAllAsync();
    }
}
