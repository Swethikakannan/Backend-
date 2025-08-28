using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Services;
using Moq;
using NUnit.Framework;
using System.Data;

namespace MaverickBank.Tests
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<IUserRepository> _userRepoMock;
        private Mock<ITokenService> _tokenServiceMock;
        private AuthService _authService;

        [SetUp]
        public void Setup()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _tokenServiceMock = new Mock<ITokenService>();
            _authService = new AuthService(_userRepoMock.Object, _tokenServiceMock.Object);
        }

        [Test]
        public void Register_ReturnsError_WhenEmailAlreadyExists()
        {
            var dto = new RegisterDto { Email = "test@example.com", Password = "pass123", Username = "testuser", RoleId = 1 };

            // Simulate user already exists
            _userRepoMock.Setup(r => r.GetUserByEmail(dto.Email)).Returns(new UserMaster());

            var result = _authService.Register(dto);

            Assert.AreEqual("Email already registered.", result);
        }

        [Test]
        public void Register_ReturnsSuccess_WhenNewUser()
        {
            var dto = new RegisterDto { Email = "new@example.com", Password = "pass123", Username = "newuser", RoleId = 2 };

            _userRepoMock.Setup(r => r.GetUserByEmail(dto.Email)).Returns((UserMaster)null);
            _userRepoMock.Setup(r => r.AddUser(It.IsAny<UserMaster>())).Verifiable();
            _userRepoMock.Setup(r => r.Save()).Returns(true);

            var result = _authService.Register(dto);

            Assert.AreEqual("Registration successful!", result);
            _userRepoMock.Verify(r => r.AddUser(It.IsAny<UserMaster>()), Times.Once);
            _userRepoMock.Verify(r => r.Save(), Times.Once);
        }

        [Test]
        public void Login_ReturnsNull_WhenUserNotFound()
        {
            var dto = new LoginDto { Email = "unknown@example.com", Password = "pass123" };

            _userRepoMock.Setup(r => r.GetUserByEmail(dto.Email)).Returns((UserMaster)null);

            var result = _authService.Login(dto);

            Assert.IsNull(result);
        }

        [Test]
        public void Login_ReturnsNull_WhenPasswordIncorrect()
        {
            var dto = new LoginDto { Email = "user@example.com", Password = "wrongpass" };
            var user = new UserMaster { Email = dto.Email, PasswordHash = "hashedpassword" };

            _userRepoMock.Setup(r => r.GetUserByEmail(dto.Email)).Returns(user);

            var result = _authService.Login(dto);

            Assert.IsNull(result);
        }

        //[Test]
        //public void Login_ReturnsLoginResponse_WhenCredentialsAreValid()
        //{
        //    var dto = new LoginDto { Email = "user@example.com", Password = "correctpass" };
        //    var hashedPassword = _authService.GetType()
        //        .GetMethod("HashPassword", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
        //        .Invoke(_authService, new object[] { dto.Password }) as string;

        //    var user = new UserMaster
        //    {
        //        Email = dto.Email,
        //        PasswordHash = hashedPassword,
        //        Username = "username",
        //        Role = new Role  { RoleName = "Admin" },
        //        IsActive = true
        //    };

        //    _userRepoMock.Setup(r => r.GetUserByEmail(dto.Email)).Returns(user);
        //    _tokenServiceMock.Setup(t => t.GenerateToken(user)).Returns("mocktoken");

        //    var result = _authService.Login(dto);

        //    Assert.IsNotNull(result);
        //    Assert.AreEqual("mocktoken", result.Token);
        //    Assert.AreEqual("username", result.Username);
        //    Assert.AreEqual("Admin", result.Role);
        //    Assert.IsTrue(result.IsActive);
        //}
    }
}
