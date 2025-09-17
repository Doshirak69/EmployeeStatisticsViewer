using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess;
using EmployeeStatsViewer.DataAccess.DTO;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using EmployeeStatsViewer.UI.ViewModels;
using EmployeeStatsViewer.Services.InterfacesServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.Services
{
    public class EmployeeService:IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository) => _repository = repository;

        public async Task<List<EmployeeViewModel>> GetAllAsync()
        {
            List<Employee> domains = await _repository.GetAllAsync();

            return domains.Select(d => d.ToEmployeeViewModel()).ToList();
        }

        public async Task<List<EmployeeViewModel>> GetSortedAsync(string column, SortDirection dir)
        {
            if (string.IsNullOrWhiteSpace(column))
                throw new ArgumentException("Имя колонки для сортировки не может быть пустым", nameof(column));
           
            var dirStr = dir == SortDirection.Ascending ? "ASC" : "DESC";

            List<Employee> domains = await _repository.GetSortedAsync(column, dirStr);

            return domains.Select(d => d.ToEmployeeViewModel()).ToList();
        }

        public async Task<List<EmployeeViewModel>> GetByFilterAsync(EmployeeFilterDTO filter)
        {
            if (filter == null)
                throw new ArgumentNullException(nameof(filter));

            if (filter.LastNameSort != SortDirection.Ascending &&
                filter.LastNameSort != SortDirection.Descending)
                throw new ArgumentException("Некорректное направление сортировки фамилии");
           
            List<Employee> domains = await _repository.GetFilteredAsync(filter);

            return domains.Select(d => d.ToEmployeeViewModel()).ToList();
        }

    }
}
