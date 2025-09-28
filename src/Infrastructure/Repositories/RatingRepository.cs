using Sipline.Domain.Ratings;
using Microsoft.EntityFrameworkCore;

namespace Sipline.Infrastructure.Repositories
{
    public class RatingRepository
    {
        private readonly AppDbContext _context;
        public RatingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Rating?> GetRatingAsync(Guid ratingId)
        {
            return await _context.Set<Rating>().FindAsync(ratingId);
        }

        public async Task AddRatingAsync(Rating rating)
        {
            _context.Set<Rating>().Add(rating);
            await _context.SaveChangesAsync();
        }

        // TODO: Add update, delete, query methods as needed
    }
}
