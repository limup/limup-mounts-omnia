using Ambev.DeveloperEvaluation.Common.Validation;
using FluentAssertions;
using FluentValidation;
using MediatR;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Validation;

/// <summary>
/// Contains unit tests for the <see cref="ValidationBehavior{TRequest, TResponse}"/> class.
/// </summary>
public class ValidationBehaviorTests
{
    /// <summary>
    /// Tests that when there are no validators, the request passes through without validation.
    /// </summary>
    [Fact(DisplayName = "Given no validators When handling request Then passes through")]
    public async Task Handle_NoValidators_PassesThrough()
    {
        // Given
        var validators = new List<IValidator<TestRequest>>();
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "test" };
        var expectedResponse = new TestResponse { Result = "result" };
        
        RequestHandlerDelegate<TestResponse> next = () => Task.FromResult(expectedResponse);

        // When
        var result = await behavior.Handle(request, next, CancellationToken.None);

        // Then
        result.Should().Be(expectedResponse);
    }

    /// <summary>
    /// Tests that when validation passes, the request proceeds to the next handler.
    /// </summary>
    [Fact(DisplayName = "Given valid request When handling Then proceeds to next handler")]
    public async Task Handle_ValidRequest_ProceedsToNextHandler()
    {
        // Given
        var validator = Substitute.For<IValidator<TestRequest>>();
        var validationResult = new FluentValidation.Results.ValidationResult(); // Empty = valid
        validator.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
            .Returns(validationResult);
        
        var validators = new List<IValidator<TestRequest>> { validator };
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = "test" };
        var expectedResponse = new TestResponse { Result = "result" };
        
        RequestHandlerDelegate<TestResponse> next = () => Task.FromResult(expectedResponse);

        // When
        var result = await behavior.Handle(request, next, CancellationToken.None);

        // Then
        result.Should().Be(expectedResponse);
        await validator.Received(1).ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that when validation fails, a ValidationException is thrown.
    /// </summary>
    [Fact(DisplayName = "Given invalid request When handling Then throws ValidationException")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var validator = Substitute.For<IValidator<TestRequest>>();
        var validationFailure = new FluentValidation.Results.ValidationFailure("Value", "Value is required");
        var validationResult = new FluentValidation.Results.ValidationResult(new[] { validationFailure });
        
        validator.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
            .Returns(validationResult);
        
        var validators = new List<IValidator<TestRequest>> { validator };
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
        var request = new TestRequest { Value = string.Empty };
        
        RequestHandlerDelegate<TestResponse> next = () => Task.FromResult(new TestResponse());

        // When
        var act = () => behavior.Handle(request, next, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<ValidationException>();
        await validator.Received(1).ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>());
    }

    // Test request and response classes
    public class TestRequest : IRequest<TestResponse>
    {
        public string Value { get; set; } = string.Empty;
    }

    public class TestResponse
    {
        public string Result { get; set; } = string.Empty;
    }
}
