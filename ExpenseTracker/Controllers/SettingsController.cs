using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ISettingsService _settingsService;

        public SettingsController(
            IMapper mapper,
            ISettingsService settingsService
        )
        {
            _mapper = mapper;
            _settingsService = settingsService;
        }

        [HttpPut("{id:Guid}")]
        public async Task Update([FromBody] SettingsRequest settingsDto, Guid id)
        {
            var settingsDomain = _mapper.Map<Settings>(settingsDto);

            await _settingsService.UpdateSettingsAsync(settingsDomain, id);

            await _settingsService.SaveAsync();
        }
    }
}
