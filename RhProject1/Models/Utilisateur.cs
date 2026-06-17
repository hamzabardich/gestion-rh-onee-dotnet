using Microsoft.AspNetCore.Identity;
 using System.Net;
namespace RhProject1.Models
{
    public class Utilisateur : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = null;
        public string? LastName { get; set; } 
        public DateTime? DateOfBirth { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool isActive { get; set; }

        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }

        //  property for one-to-many relationship with Address
        public virtual List<Address>? Addresses { get; set; }
    }
}
