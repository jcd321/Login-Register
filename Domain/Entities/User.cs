using LoginRegisterSystem.Domain.Common;

namespace LoginRegisterSystem.Domain.Entities
{
    public class User : AuditableEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // e.g. "Administrator", "User"
        public bool IsActive { get; set; } = true;
    }
}
