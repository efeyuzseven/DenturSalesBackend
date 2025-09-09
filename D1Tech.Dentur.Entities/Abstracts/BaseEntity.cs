using D1Tech.Core.Entities.Abstracts;
using D1Tech.Core.Entities.Concretes;
using System.ComponentModel.DataAnnotations.Schema;


namespace D1Tech.Dentur.Entities.Abstracts
{
    public abstract class BaseEntity : IEntity
    {
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public UserApp? CreatedUser { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }

        [ForeignKey(nameof(ModifiedBy))]
        public UserApp? ModifiedUser { get; set; }
        public bool IsDeleted { get; set; }

        [NotMapped]
        public bool ForceDelete { get; set; } = false;
    }
}
