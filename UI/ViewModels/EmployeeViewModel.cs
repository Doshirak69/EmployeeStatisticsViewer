using System;

namespace EmployeeStatsViewer.UI.ViewModels
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string StatusName { get; set; }
        public string DepartmentName { get; set; }
        public string PostName { get; set; }
        public DateTime DateEmploy { get; set; }
        public DateTime? DateUneploy { get; set; }
    }
}
