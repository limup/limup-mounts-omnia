using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the User entity class.
/// Tests cover status changes and validation scenarios.
/// </summary>
public class UserTests
{
    /// <summary>
    /// Tests that when a suspended user is activated, their status changes to Active.
    /// </summary>
    [Fact(DisplayName = "User status should change to Active when activated")]
    public void Given_SuspendedUser_When_Activated_Then_StatusShouldBeActive()
    {
        // Arrange
        var user = UserTestData.GenerateValidUser();
        user.Status = UserStatus.Suspended;

        // Act
        user.Activate();

        // Assert
        Assert.Equal(UserStatus.Active, user.Status);
    }

    /// <summary>
    /// Tests that when an active user is suspended, their status changes to Suspended.
    /// </summary>
    [Fact(DisplayName = "User status should change to Suspended when suspended")]
    public void Given_ActiveUser_When_Suspended_Then_StatusShouldBeSuspended()
    {
        // Arrange
        var user = UserTestData.GenerateValidUser();
        user.Status = UserStatus.Active;

        // Act
        user.Suspend();

        // Assert
        Assert.Equal(UserStatus.Suspended, user.Status);
    }

    /// <summary>
    /// Tests that validation passes when all user properties are valid.
    /// </summary>
    [Fact(DisplayName = "Validation should pass for valid user data")]
    public void Given_ValidUserData_When_Validated_Then_ShouldReturnValid()
    {
        // Arrange
        var user = UserTestData.GenerateValidUser();

        // Act
        var result = user.Validate();

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    /// <summary>
    /// Tests that validation fails when user properties are invalid.
    /// </summary>
    [Fact(DisplayName = "Validation should fail for invalid user data")]
    public void Given_InvalidUserData_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var user = new User
        {
            Username = "", // Invalid: empty
            Password = UserTestData.GenerateInvalidPassword(), // Invalid: doesn't meet password requirements
            Email = UserTestData.GenerateInvalidEmail(), // Invalid: not a valid email
            Phone = UserTestData.GenerateInvalidPhone(), // Invalid: doesn't match pattern
            Status = UserStatus.Unknown, // Invalid: cannot be Unknown
            Role = UserRole.None // Invalid: cannot be None
        };

        // Act
        var result = user.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    /// <summary>
    /// Tests that IUser.Id returns the user's ID as a string.
    /// </summary>
    [Fact(DisplayName = "Given user When getting Id through IUser interface Then returns ID as string")]
    public void IUser_Id_ReturnsIdAsString()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = UserTestData.GenerateValidUser();
        user.Id = userId;

        // Act
        var id = ((IUser)user).Id;

        // Assert
        Assert.Equal(userId.ToString(), id);
    }

    /// <summary>
    /// Tests that IUser.Username returns the user's username.
    /// </summary>
    [Fact(DisplayName = "Given user When getting Username through IUser interface Then returns username")]
    public void IUser_Username_ReturnsUsername()
    {
        // Arrange
        const string username = "testuser";
        var user = UserTestData.GenerateValidUser();
        user.Username = username;

        // Act
        var result = ((IUser)user).Username;

        // Assert
        Assert.Equal(username, result);
    }

    /// <summary>
    /// Tests that IUser.Role returns the user's role as a string.
    /// </summary>
    [Fact(DisplayName = "Given user When getting Role through IUser interface Then returns role as string")]
    public void IUser_Role_ReturnsRoleAsString()
    {
        // Arrange
        var user = UserTestData.GenerateValidUser();
        user.Role = UserRole.Admin;

        // Act
        var role = ((IUser)user).Role;

        // Assert
        Assert.Equal(UserRole.Admin.ToString(), role);
    }
}
