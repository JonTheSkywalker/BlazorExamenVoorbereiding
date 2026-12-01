using System.ComponentModel.DataAnnotations;

namespace BlazorExamenVoorbereiding.Models.Accounts
{
    public class User
    {
        public Guid Id { get; set; } = Guid.Empty;
        public Guid RoleId { get; set; } = Guid.Empty;
        public bool IsActive { get; set; } = false;
        [MaxLength(30)]
        public string Email { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Password { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Today;

        //Relationship

        public Role Role { get; set; }
        public IsUser2FA IsUser2FA { get; set; }
        public ICollection<_2FA> _2FAs { get; set; }
        public ICollection<PasswordHistory> PasswordHistories { get; set; }
    }
}
