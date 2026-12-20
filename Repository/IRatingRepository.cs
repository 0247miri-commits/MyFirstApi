using Entities;

namespace Repository
{
    public interface IRatingRepository
    {
        Task AddRating(Rating rating);
    }
}
