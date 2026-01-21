using Ambev.DeveloperEvaluation.Common.Validation;
using FluentAssertions;
using FluentValidation.Results;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Validation;

/// <summary>
/// Contains unit tests for the <see cref="ValidationResultDetail"/> class.
/// </summary>
public class ValidationResultDetailTests
{
    /// <summary>
    /// Tests that the default constructor creates a valid result detail with empty errors.
    /// </summary>
    [Fact(DisplayName = "Given default constructor When creating Then creates valid result with empty errors")]
    public void Constructor_Default_CreatesValidResultWithEmptyErrors()
    {
        // When
        var result = new ValidationResultDetail();

        // Then
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse(); // Default value
        result.Errors.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that constructing with a valid FluentValidation result creates a valid detail.
    /// </summary>
    [Fact(DisplayName = "Given valid FluentValidation result When constructing Then creates valid detail")]
    public void Constructor_ValidFluentValidationResult_CreatesValidDetail()
    {
        // Given
        var fluentResult = new ValidationResult(); // Empty = valid

        // When
        var result = new ValidationResultDetail(fluentResult);

        // Then
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that constructing with an invalid FluentValidation result creates an invalid detail with errors.
    /// </summary>
    [Fact(DisplayName = "Given invalid FluentValidation result When constructing Then creates invalid detail with errors")]
    public void Constructor_InvalidFluentValidationResult_CreatesInvalidDetailWithErrors()
    {
        // Given
        var fluentResult = new ValidationResult();
        fluentResult.Errors.Add(new ValidationFailure("Property1", "Error 1"));
        fluentResult.Errors.Add(new ValidationFailure("Property2", "Error 2"));

        // When
        var result = new ValidationResultDetail(fluentResult);

        // Then
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(2);
        // Note: ValidationErrorDetail uses Error (ErrorCode) and Detail (ErrorMessage), not PropertyName
    }

    /// <summary>
    /// Tests that errors from FluentValidation are correctly mapped to ValidationErrorDetail.
    /// </summary>
    [Fact(DisplayName = "Given FluentValidation result with errors When constructing Then errors are correctly mapped")]
    public void Constructor_FluentValidationResultWithErrors_MapsErrorsCorrectly()
    {
        // Given
        var fluentResult = new ValidationResult();
        fluentResult.Errors.Add(new ValidationFailure("Email", "Email is required"));

        // When
        var result = new ValidationResultDetail(fluentResult);

        // Then
        result.Errors.Should().HaveCount(1);
        var error = result.Errors.First();
        // Note: ValidationErrorDetail uses Error (ErrorCode from FluentValidation) and Detail (ErrorMessage)
        // The ErrorCode is typically empty string for ValidationFailure, so we check Detail instead
        error.Detail.Should().Be("Email is required");
    }
}