using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Functional.Users;

/// <summary>
/// Functional tests for CreateUser feature - end-to-end tests
/// </summary>
public class CreateUserFunctionalTests : IDisposable
{
    private readonly DefaultContext _context;
    private readonly IUserRepository _repository;
    private readonly CreateUserHandler _handler;

    public CreateUserFunctionalTests()
    {
        var options = new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new DefaultContext(options);
        _repository = new UserRepository(_context);

        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreateUserProfile>()).CreateMapper();
        var passwordHasher = new BCryptPasswordHasher();
        _handler = new CreateUserHandler(_repository, mapper, passwordHasher);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Tests the complete flow of creating a user with password hashing
    /// </summary>
    [Fact(DisplayName = "Given valid user command When creating user Then hashes password and saves correctly")]
    public async Task CreateUser_ValidCommand_HashesPasswordAndSaves()
    {
        // Given
        const string plainPassword = "Test@123";
        var command = new CreateUserCommand
        {
            Username = "functionaluser",
            Password = plainPassword,
            Email = "functional@example.com",
            Phone = "+5511999999999",
            Status = Domain.Enums.UserStatus.Active,
            Role = Domain.Enums.UserRole.Admin
        };

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        var savedUser = await _repository.GetByIdAsync(result.Id);
        savedUser.Should().NotBeNull();
        savedUser!.Email.Should().Be("functional@example.com");
        savedUser.Username.Should().Be("functionaluser");
        
        // Verify password was hashed
        savedUser.Password.Should().NotBe(plainPassword);
        savedUser.Password.Should().NotBeNullOrEmpty();
    }
}