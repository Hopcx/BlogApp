using BlogApp.Domain.Common;
using BlogApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Interfaces
{
    public interface IExperienceRepository : IBaseRepository<Experience>
    {
        Task<IEnumerable<Experience>> GetAllOrderedAsync(CancellationToken ct = default);
    }
}
