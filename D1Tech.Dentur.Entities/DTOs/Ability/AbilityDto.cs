using D1Tech.Core.Entities.Abstracts;

namespace D1Tech.Dentur.Entities.DTOs.Ability
{
    public class AbilityDto : IDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
