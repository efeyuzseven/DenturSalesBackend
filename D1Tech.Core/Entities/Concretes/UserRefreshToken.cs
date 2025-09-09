using D1Tech.Core.Entities.Abstracts;
using System.ComponentModel.DataAnnotations.Schema;

namespace D1Tech.Core.Entities.Concretes
{
    public class UserRefreshToken : IEntity
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Code { get; set; }
        public DateTime Expiration { get; set; }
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
