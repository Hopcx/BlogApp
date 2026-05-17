using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Common.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> UploadAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            CancellationToken ct = default);

        Task DeleteAsync(string fileUrl, CancellationToken ct = default);
    }
}
