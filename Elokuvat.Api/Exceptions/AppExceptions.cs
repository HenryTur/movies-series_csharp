namespace Elokuvat.Api.Exceptions;

public class ConflictException(string message) : Exception(message);
public class InvalidCredentialsException(string message) : Exception(message);