using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess.DTO;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.DataAccess.Repositories
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly CompanyDbContext _dbContext;
        public EmployeeRepository(CompanyDbContext dbContext) => _dbContext = dbContext;

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _dbContext.Database
              .SqlQuery<Employee>("EXEC GetEmployees")
              .ToListAsync();
        }

        public async Task<List<Employee>> GetSortedAsync(string sortColumn, string sortDirection)
        {
            var sql = "EXEC GetEmployeesSorted @SortColumn, @SortDirection";
            var p = new[]
            {
                new SqlParameter("@SortColumn", sortColumn),
                new SqlParameter("@SortDirection", sortDirection)
            };
            return await _dbContext.Database
              .SqlQuery<Employee>(sql, p)
              .ToListAsync();
        }
        public async Task<List<Employee>> GetFilteredAsync(EmployeeFilterDTO filter)
        {
            var sql = "EXEC GetEmployeesFiltered @StatusIds, @DepIds, @PostIds, @LastName";
            var p = new[]
            {
                filter.StatusIds.ToDataTable().AsStructured("@StatusIds", "IntList"),
                filter.DepartmentIds.ToDataTable().AsStructured("@DepIds", "IntList"),
                filter.PostIds.ToDataTable().AsStructured("@PostIds", "IntList"),
                new SqlParameter("@LastName", SqlDbType.NVarChar, 100)
                {
                  Value = string.IsNullOrWhiteSpace(filter.LastName)
                            ? DBNull.Value
                            : (object)filter.LastName
                }
            };
            return await _dbContext.Database
              .SqlQuery<Employee>(sql, p)
              .ToListAsync();
        }

    }
}
