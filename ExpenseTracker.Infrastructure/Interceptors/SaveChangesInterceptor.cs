using ExpenseTracker.Core.Interfaces.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ExpenseTracker.Infrastructure.Interceptors
{
    public class SaveChangesInterceptor : ISaveChangesInterceptor
    {
        private readonly ISessionStorageService _sessionStorageService;

        public SaveChangesInterceptor(ISessionStorageService sessionStorageService)
        {
            _sessionStorageService = sessionStorageService ?? throw new ArgumentNullException(nameof(sessionStorageService));
        }

        public ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default
        )
        {
            var dbContext = eventData.Context;

            var userId = _sessionStorageService?.UserData.Id;

            var savedEntities = dbContext.ChangeTracker.Entries<IAuditable>()
                .Where(entry => entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted);

            foreach (var entry in savedEntities)
            {
                if (userId.Value != Guid.Empty)
                {
                    if (entry.State == EntityState.Added)
                    {
                        entry.Entity.CreatedBy = userId.Value;
                        entry.Entity.CreatedDate = DateTime.UtcNow;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        entry.Entity.LastModifiedDate = DateTime.UtcNow;
                        entry.Entity.LastModifiedBy = userId.Value;
                    }
                    else if(entry.State == EntityState.Deleted)
                    {
                        if(userId.Value != entry.Entity.CreatedBy)
                        {
                            throw new UnauthorizedAccessException("You can't delete entity not owned by you");
                        }
                    }
                }
            }

            return new ValueTask<InterceptionResult<int>>(result);
        }
    }
}
