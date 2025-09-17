using EmployeeStatsViewer.UI.ViewModels.InterfacesViewModels;

namespace EmployeeStatsViewer.UI.ViewModels
{
    public class PostViewModel: IFilterableItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
