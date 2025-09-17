using EmployeeStatsViewer.Domain.Models;
using EmployeeStatsViewer.DataAccess;
using EmployeeStatsViewer.DataAccess.Repositories.InterfacesRepositories;
using EmployeeStatsViewer.Services.InterfacesServices;
using EmployeeStatsViewer.UI.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeStatsViewer.Services
{
    public class PostService: IPostService
    {
        private readonly IPostRepository _repository;

        public PostService(IPostRepository repository) => _repository = repository;

        public async Task<List<PostViewModel>> GetAllAsync()
        {
            List<Post> domains = await _repository.GetAllAsync();
            return domains.Select(d => d.ToPostViewModel()).ToList();
        }
    }
}
