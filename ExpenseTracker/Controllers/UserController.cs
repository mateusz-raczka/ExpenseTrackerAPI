using AutoMapper;
using ExpenseTracker.DTO.Response;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegisterRequest = ExpenseTracker.DTO.Request.RegisterRequest;
using LoginRequest = ExpenseTracker.DTO.Request.LoginRequest;

namespace ExpenseTracker.Controllers;

[AllowAnonymous]
[Route("api/[controller]/[action]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IRegisterService _registerService;
    private readonly IMapper _mapper;

    public UserController(
        IAuthService authService,
        IRegisterService registerService,
        IMapper mapper
    )
    {
        _authService = authService;
        _registerService = registerService;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<AuthResponse> Register([FromBody] RegisterRequest registerRequest)
    {
        var registerDomain = _mapper.Map<Register>(registerRequest);

        var authDomain = await _registerService.RegisterAsync(registerDomain);

        var response = _mapper.Map<AuthResponse>(authDomain);

        return response;
    }

    [HttpPost]
    public async Task<AuthResponse> Login([FromBody] LoginRequest loginRequest)
    {
        var loginDomain = _mapper.Map<Login>(loginRequest);

        var authDomain = await _authService.LoginAsync(loginDomain);

        var response = _mapper.Map<AuthResponse>(authDomain);

        return response;
    }

    [HttpPost]
    public async Task Logout()
    {
        await _authService.LogoutAsync();
    }
}