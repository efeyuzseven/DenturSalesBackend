using D1Tech.Dentur.Entities.Abstracts;

namespace D1Tech.Dentur.Entities.Concretes
{
    public class Ability : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

}
