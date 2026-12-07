namespace Elokuvat.Api.Exceptions;

public abstract class AppException(string message) : Exception(message);

public class ConflictException(string message) : AppException(message);            // 409
public class InvalidCredentialsException(string message) : AppException(message);  // 401
public class NotFoundException(string message) : AppException(message);            // 404
public class ForbiddenException(string message) : AppException(message);           // 403
public class BusinessRuleException(string message) : AppException(message);        // 422