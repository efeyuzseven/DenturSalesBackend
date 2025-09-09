using D1Tech.Core.Entities.Abstracts;

namespace D1Tech.Dentur.Entities.DTOs.Ability
{
    public class UpdateAbilityDto : IDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
