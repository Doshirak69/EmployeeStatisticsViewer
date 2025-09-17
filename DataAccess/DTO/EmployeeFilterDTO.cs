using System.Collections.Generic;

namespace EmployeeStatsViewer.DataAccess.DTO
{
    public class EmployeeFilterDTO
    {
        public List<int> DepartmentIds { get; set; } = new List<int>();
        public List<int> PostIds { get; set; } = new List<int>();
        public List<int> StatusIds { get; set; } = new List<int>();
        public string LastName { get; set; }
        public SortDirection LastNameSort { get; set; } = SortDirection.Ascending;
    }
    public enum SortDirection
    {
        Ascending,
        Descending
    }
}
