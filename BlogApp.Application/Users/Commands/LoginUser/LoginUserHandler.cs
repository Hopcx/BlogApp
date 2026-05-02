using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Users.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Users.Commands.LoginUser
{
    public class LoginUserHandler : IRequestHandler<LoginUserCommand, AuthResponseDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IJwtService _jwt;

        public LoginUserHandler(IUnitOfWork uow, IJwtService jwt)
        {
            _uow = uow;
            _jwt = jwt;
        }

        public async Task<AuthResponseDto> Handle(LoginUserCommand request, CancellationToken ct)
        {
            var user = await _uow.Users.GetByEmailAsync(request.Email, ct)
                ?? throw new Exception("Invalid credentials.");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new Exception("Invalid credentials.");

            return new AuthResponseDto
            {
                Token = _jwt.GenerateToken(user),
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    Role = user.Role
                }
            };
        }
    }
}
