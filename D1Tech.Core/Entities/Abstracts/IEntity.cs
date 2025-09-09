using System.ComponentModel.DataAnnotations.Schema;


namespace D1Tech.Core.Entities.Abstracts
{
    public interface IEntity
    {
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsDeleted { get; set; }

        [NotMapped]
        public bool ForceDelete { get; set; }
    }
}
