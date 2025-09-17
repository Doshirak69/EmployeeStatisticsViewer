using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories
{
    public class EmployeeStatisticRepository: IEmployeeStatisticRepository
    {
        private readonly CompanyDbContext _dbContext;
        public EmployeeStatisticRepository(CompanyDbContext dbContext) => _dbContext = dbContext;

        public async Task<List<EmployeeStatistic>> GetEmployStatsAsync(int statusId, DateTime from, DateTime to)
        {
            var sql = "EXEC GetEmployeeEmployStats @StatusId, @StartDate, @EndDate";
            var p = new[]
            {
                new SqlParameter("@StatusId", SqlDbType.Int)    { Value = statusId },
                new SqlParameter("@StartDate", SqlDbType.Date)  { Value = from.Date },
                new SqlParameter("@EndDate",   SqlDbType.Date)  { Value = to.Date }
            };
            return await _dbContext.Database
              .SqlQuery<EmployeeStatistic>(sql, p)
              .ToListAsync();
        }

        public async Task<List<EmployeeStatistic>> GetUneployStatsAsync(int statusId, DateTime from, DateTime to)
        {
            var sql = "EXEC GetEmployeeUneployStats @StatusId, @StartDate, @EndDate";
            var p = new[]
            {
                new SqlParameter("@StatusId", SqlDbType.Int)    { Value = statusId },
                new SqlParameter("@StartDate", SqlDbType.Date)  { Value = from.Date },
                new SqlParameter("@EndDate",   SqlDbType.Date)  { Value = to.Date }

            };
            return await _dbContext.Database
              .SqlQuery<EmployeeStatistic>(sql, p)
              .ToListAsync();
        }
    }

}

