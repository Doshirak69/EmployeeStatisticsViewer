using EmployeeStatsViewer.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories
{
    public interface IEmployeeStatisticRepository
    {
        Task<List<EmployeeStatistic>> GetEmployStatsAsync(int statusId, DateTime from, DateTime to);
        Task<List<EmployeeStatistic>> GetUneployStatsAsync(int statusId, DateTime from, DateTime to);
    }
}
