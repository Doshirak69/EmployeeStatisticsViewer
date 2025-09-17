using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using EmployeeStatsViewer.Services.InterfacesServices;

namespace EmployeeStatsViewer.UI.FromServices
{
    public class FormDependencies
    {
        public IDepartmentRepository DepartmentRepository { get; }
        public IEmployeeRepository EmployeeRepository { get; }
        public IEmployeeStatisticRepository EmployeeStatisticRepository { get; }
        public IPostRepository PostRepository { get; }
        public IStatusRepository StatusRepository { get; }

        public IDepartmentService DepartmentService { get; }
        public IEmployeeService EmployeeService { get; }
        public IEmployeeStatisticService EmployeeStatisticService { get; }
        public IPostService PostService { get; }
        public IStatusService StatusService {get;}

        public FormDependencies(
            IDepartmentRepository departmentRepository,
            IEmployeeRepository employeeRepository,
            IEmployeeStatisticRepository employeeStatisticRepository,
            IPostRepository postRepository,
            IStatusRepository statusRepository,
            IDepartmentService departmentService,
            IEmployeeService employeeService,
            IEmployeeStatisticService employeeStatisticService,
            IPostService postService,
            IStatusService statusService
            )
        {
            DepartmentRepository = departmentRepository;
            EmployeeRepository = employeeRepository;
            EmployeeStatisticRepository = employeeStatisticRepository;
            PostRepository = postRepository;
            StatusRepository = statusRepository;
            DepartmentService = departmentService;
            EmployeeStatisticService = employeeStatisticService;
            EmployeeService = employeeService;
            PostService = postService;
            StatusService = statusService;
        }
    }
}
