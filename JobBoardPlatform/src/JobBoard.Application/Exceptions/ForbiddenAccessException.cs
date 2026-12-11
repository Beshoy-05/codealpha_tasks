namespace JobBoard.Application.Exceptions;

public sealed class ForbiddenAccessException(string message = "You do not have permission to access this resource.")
    : Exception(message);
