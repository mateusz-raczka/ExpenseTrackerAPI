using ExpenseTracker.Middlewares;

namespace ExpenseTracker.Extensions
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandlingMiddleware(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionHandlingMiddleware>();
        }

        public static IApplicationBuilder UseSessionInitializationMiddleware(
            this IApplicationBuilder builder
            )
        {
            return builder.UseMiddleware<SessionInitializationMiddleware>();
        }
    }
}
