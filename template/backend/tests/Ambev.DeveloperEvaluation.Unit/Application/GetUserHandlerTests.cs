using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="GetUserHandler"/> class.
/// </summary>
public class GetUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly GetUserHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetUserHandlerTests"/> class.
    /// Sets up the test dependencies.
    /// </summary>
    public GetUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetUserHandler(_userRepository, _mapper);
    }

    /// <summary>
    /// Tests that a valid user retrieval request returns the user.
    /// </summary>
    [Fact(DisplayName = "Given valid user ID When getting user Then returns user")]
    public async Task Handle_ValidRequest_ReturnsUser()
    {
        // Given
        var userId = Guid.NewGuid();
        var command = new GetUserCommand(userId);
        var user = UserTestData.GenerateValidUser();
        user.Id = userId;

        var result = new GetUserResult
        {
            Id = userId,
            Email = user.Email,
            Name = user.Username,
            Phone = user.Phone,
            Role = user.Role,
            Status = user.Status
        };

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _mapper.Map<GetUserResult>(user)
            .Returns(result);

        // When
        var getUserResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        getUserResult.Should().NotBeNull();
        getUserResult.Id.Should().Be(userId);
        await _userRepository.Received(1).GetByIdAsync(userId, Arg.Any<CancellationToken>());
        _mapper.Received(1).Map<GetUserResult>(user);
    }

    /// <summary>
    /// Tests that retrieving a non-existent user throws a KeyNotFoundException.
    /// </summary>
    [Fact(DisplayName = "Given non-existent user When getting user Then throws KeyNotFoundException")]
    public async Task Handle_NonExistentUser_ThrowsKeyNotFoundException()
    {
        // Given
        var userId = Guid.NewGuid();
        var command = new GetUserCommand(userId);

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"User with ID {userId} not found");
    }
}
