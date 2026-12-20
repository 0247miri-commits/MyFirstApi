using Entities;

namespace Repository
{
    public interface IRatingDL
    {
        Task EnterRatingToDB(Rating rating);
    }
}