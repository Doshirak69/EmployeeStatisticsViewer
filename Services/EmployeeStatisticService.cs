using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using EmployeeStatsViewer.UI.ViewModels;
using EmployeeStatsViewer.Services.InterfacesServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.Services
{
    public class EmployeeStatisticService:IEmployeeStatisticService
    {
        private readonly IEmployeeStatisticRepository _repository;

        public EmployeeStatisticService(IEmployeeStatisticRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<EmployeeStatisticViewModel>> GetEmployStatsAsync(
            int statusId, DateTime from, DateTime to)
        {
            ValidateDates(from, to);

            List<EmployeeStatistic> domain = await _repository.GetEmployStatsAsync(statusId, from, to);

            var vmList = domain.Select(emp => emp.ToEmployeesStatEventDayViewModel()).ToList();

            return FillMissingDates(vmList, from.Date, to.Date);
        }
        public async Task<List<EmployeeStatisticViewModel>> GetUneployStatsAsync(
           int statusId, DateTime from, DateTime to)
        {
            ValidateDates(from, to);

            List<EmployeeStatistic> domain = await _repository.GetUneployStatsAsync(statusId, from, to);

            var vmList = domain.Select(emp => emp.ToEmployeesStatEventDayViewModel()).ToList();

            return FillMissingDates(vmList, from.Date, to.Date);
        }
        private void ValidateDates(DateTime from, DateTime to)
        {
            if (from.Date > to.Date)
                throw new ArgumentException("Дата начала не может быть позже даты окончания");
        }

        private List<EmployeeStatisticViewModel> FillMissingDates(
            List<EmployeeStatisticViewModel> source, DateTime from, DateTime to)
        {
            var result = new List<EmployeeStatisticViewModel>();
            var lookup = source.ToDictionary(x => x.EventDate, x => x.CountEmpl);

            for (var d = from; d <= to; d = d.AddDays(1))
            {
                lookup.TryGetValue(d, out var count);
                result.Add(new EmployeeStatisticViewModel
                {
                    EventDate = d,
                    CountEmpl = count
                });
            }
            return result;
        }

    }
}
