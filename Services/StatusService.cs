using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using EmployeeStatsViewer.UI.ViewModels;
using EmployeeStatsViewer.Services.InterfacesServices;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.Services
{
    public class StatusService: IStatusService
    {
        private readonly IStatusRepository _repository;

        public StatusService(IStatusRepository repository) => _repository = repository;

        public async Task<List<StatusViewModel>> GetAllAsync()
        {
            List<Status> domains = await _repository.GetAllAsync();
            return domains.Select(d => d.ToStatusViewModel()).ToList();
        }
    }
}
