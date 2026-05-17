using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Files.Commands.UploadFile
{
    public record UploadFileCommand(
    Stream FileStream,
    string FileName,
    string ContentType
) : IRequest<UploadFileResult>;

    public class UploadFileResult
    {
        public string Url { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long Size { get; set; }
    }
}
