using System.ComponentModel.DataAnnotations;

namespace BlazorExamenVoorbereiding.Models.Accounts
{
    public class Role
    {
        public Guid Id { get; set; } = Guid.Empty;
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        //Relationship
        public ICollection<User> Users { get; set; }

    }
}
