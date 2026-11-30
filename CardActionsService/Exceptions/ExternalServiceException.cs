namespace CardActionsService.Exceptions;

public class ExternalServiceException : Exception
{
    public string ErrorCode { get; }
    public string Title { get; }
    public int StatusCode { get; }

    public ExternalServiceException(
        string errorCode,
        string title,
        string detail,
        int statusCode,
        Exception? innerException = null)
        : base(detail, innerException)
    {
        ErrorCode = errorCode;
        Title = title;
        StatusCode = statusCode;
    }
}
