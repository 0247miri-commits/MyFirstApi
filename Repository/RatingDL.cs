using Entities;
using System.Text.Json;


using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Repository
{

    public class RatingDL : IRatingDL
    {
        private readonly storeDBContext _context;
        private readonly ILogger<UserRepository> _logger;
        public RatingDL(storeDBContext context, ILogger<UserRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task EnterRatingToDB(Rating rating)
        {
            _context.Add(rating);
            await _context.SaveChangesAsync();

        }
    }
}