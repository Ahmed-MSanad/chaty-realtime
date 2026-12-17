using chatyRealtime.Domain.Entities;
using chatyRealtime.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace chatyRealtime.Infrastructure.Persistence;

public class ChatyDbContext : IdentityDbContext<AppUser>
{
    public ChatyDbContext(DbContextOptions<ChatyDbContext> dbContextOptions) : base(dbContextOptions)
    {
    }
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ChatyDbContext).Assembly);
    }
}
