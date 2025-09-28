using Sipline.Domain.Invites;
using Microsoft.EntityFrameworkCore;

namespace Sipline.Infrastructure.Repositories
{
    public class InviteRepository
    {
        private readonly AppDbContext _context;
        public InviteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EventInvite?> GetInviteAsync(Guid inviteId)
        {
            return await _context.Set<EventInvite>().FindAsync(inviteId);
        }

        public async Task AddInviteAsync(EventInvite invite)
        {
            _context.Set<EventInvite>().Add(invite);
            await _context.SaveChangesAsync();
        }

        // TODO: Add update, delete, query methods as needed
    }
}
