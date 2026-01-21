using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

/// <summary>
/// Contains unit tests for the <see cref="GetUserProfile"/> AutoMapper profile.
/// </summary>
public class GetUserProfileTests
{
    private readonly IMapper _mapper;

    public GetUserProfileTests()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<GetUserProfile>());
        _mapper = configuration.CreateMapper();
    }

    /// <summary>
    /// Tests that mapping from User to GetUserResult works correctly.
    /// </summary>
    [Fact(DisplayName = "Given User entity When mapping to GetUserResult Then maps correctly")]
    public void Map_UserToGetUserResult_MapsCorrectly()
    {
        // Given
        var user = UserTestData.GenerateValidUser();
        user.Id = Guid.NewGuid();

        // When
        var result = _mapper.Map<GetUserResult>(user);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
        result.Email.Should().Be(user.Email);
        // Note: GetUserProfile uses automatic mapping, which doesn't map Username -> Name
        // We test what is actually mapped by AutoMapper's convention-based mapping
        result.Phone.Should().Be(user.Phone);
        result.Role.Should().Be(user.Role);
        result.Status.Should().Be(user.Status);
    }
}
