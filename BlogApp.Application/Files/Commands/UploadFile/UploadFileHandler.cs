using BlogApp.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Files.Commands.UploadFile
{
    public class UploadFileHandler : IRequestHandler<UploadFileCommand, UploadFileResult>
    {
        private readonly IFileStorageService _storage;

        public UploadFileHandler(IFileStorageService storage)
        {
            _storage = storage;
        }

        public async Task<UploadFileResult> Handle(
            UploadFileCommand request,
            CancellationToken ct)
        {
            var url = await _storage.UploadAsync(
                request.FileStream,
                request.FileName,
                request.ContentType,
                ct);

            return new UploadFileResult
            {
                Url = url,
                FileName = request.FileName,
                Size = request.FileStream.Length
            };
        }
    }
}
