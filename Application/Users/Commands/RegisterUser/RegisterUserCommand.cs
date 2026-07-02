using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using LoginRegisterSystem.Application.Common.Interfaces;
using LoginRegisterSystem.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace LoginRegisterSystem.Application.Users.Commands.RegisterUser
{
    public record RegisterUserCommand : IRequest<Guid>
    {
        public string Username { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string FullName { get; init; } = string.Empty;
        public string Role { get; init; } = "User"; // Default role
    }

    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(v => v.Username)
                .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
                .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres.")
                .MaximumLength(50).WithMessage("El nombre de usuario no puede exceder los 50 caracteres.");

            RuleFor(v => v.Email)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
                .EmailAddress().WithMessage("El formato del correo electrónico no es válido.");

            RuleFor(v => v.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");

            RuleFor(v => v.FullName)
                .NotEmpty().WithMessage("El nombre completo es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre completo no puede exceder los 100 caracteres.");

            RuleFor(v => v.Role)
                .NotEmpty().WithMessage("El rol es obligatorio.")
                .Must(role => role == "User" || role == "Administrator")
                .WithMessage("El rol debe ser 'User' o 'Administrator'.");
        }
    }

    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // Validar unicidad de username
            var usernameExists = await _context.Users
                .AnyAsync(u => u.Username.ToLower() == request.Username.ToLower(), cancellationToken);
            if (usernameExists)
            {
                throw new ValidationException(new[] { 
                    new FluentValidation.Results.ValidationFailure("Username", "El nombre de usuario ya está registrado.") 
                });
            }

            // Validar unicidad de email
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == request.Email.ToLower(), cancellationToken);
            if (emailExists)
            {
                throw new ValidationException(new[] { 
                    new FluentValidation.Results.ValidationFailure("Email", "El correo electrónico ya está registrado.") 
                });
            }

            // Encriptar contraseña
            var (hash, salt) = _passwordHasher.HashPassword(request.Password);

            // Crear entidad
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = hash,
                Salt = salt,
                FullName = request.FullName,
                Role = request.Role,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            return user.Id;
        }
    }
}
