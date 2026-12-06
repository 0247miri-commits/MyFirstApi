using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Repository;

namespace Store.Tests.Repositories
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class UserRepositoryTests : RepositoryTestBase
    {
        private readonly UserRepository _sut;

        public UserRepositoryTests(DatabaseFixture fixture) : base(fixture)
        {
            _sut = new UserRepository(Context, NullLogger<UserRepository>.Instance);
        }

        [Fact]
        public async Task GetUserFromDb_UserExists_ReturnsUser()
        {
            User saved = await AddUserAsync("a@b.com");
            ClearTracking();

            User? result = await _sut.GetUserFromDb(saved.Id);

            Assert.Equal("a@b.com", result?.Email);
        }

        [Fact]
        public async Task GetUserFromDb_UserMissing_ReturnsNull()
        {
            User? result = await _sut.GetUserFromDb(int.MaxValue);

            Assert.Null(result);
        }

        [Fact]
        public async Task UniqueEmail_EmailFree_ReturnsTrue()
        {
            await AddUserAsync("taken@b.com");

            bool result = await _sut.UniqueEmail("free@b.com");

            Assert.True(result);
        }

        [Fact]
        public async Task UniqueEmail_EmailTaken_ReturnsFalse()
        {
            await AddUserAsync("taken@b.com");

            bool result = await _sut.UniqueEmail("taken@b.com");

            Assert.False(result);
        }

        [Fact]
        public async Task InsertUserToDb_NewUser_SavesUserAndReturnsNewId()
        {
            var user = new User { Email = "new@b.com", Password = "secret", First_name = "Dina", Last_name = "Levi" };

            int newId = await _sut.InsertUserToDb(user);
            ClearTracking();

            User? saved = await Context.Users.SingleOrDefaultAsync(u => u.Id == newId);
            Assert.Equal("new@b.com", saved?.Email);
        }

        [Fact]
        public async Task UserExistsInDb_MatchingCredentials_ReturnsUserId()
        {
            User saved = await AddUserAsync("a@b.com", "secret");

            int result = await _sut.UserExistsInDb(new LoginDetails { Email = "a@b.com", Password = "secret" });

            Assert.Equal(saved.Id, result);
        }

        [Fact]
        public async Task UserExistsInDb_WrongPassword_ReturnsZero()
        {
            await AddUserAsync("a@b.com", "secret");

            int result = await _sut.UserExistsInDb(new LoginDetails { Email = "a@b.com", Password = "wrong" });

            Assert.Equal(0, result);
        }

        [Fact]
        public async Task UpdateUserInDb_ExistingUser_UpdatesAllFields()
        {
            User saved = await AddUserAsync("old@b.com", "oldpass");
            var changes = new User { Email = "new@b.com", Password = "newpass", First_name = "Rivka", Last_name = "Cohen" };

            await _sut.UpdateUserInDb(saved.Id, changes);
            ClearTracking();

            User updated = await Context.Users.SingleAsync(u => u.Id == saved.Id);
            Assert.Equal(
                ("new@b.com", "newpass", "Rivka", "Cohen"),
                (updated.Email, updated.Password, updated.First_name, updated.Last_name));
        }

        [Fact]
        public async Task UpdateUserInDb_UnknownId_ChangesNothing()
        {
            User saved = await AddUserAsync("a@b.com");
            var changes = new User { Email = "new@b.com", Password = "newpass", First_name = "Rivka", Last_name = "Cohen" };

            await _sut.UpdateUserInDb(int.MaxValue, changes);
            ClearTracking();

            User unchanged = await Context.Users.SingleAsync();
            Assert.Equal((saved.Id, "a@b.com"), (unchanged.Id, unchanged.Email));
        }
    }
}
