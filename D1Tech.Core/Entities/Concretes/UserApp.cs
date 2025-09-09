using D1Tech.Core.Entities.Abstracts;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
namespace D1Tech.Core.Entities.Concretes
{
    public class UserApp : IdentityUser, IEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public UserApp? CreatedUser { get; set; }
        public string? ModifiedBy { get; set; }
        public UserApp? ModifiedUser { get; set; }
        public ICollection<UserApp> CreatedUsers { get; set; }
        public ICollection<UserApp> ModifiedUsers { get; set; }
        public bool IsDeleted { get; set; }

        [NotMapped]
        public bool ForceDelete { get; set; }
    }
}
