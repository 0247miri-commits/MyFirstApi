using Entities;
using Repository;

namespace Service
{
    public class RatingService : IRatingService
    {
        // אורכי העמודות בטבלת Rating: ערך ארוך יותר יגרום ל-SaveChanges להיכשל ולהפיל את הבקשה
        private const int HostMaxLength = 50;
        private const int MethodMaxLength = 10;
        private const int PathMaxLength = 50;
        private const int RefererMaxLength = 100;

        private readonly IRatingRepository _repository;

        public RatingService(IRatingRepository repository)
        {
            _repository = repository;
        }

        public async Task RecordRating(Rating rating)
        {
            TrimToColumnLengths(rating);
            await _repository.AddRating(rating);
        }

        private static void TrimToColumnLengths(Rating rating)
        {
            rating.host = Truncate(rating.host, HostMaxLength);
            rating.method = Truncate(rating.method, MethodMaxLength);
            rating.path = Truncate(rating.path, PathMaxLength);
            rating.referer = Truncate(rating.referer, RefererMaxLength);
        }

        private static string? Truncate(string? value, int maxLength) =>
            value is not null && value.Length > maxLength ? value[..maxLength] : value;
    }
}
