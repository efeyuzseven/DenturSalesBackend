
using D1Tech.Dentur.Entities.DTOs.Ability;
using D1Tech.Dentur.Service.Services.Abstracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace D1Tech.Dentur.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AbilityController : BaseController
    {
        private readonly IAbilityService _abilityService;
        private readonly ILogger<AbilityController> _logger;

        public AbilityController(IAbilityService abilityService, ILogger<AbilityController> logger)
        {
            _abilityService = abilityService;
            _logger = logger;
        }

        [Authorize(Roles = "SuperAdmin,Admin")]
        [HttpGet("all")]
        [SwaggerOperation(Summary = "Tüm yetenekleri getir", Description = "Sistemdeki tüm yetenekleri listeler")]
        [SwaggerResponse(200, "Yetenekler başarıyla getirildi", typeof(List<AbilityDto>))]
        [SwaggerResponse(500, "Yetenekler getirilirken bir hata oluştu")]
        public async Task<IActionResult> GetAllAbilitys()
        {
            _logger.LogInformation("GetAllAbilitys called. User: {User}, Roles: {Roles}",
                User.Identity.Name,
                string.Join(", ", User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)));

            return ActionResultInstance(await _abilityService.GetAllAsync());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "SuperAdmin, Admin")]
        [SwaggerOperation(Summary = "ID'ye göre yetenek getir", Description = "Belirtilen ID'ye sahip yeteneği getirir")]
        [SwaggerResponse(200, "Yetenek başarıyla getirildi", typeof(AbilityDto))]
        [SwaggerResponse(404, "Yetenek bulunamadı")]
        public async Task<IActionResult> GetAbilityWithId(int id)
        {
            return ActionResultInstance(await _abilityService.GetByIdAsync(id));

        }

        [HttpPost()]
        [Authorize(Roles = "SuperAdmin, Admin")]
        [SwaggerOperation(Summary = "Yeni yetenek ekle", Description = "Sisteme yeni bir yetenek ekler")]
        [SwaggerResponse(201, "Yetenek başarıyla eklendi", typeof(AbilityDto))]
        [SwaggerResponse(400, "Yetenek eklenirken bir hata oluştu")]
        public async Task<IActionResult> CreateAbilityDto(CreateAbilityDto ability)
        {

            return ActionResultInstance(await _abilityService.AddAsync(ability));

        }

        [HttpPut("{id}")]     
        [Authorize(Roles = "SuperAdmin, Admin")]
        [SwaggerOperation(Summary = "Yetenek güncelle", Description = "Belirtilen ID'ye sahip yeteneği günceller")]
        [SwaggerResponse(200, "Yetenek başarıyla güncellendi", typeof(AbilityDto))]
        [SwaggerResponse(404, "Güncellenecek yetenek bulunamadı")]
        public async Task<IActionResult> UpdateAbility(int id, UpdateAbilityDto ability)
        {
            return ActionResultInstance(await _abilityService.UpdateAsync(id, ability));

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin, Admin")]
        [SwaggerOperation(Summary = "Yetenek sil", Description = "Belirtilen ID'ye sahip yeteneği siler")]
        [SwaggerResponse(200, "Yetenek başarıyla silindi", typeof(AbilityDto))]
        [SwaggerResponse(404, "Silinecek yetenek bulunamadı")]
        [SwaggerResponse(400, "Yetenek silinirken bir hata oluştu")]
        public async Task<IActionResult> RemoveAbility(int id)
        {
            return ActionResultInstance(await _abilityService.RemoveAsync(id));

        }

    }
}
