using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

/// <summary>
/// Integration tests for UserRepository - tests repository methods with database
/// </summary>
public class UserRepositoryIntegrationTests : IDisposable
{
    private readonly DefaultContext _context;
    private readonly UserRepository _repository;

    public UserRepositoryIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new DefaultContext(options);
        _repository = new UserRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Tests that CreateAsync creates a user in the database.
    /// </summary>
    [Fact(DisplayName = "Given valid user When creating Then saves to database")]
    public async Task CreateAsync_ValidUser_SavesToDatabase()
    {
        // Given
        var user = UserTestData.GenerateValidUser();

        // When
        var result = await _repository.CreateAsync(user);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
        var savedUser = await _context.Users.FindAsync(user.Id);
        savedUser.Should().NotBeNull();
    }

    /// <summary>
    /// Tests that GetByIdAsync retrieves a user by ID.
    /// </summary>
    [Fact(DisplayName = "Given existing user When getting by ID Then returns user")]
    public async Task GetByIdAsync_ExistingUser_ReturnsUser()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetByIdAsync(user.Id);

        // Then
        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Email.Should().Be(user.Email);
    }

    /// <summary>
    /// Tests that GetByIdAsync returns null for non-existent user.
    /// </summary>
    [Fact(DisplayName = "Given non-existent user ID When getting by ID Then returns null")]
    public async Task GetByIdAsync_NonExistentUser_ReturnsNull()
    {
        // Given
        var nonExistentId = Guid.NewGuid();

        // When
        var result = await _repository.GetByIdAsync(nonExistentId);

        // Then
        result.Should().BeNull();
    }

    /// <summary>
    /// Tests that GetByEmailAsync retrieves a user by email.
    /// </summary>
    [Fact(DisplayName = "Given existing email When getting by email Then returns user")]
    public async Task GetByEmailAsync_ExistingEmail_ReturnsUser()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Email = "test@example.com";
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetByEmailAsync("test@example.com");

        // Then
        result.Should().NotBeNull();
        result!.Email.Should().Be("test@example.com");
    }

    /// <summary>
    /// Tests that DeleteAsync deletes a user from the database.
    /// </summary>
    [Fact(DisplayName = "Given existing user When deleting Then removes from database")]
    public async Task DeleteAsync_ExistingUser_RemovesFromDatabase()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.DeleteAsync(user.Id);

        // Then
        result.Should().BeTrue();
        var deletedUser = await _context.Users.FindAsync(user.Id);
        deletedUser.Should().BeNull();
    }

    /// <summary>
    /// Tests that DeleteAsync returns false for non-existent user.
    /// </summary>
    [Fact(DisplayName = "Given non-existent user ID When deleting Then returns false")]
    public async Task DeleteAsync_NonExistentUser_ReturnsFalse()
    {
        // Given
        var nonExistentId = Guid.NewGuid();

        // When
        var result = await _repository.DeleteAsync(nonExistentId);

        // Then
        result.Should().BeFalse();
    }

    /// <summary>
    /// Tests the integration between CreateUserHandler and UserRepository
    /// </summary>
    [Fact(DisplayName = "Given CreateUserHandler with Repository When creating user Then saves to database")]
    public async Task CreateUserHandler_WithRepository_SavesToDatabase()
    {
        // Given
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreateUserProfile>()).CreateMapper();
        var passwordHasher = new BCryptPasswordHasher();
        var handler = new CreateUserHandler(_repository, mapper, passwordHasher);

        var command = new CreateUserCommand
        {
            Username = "testuser",
            Password = "Test@123",
            Email = "test@example.com",
            Phone = "+5511999999999",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        // When
        var result = await handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        var savedUser = await _repository.GetByIdAsync(result.Id);
        savedUser.Should().NotBeNull();
        savedUser!.Email.Should().Be("test@example.com");
        savedUser.Password.Should().NotBe("Test@123"); // Password should be hashed
    }
}