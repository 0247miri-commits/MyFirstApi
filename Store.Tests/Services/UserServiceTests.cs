using Entities;
using Moq;
using Repository;
using Service;
using static Service.DTOs.StoreDTOs;

namespace Store.Tests.Services
{
    public class UserServiceTests
    {
        private const string WeakPassword = "123456";
        private const string StrongPassword = "Tr0ub4dor&3-Horse-Battery!";

        private readonly Mock<IUserRepository> _repositoryMock = new();
        private readonly UserService _sut;

        public UserServiceTests()
        {
            _sut = new UserService(_repositoryMock.Object, MapperFactory.Create());
        }

        [Fact]
        public async Task GetUser_UserExists_ReturnsMappedUserDto()
        {
            var user = new User { Id = 7, Email = "a@b.com", First_name = "Dina", Last_name = "Levi", Password = "secret" };
            _repositoryMock.Setup(r => r.GetUserFromDb(7)).ReturnsAsync(user);

            UserDTO? result = await _sut.GetUser(7);

            Assert.Equal(new UserDTO(7, "a@b.com", "Dina", "Levi"), result);
        }

        [Fact]
        public async Task GetUser_UserMissing_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.GetUserFromDb(It.IsAny<int>())).ReturnsAsync((User?)null);

            UserDTO? result = await _sut.GetUser(99);

            Assert.Null(result);
        }

        [Theory]
        [InlineData(WeakPassword, false)]
        [InlineData(StrongPassword, true)]
        public void VaildPassword_GivenPassword_ReturnsWhetherStrongEnough(string password, bool expected)
        {
            bool result = _sut.VaildPassword(password);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(WeakPassword, "Your password is too easy")]
        [InlineData(StrongPassword, "Good Password")]
        public void PasswordStrong_GivenPassword_ReturnsMatchingMessage(string password, string expectedMessage)
        {
            PasswordStrengthResult result = _sut.PasswordStrong(password);

            Assert.Equal(expectedMessage, result.Massage);
        }

        [Fact]
        public void PasswordStrong_WeakPassword_ReturnsScoreBelowThree()
        {
            PasswordStrengthResult result = _sut.PasswordStrong(WeakPassword);

            Assert.True(result.Score < 3);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task UniqueUser_GivenEmail_ReturnsRepositoryAnswer(bool isEmailFree)
        {
            _repositoryMock.Setup(r => r.UniqueEmail("a@b.com")).ReturnsAsync(isEmailFree);

            bool result = await _sut.UniqueUser("a@b.com");

            Assert.Equal(isEmailFree, result);
        }

        [Fact]
        public async Task InsertUser_ValidDto_MapsToUserAndReturnsNewId()
        {
            var registerDto = new RegisterDTO("a@b.com", "Dina", "Levi", StrongPassword);
            _repositoryMock
                .Setup(r => r.InsertUserToDb(It.Is<User>(u =>
                    u.Email == "a@b.com" && u.First_name == "Dina" &&
                    u.Last_name == "Levi" && u.Password == StrongPassword)))
                .ReturnsAsync(12);

            int newId = await _sut.InsertUser(registerDto);

            Assert.Equal(12, newId);
        }

        [Fact]
        public async Task UserExistsInSystem_WrongCredentials_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.UserExistsInDb(It.IsAny<LoginDetails>())).ReturnsAsync(0);

            int? result = await _sut.UserExistsInSystem(new LoginDTO("a@b.com", "wrong"));

            Assert.Null(result);
        }

        [Fact]
        public async Task UserExistsInSystem_ValidCredentials_ReturnsUserId()
        {
            _repositoryMock
                .Setup(r => r.UserExistsInDb(It.Is<LoginDetails>(l => l.Email == "a@b.com" && l.Password == "secret")))
                .ReturnsAsync(5);

            int? result = await _sut.UserExistsInSystem(new LoginDTO("a@b.com", "secret"));

            Assert.Equal(5, result);
        }

        [Fact]
        public async Task UserExistsInSystem_ValidCredentials_QueriesRepositoryOnce()
        {
            _repositoryMock.Setup(r => r.UserExistsInDb(It.IsAny<LoginDetails>())).ReturnsAsync(5);

            await _sut.UserExistsInSystem(new LoginDTO("a@b.com", "secret"));

            _repositoryMock.Verify(r => r.UserExistsInDb(It.IsAny<LoginDetails>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUserInSystem_ValidDto_CallsRepositoryWithMappedUser()
        {
            var registerDto = new RegisterDTO("new@b.com", "Dina", "Cohen", StrongPassword);

            await _sut.UpdateUserInSystem(3, registerDto);

            _repositoryMock.Verify(r => r.UpdateUserInDb(3, It.Is<User>(u =>
                u.Email == "new@b.com" && u.Last_name == "Cohen")), Times.Once);
        }
    }
}
