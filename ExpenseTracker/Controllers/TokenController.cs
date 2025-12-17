using AutoMapper;
using ExpenseTracker.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.DTO.Response;
using ExpenseTracker.DTO.Request;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [AllowAnonymous]
    public class TokenController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        public TokenController(
            ITokenService tokenService,
            IMapper mapper
        )
        {
            _tokenService = tokenService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<AuthResponse> Refresh([FromBody] RefreshRequest refreshRequest)
        {
            var authDomain = await _tokenService.RefreshToken(refreshRequest.refreshToken, refreshRequest.accessToken);

            var response = _mapper.Map<AuthResponse>(authDomain);

            return response;
        }
    }
}
