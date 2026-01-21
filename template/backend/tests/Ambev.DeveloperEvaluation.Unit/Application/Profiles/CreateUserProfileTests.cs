using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

/// <summary>
/// Contains unit tests for the <see cref="CreateUserProfile"/> AutoMapper profile.
/// </summary>
public class CreateUserProfileTests
{
    private readonly IMapper _mapper;

    public CreateUserProfileTests()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<CreateUserProfile>());
        _mapper = configuration.CreateMapper();
    }

    /// <summary>
    /// Tests that mapping from CreateUserCommand to User works correctly.
    /// </summary>
    [Fact(DisplayName = "Given CreateUserCommand When mapping to User Then maps correctly")]
    public void Map_CreateUserCommandToUser_MapsCorrectly()
    {
        // Given
        var command = CreateUserHandlerTestData.GenerateValidCommand();

        // When
        var user = _mapper.Map<User>(command);

        // Then
        user.Should().NotBeNull();
        user.Username.Should().Be(command.Username);
        user.Email.Should().Be(command.Email);
        user.Phone.Should().Be(command.Phone);
        user.Status.Should().Be(command.Status);
        user.Role.Should().Be(command.Role);
    }

    /// <summary>
    /// Tests that mapping from User to CreateUserResult works correctly.
    /// </summary>
    [Fact(DisplayName = "Given User entity When mapping to CreateUserResult Then maps correctly")]
    public void Map_UserToCreateUserResult_MapsCorrectly()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Id = Guid.NewGuid();

        // When
        var result = _mapper.Map<CreateUserResult>(user);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
    }
}
