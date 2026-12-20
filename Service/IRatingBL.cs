using Entities;

namespace Service
{
    public interface IRatingBL
    {
        Task EnterRatingToSystem(Rating rating);
    }
}