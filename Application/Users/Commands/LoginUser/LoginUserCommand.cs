using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using LoginRegisterSystem.Application.Common.Interfaces;
using LoginRegisterSystem.Application.Users.Dtos;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace LoginRegisterSystem.Application.Users.Commands.LoginUser
{
    public record LoginUserCommand : IRequest<TokenDto>
    {
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }

    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(v => v.Username)
                .NotEmpty().WithMessage("El nombre de usuario es obligatorio.");

            RuleFor(v => v.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.");
        }
    }

    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, TokenDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenProvider _jwtTokenProvider;

        public LoginUserCommandHandler(
            IApplicationDbContext context, 
            IPasswordHasher passwordHasher, 
            IJwtTokenProvider jwtTokenProvider)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtTokenProvider = jwtTokenProvider;
        }

        public async Task<TokenDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            // Buscar usuario (por username o correo)
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == request.Username.ToLower() || u.Email.ToLower() == request.Username.ToLower(), cancellationToken);

            if (user == null)
            {
                throw new ValidationException(new[] { 
                    new FluentValidation.Results.ValidationFailure("Username", "Nombre de usuario o contraseña incorrectos.") 
                });
            }

            if (!user.IsActive)
            {
                throw new ValidationException(new[] { 
                    new FluentValidation.Results.ValidationFailure("Username", "Esta cuenta de usuario ha sido desactivada.") 
                });
            }

            // Verificar contraseña
            var isPasswordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash, user.Salt);
            if (!isPasswordValid)
            {
                throw new ValidationException(new[] { 
                    new FluentValidation.Results.ValidationFailure("Username", "Nombre de usuario o contraseña incorrectos.") 
                });
            }

            // Generar token JWT
            var token = _jwtTokenProvider.GenerateToken(user);

            return new TokenDto
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role
            };
        }
    }
}
