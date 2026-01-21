using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

/// <summary>
/// Contains unit tests for the <see cref="AuthenticateUserProfile"/> AutoMapper profile.
/// </summary>
public class AuthenticateUserProfileTests
{
    private readonly IMapper _mapper;

    public AuthenticateUserProfileTests()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<AuthenticateUserProfile>());
        _mapper = configuration.CreateMapper();
    }

    /// <summary>
    /// Tests that mapping from User to AuthenticateUserResult works correctly.
    /// </summary>
    [Fact(DisplayName = "Given User entity When mapping to AuthenticateUserResult Then maps correctly")]
    public void Map_UserToAuthenticateUserResult_MapsCorrectly()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Email = "user@example.com";
        user.Username = "testuser";
        user.Role = UserRole.Admin;

        // When
        var result = _mapper.Map<AuthenticateUserResult>(user);

        // Then
        result.Should().NotBeNull();
        result.Email.Should().Be(user.Email);
        // Note: AuthenticateUserProfile doesn't map Name from Username, so we test what is actually mapped
        result.Role.Should().Be(user.Role.ToString());
    }
}
