namespace Cdb.Domain
{
    public class ErrorMessage
    {
        public string Key { get; }
        public string Message { get; }

        public ErrorMessage(string key, string message)
        {
            Key = key ?? string.Empty;
            Message = message ?? string.Empty;
        }
    }

    public class NotFoundErrorMessage : ErrorMessage
    {
        public NotFoundErrorMessage(string key, string message) : base(key, message) { }
    }

    public class BadRequestError : ErrorMessage
    {
        public BadRequestError(string key, string message) : base(key, message) { }
    }

    public class AlreadyExistsErrorMessage : ErrorMessage
    {
        public AlreadyExistsErrorMessage(string key, string message) : base(key, message) { }
    }

    public class UnknownErrorMessage : ErrorMessage
    {
        public UnknownErrorMessage(string key, string message) : base(key, message) { }
    }
}
