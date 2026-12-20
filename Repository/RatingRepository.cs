using Entities;

namespace Repository
{
    public class RatingRepository : IRatingRepository
    {
        private readonly storeDBContext _context;

        public RatingRepository(storeDBContext context)
        {
            _context = context;
        }

        public async Task AddRating(Rating rating)
        {
            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();
        }
    }
}
