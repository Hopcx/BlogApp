using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Comments.Commands.AddComment
{
    public class AddCommentValidator : AbstractValidator<AddCommentCommand>
    {
        public AddCommentValidator()
        {
            RuleFor(x => x.PostId)
                .NotEmpty().WithMessage("PostId không được để trống");

            RuleFor(x => x.AuthorId)
                .NotEmpty().WithMessage("AuthorId không được để trống");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Nội dung bình luận không được để trống")
                .MaximumLength(2000).WithMessage("Bình luận tối đa 2000 ký tự");
        }
    }
}
