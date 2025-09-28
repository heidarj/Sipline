using Sipline.Domain.Lineup;
using Microsoft.EntityFrameworkCore;

namespace Sipline.Infrastructure.Repositories
{
    public class LineupRepository
    {
        private readonly AppDbContext _context;
        public LineupRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LineupItem?> GetLineupItemAsync(Guid lineupItemId)
        {
            return await _context.Set<LineupItem>().FindAsync(lineupItemId);
        }

        public async Task AddLineupItemAsync(LineupItem item)
        {
            _context.Set<LineupItem>().Add(item);
            await _context.SaveChangesAsync();
        }

        // TODO: Add update, delete, query methods as needed
    }
}
