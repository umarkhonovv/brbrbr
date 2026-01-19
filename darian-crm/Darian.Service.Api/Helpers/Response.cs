namespace Darian.Service.Api.Helpers;

public class Response
{
    public Response() : this(data: null) { }

    public Response(object? data)
    {
        Code = 200;
        Message = "Success";
        Data = data;
    }

    public Response(int code, object? data)
    {
        Code = code;
        Message = "Success";
        Data = data;
    }

    public Response(int code, string? message, object? data)
    {
        Code = code;
        Message = message;
        Data = data;
    }

    public int Code { get; set; }
    public string? Message { get; set; }
    public object? Data { get; set; }
}