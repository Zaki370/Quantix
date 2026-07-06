using Domain.Enums;
using FluentValidation.Results;

namespace Application.Common.Exceptions;

public class ValidationException : BaseException
{
    public ValidationException()
        : base(ErrorCode.VALIDATION_ERROR, "Validierungsfehler aufgetreten")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(ErrorCode errorCode, string message = "Validierungsfehler aufgetreten")
        : base(errorCode, message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
    }

    public ValidationException(string message)
        : base(ErrorCode.VALIDATION_ERROR, message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(List<ErrorCode> errorCodes, string message = "Validierungsfehler aufgetreten")
        : base(ErrorCode.VALIDATION_ERROR, message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public IDictionary<string, string[]> Errors { get; set; }
}