using EmployeeStatsViewer.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.Services.InterfacesServices
{
    public interface IEmployeeStatisticService
    {
        Task<List<EmployeeStatisticViewModel>> GetEmployStatsAsync(int statusId, DateTime from, DateTime to);
        Task<List<EmployeeStatisticViewModel>> GetUneployStatsAsync(int statusId, DateTime from, DateTime to);
    }
}
