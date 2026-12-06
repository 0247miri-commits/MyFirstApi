using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Store.Tests.Repositories
{
    // יוצר מסד נתונים נפרד לבדיקות פעם אחת לכל הרצה, ומוחק אותו בסיום
    public class DatabaseFixture : IAsyncLifetime
    {
        private const string ConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=storeDB_Tests;Trusted_Connection=True;TrustServerCertificate=True;";

        private const string RequiredDatabaseSuffix = "_Tests";

        public storeDBContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<storeDBContext>()
                .UseSqlServer(ConnectionString)
                .Options;
            return new storeDBContext(options);
        }

        public async Task InitializeAsync()
        {
            EnsureTestDatabase();
            await using storeDBContext context = CreateContext();
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();
        }

        public async Task DisposeAsync()
        {
            await using storeDBContext context = CreateContext();
            await context.Database.EnsureDeletedAsync();
        }

        // הגנה: הבדיקות מוחקות את המסד, לכן אסור שיצביעו אי פעם על storeDB האמיתי
        private static void EnsureTestDatabase()
        {
            string databaseName = new SqlConnectionStringBuilder(ConnectionString).InitialCatalog;
            if (!databaseName.EndsWith(RequiredDatabaseSuffix, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Refusing to drop database '{databaseName}': test databases must end with '{RequiredDatabaseSuffix}'.");
        }
    }
}
