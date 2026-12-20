using Entities;

namespace Service
{
    public interface IRatingService
    {
        Task RecordRating(Rating rating);
    }
}
