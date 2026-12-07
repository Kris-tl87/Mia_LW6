using System.Net;

namespace завдання2.Exceptions
{
    public abstract class AppException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        protected AppException(HttpStatusCode statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public sealed class BadRequestException : AppException
    {
        public BadRequestException(string message) : base(HttpStatusCode.BadRequest, message) { }
    }

    public sealed class NotFoundException : AppException
    {
        public NotFoundException(string message) : base(HttpStatusCode.NotFound, message) { }
    }

    public sealed class ConflictException : AppException
    {
        public ConflictException(string message) : base(HttpStatusCode.Conflict, message) { }
    }

    public sealed class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message) : base(HttpStatusCode.Unauthorized, message) { }
    }

    public sealed class ForbiddenException : AppException
    {
        public ForbiddenException(string message) : base(HttpStatusCode.Forbidden, message) { }
    }
}
