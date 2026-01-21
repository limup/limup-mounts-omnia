using Ambev.DeveloperEvaluation.Common.Security;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Security;

/// <summary>
/// Contains unit tests for the <see cref="BCryptPasswordHasher"/> class.
/// </summary>
public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _passwordHasher;

    public BCryptPasswordHasherTests()
    {
        _passwordHasher = new BCryptPasswordHasher();
    }

    /// <summary>
    /// Tests that hashing a password returns a non-empty string.
    /// </summary>
    [Fact(DisplayName = "Given password When hashing Then returns non-empty hash")]
    public void HashPassword_ValidPassword_ReturnsNonEmptyHash()
    {
        // Given
        var password = "TestPassword123";

        // When
        var hash = _passwordHasher.HashPassword(password);

        // Then
        hash.Should().NotBeNullOrEmpty();
        hash.Should().NotBe(password);
    }

    /// <summary>
    /// Tests that hashing the same password multiple times produces different hashes.
    /// </summary>
    [Fact(DisplayName = "Given same password When hashing multiple times Then produces different hashes")]
    public void HashPassword_SamePasswordMultipleTimes_ProducesDifferentHashes()
    {
        // Given
        var password = "TestPassword123";

        // When
        var hash1 = _passwordHasher.HashPassword(password);
        var hash2 = _passwordHasher.HashPassword(password);

        // Then
        hash1.Should().NotBe(hash2); // BCrypt includes salt, so hashes should differ
    }

    /// <summary>
    /// Tests that verifying a correct password against its hash returns true.
    /// </summary>
    [Fact(DisplayName = "Given correct password When verifying Then returns true")]
    public void VerifyPassword_CorrectPassword_ReturnsTrue()
    {
        // Given
        var password = "TestPassword123";
        var hash = _passwordHasher.HashPassword(password);

        // When
        var result = _passwordHasher.VerifyPassword(password, hash);

        // Then
        result.Should().BeTrue();
    }

    /// <summary>
    /// Tests that verifying an incorrect password against its hash returns false.
    /// </summary>
    [Fact(DisplayName = "Given incorrect password When verifying Then returns false")]
    public void VerifyPassword_IncorrectPassword_ReturnsFalse()
    {
        // Given
        var correctPassword = "TestPassword123";
        var incorrectPassword = "WrongPassword";
        var hash = _passwordHasher.HashPassword(correctPassword);

        // When
        var result = _passwordHasher.VerifyPassword(incorrectPassword, hash);

        // Then
        result.Should().BeFalse();
    }
}
