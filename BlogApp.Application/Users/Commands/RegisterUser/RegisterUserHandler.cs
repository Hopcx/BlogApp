using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Users.DTOs;
using BlogApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Users.Commands.RegisterUser
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, UserDto>
    {
        private readonly IUnitOfWork _uow;

        public RegisterUserHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<UserDto> Handle(RegisterUserCommand request, CancellationToken ct)
        {
            if (await _uow.Users.EmailExistsAsync(request.Email, ct))
                throw new Exception("Email already exists.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                DisplayName = request.DisplayName,
                Role = "User"
            };

            await _uow.Users.AddAsync(user, ct);
            await _uow.SaveChangesAsync(ct);

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Role = user.Role
            };
        }
    }
}
