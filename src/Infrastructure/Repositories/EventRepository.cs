using Sipline.Domain.Events;
using Microsoft.EntityFrameworkCore;

namespace Sipline.Infrastructure.Repositories
{
    public class EventRepository
    {
        private readonly AppDbContext _context;
        public EventRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Event?> GetEventAsync(Guid eventId)
        {
            return await _context.Events.FindAsync(eventId);
        }

        public async Task AddEventAsync(Event evt)
        {
            _context.Events.Add(evt);
            await _context.SaveChangesAsync();
        }

        // TODO: Add update, delete, query methods as needed
    }
}
