using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Commands.CreatePost
{
    public class CreatePostValidator : AbstractValidator<CreatePostCommand>
    {
        public CreatePostValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Tiêu đề không được để trống")
                .MaximumLength(500).WithMessage("Tiêu đề tối đa 500 ký tự");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Nội dung không được để trống");

            RuleFor(x => x.AuthorId)
                .NotEmpty().WithMessage("AuthorId không được để trống");

            RuleFor(x => x.Status)
                .Must(s => s == "Draft" || s == "Published")
                .WithMessage("Status chỉ được là 'Draft' hoặc 'Published'");
        }
    }
}
