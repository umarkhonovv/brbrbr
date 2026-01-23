namespace Darian.Service.Infrastructure.Common.Exceptions;

public class CustomException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; set; } = statusCode;
}