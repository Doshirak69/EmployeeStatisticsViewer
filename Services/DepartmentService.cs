using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using EmployeeStatsViewer.UI.ViewModels;
using EmployeeStatsViewer.Services.InterfacesServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.Services
{
    public class DepartmentService: IDepartmentService
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentService(IDepartmentRepository repository) => _repository = repository;

        public async Task<List<DepartmentViewModel>> GetAllAsync()
        {
            List<Department> domains = await _repository.GetAllAsync();            
            return domains.Select(d => d.ToDepartmentViewModel()).ToList();
        }
    }
}
