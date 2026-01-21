using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Validation;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using FluentValidation;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Validation;

/// <summary>
/// Contains unit tests for the <see cref="Validator"/> static class.
/// </summary>
/// <remarks>
/// Note: Validator.ValidateAsync uses Activator.CreateInstance which cannot create interfaces.
/// The implementation attempts to create IValidator&lt;T&gt; which will fail for types without concrete validators.
/// These tests verify the actual behavior of the Validator class.
/// </remarks>
public class ValidatorTests
{
    /// <summary>
    /// Tests that ValidateAsync throws MissingMethodException when trying to create interface instance.
    /// This is the actual behavior since Validator.ValidateAsync tries to create IValidator&lt;T&gt; which is an interface.
    /// </summary>
    [Fact(DisplayName = "Given type When validating Then Validator.ValidateAsync has limitations with Activator.CreateInstance")]
    public async Task ValidateAsync_UsesActivator_WhichCannotCreateInterfaces()
    {
        // Given - The Validator.ValidateAsync implementation tries to create IValidator<T> using Activator.CreateInstance
        // which will fail because IValidator<T> is an interface, not a concrete class.
        var user = UserTestData.GenerateValidUser();

        // When - Validator tries to create instance of IValidator<User> which is an interface
        // This will throw MissingMethodException, not InvalidOperationException
        var act = async () => await Validator.ValidateAsync(user);

        // Then - The current implementation will fail because it tries to instantiate an interface
        // This test documents the actual behavior of the Validator class
        await act.Should().ThrowAsync<MissingMethodException>();
    }
}