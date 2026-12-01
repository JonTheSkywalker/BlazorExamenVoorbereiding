namespace BlazorExamenVoorbereiding.Models.Accounts
{
    public class IsUser2FA
    {
        public Guid Id { get; set; } = Guid.Empty;
        public Guid UserId { get; set; } = Guid.Empty;
        public bool IsActive { get; set; } = false;

        //Relationship

        public User User { get; set; }
    }
}
