using BlogApp.Domain.Common;
using BlogApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Interfaces
{
    public interface ICertificationRepository : IBaseRepository<Certification>
    {
        Task<IEnumerable<Certification>> GetAllOrderedAsync(CancellationToken ct = default);
    }
}
