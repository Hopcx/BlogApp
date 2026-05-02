using BlogApp.Application.Users.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Users.Commands.RegisterUser
{
    public record RegisterUserCommand(
    string Username,
    string Email,
    string Password,
    string? DisplayName
) : IRequest<UserDto>;
}
