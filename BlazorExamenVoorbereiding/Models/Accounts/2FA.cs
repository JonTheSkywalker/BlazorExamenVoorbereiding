namespace BlazorExamenVoorbereiding.Models.Accounts
{
    public class _2FA
    {
        public Guid Id { get; set; } = Guid.Empty;
        public Guid UserId { get; set; } = Guid.Empty;
        public int Code { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = false;
            
        //Relationship
        public User User { get; set; }
    }
}
