using BlogApp.Domain.Common;
using BlogApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Interfaces
{
    public interface IProjectRepository : IBaseRepository<Project>
    {
        Task<IEnumerable<Project>> GetFeaturedAsync(CancellationToken ct = default);
        Task<IEnumerable<Project>> GetAllOrderedAsync(CancellationToken ct = default);
    }
}
