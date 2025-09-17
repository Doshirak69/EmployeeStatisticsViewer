using EmployeeStatsViewer.UI.ViewModels.InterfacesViewModels;

namespace EmployeeStatsViewer.UI.ViewModels
{
    public class StatusViewModel: IFilterableItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
