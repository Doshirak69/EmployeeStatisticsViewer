using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.UI.ViewModels;

namespace EmployeeStatsViewer.DataAccess
{
    public static class Mapper
    {
        public static DepartmentViewModel ToDepartmentViewModel(this Department d) => new DepartmentViewModel()
        {
            Id = d.Id,
            Name = d.Name
        };

        public static PostViewModel ToPostViewModel(this Post p) => new PostViewModel()
        {
            Id = p.Id,
            Name = p.Name
        };
        public static StatusViewModel ToStatusViewModel(this Status s) => new StatusViewModel()
        {
            Id = s.Id,
            Name = s.Name
        };
        public static EmployeeViewModel ToEmployeeViewModel(this Employee e) => new EmployeeViewModel()
        {
            Id = e.Id,
            FullName = e.FullName,
            StatusName = e.StatusName,
            PostName = e.PostName,
            DepartmentName = e.DepartmentName,
            DateEmploy = e.DateEmploy,
            DateUneploy = e.DateUneploy

        };
        public static Employee ToEmployeeModel(this EmployeeViewModel e) => new Employee()
        {
            Id = e.Id,
            FullName = e.FullName,
            StatusName = e.StatusName,
            PostName = e.PostName,
            DepartmentName = e.DepartmentName,
            DateEmploy = e.DateEmploy,
            DateUneploy = e.DateUneploy

        };
        public static EmployeeStatistic ToEmployeeStatistic(this EmployeeStatisticViewModel es) => new EmployeeStatistic
        {
            EventDate = es.EventDate,
            CountEmpl = es.CountEmpl
        };
        public static EmployeeStatisticViewModel ToEmployeesStatEventDayViewModel(this EmployeeStatistic es) => new EmployeeStatisticViewModel
        {
            EventDate = es.EventDate,
            CountEmpl = es.CountEmpl
        };
    }
}
