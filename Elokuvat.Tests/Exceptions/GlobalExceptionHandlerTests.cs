using Elokuvat.Api.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Elokuvat.Tests.Exceptions;

public class GlobalExceptionHandlerTests
{
    public static TheoryData<Exception, int> KnownExceptions => new()
    {
        { new ConflictException("c"), 409 },
        { new InvalidCredentialsException("c"), 401 },
        { new NotFoundException("c"), 404 },
        { new ForbiddenException("c"), 403 },
        { new BusinessRuleException("c"), 422 }
    };

    private static async Task<(int Status, string Body)> HandleAsync(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var sut = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

        var handled = await sut.TryHandleAsync(context, exception, CancellationToken.None);

        Assert.True(handled);
        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        return (context.Response.StatusCode, body);
    }

    [Theory]
    [MemberData(nameof(KnownExceptions))]
    public async Task KnownException_MapsToStatusAndShowsMessage(Exception exception, int expectedStatus)
    {
        var (status, body) = await HandleAsync(exception);

        Assert.Equal(expectedStatus, status);
        Assert.Contains("\"detail\":\"c\"", body);
    }

    [Fact]
    public async Task UnexpectedException_Returns500WithoutLeakingMessage()
    {
        var (status, body) = await HandleAsync(new InvalidOperationException("salainen sisäinen viesti"));

        Assert.Equal(500, status);
        Assert.DoesNotContain("salainen", body);
        Assert.Contains("Tapahtui odottamaton virhe.", body);
    }
}