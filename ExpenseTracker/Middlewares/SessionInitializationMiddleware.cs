using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using System.Security.Claims;

namespace ExpenseTracker.Middlewares
{
    public class SessionInitializationMiddleware
    {
        private readonly RequestDelegate _next;

        public SessionInitializationMiddleware(RequestDelegate next)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
        }

        public async Task InvokeAsync(HttpContext context, ISessionStorageService sessionStorageService)
        {
            if (context.User.Identity.IsAuthenticated)
            {
                var user = context.User;

                var userData = new UserData
                {
                    Id = Guid.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value),
                    Email = user.FindFirst(ClaimTypes.Email)?.Value,
                    Name = user.Identity.Name
                };

                sessionStorageService.UpdateUserData(userData);
            }

            await _next(context);
        }
    }
}
