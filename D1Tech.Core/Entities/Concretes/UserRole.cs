using D1Tech.Core.Entities.Abstracts;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace D1Tech.Core.Entities.Concretes
{
    public class UserRole : IdentityRole, IEntity
    {        
        [NotMapped]
        public string CreatedBy { get; set; }  
        [NotMapped]
        public string ModifiedBy { get; set; }
        [NotMapped]
        public DateTime CreatedDate { get; set; }
        [NotMapped]
        public DateTime ModifiedDate { get; set; }
        [NotMapped]
        public bool IsDeleted { get; set; }

        [NotMapped]
        public bool ForceDelete { get; set; }
    }
    
}
