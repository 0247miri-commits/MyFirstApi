using AutoMapper;
using MyApiProject.Mapping;

namespace Store.Tests.Services
{
    // משתמשים בפרופיל האמיתי כדי שהבדיקות יכסו גם את המיפויים
    internal static class MapperFactory
    {
        public static IMapper Create()
        {
            var configuration = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            return configuration.CreateMapper();
        }
    }
}
